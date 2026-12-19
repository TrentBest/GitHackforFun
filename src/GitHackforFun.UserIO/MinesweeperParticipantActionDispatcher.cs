using System.Text.Json.Serialization;
using GitHackforFun.Core.Minesweeper;

namespace GitHackforFun.UserIO;

/// <summary>
/// Host-supplied participant authorization. Implementations bind participant identity and session
/// membership to trusted host state; proposal fields are never authority by themselves.
/// </summary>
public interface IMinesweeperParticipantAuthorizer
{
    bool IsAuthorized(MinesweeperSession session, MinesweeperParticipantActionProposal proposal);
}

/// <summary>Game-specific JSON payload for a Mine Keeper action.</summary>
public sealed class MinesweeperParticipantActionPayload
{
    public MinesweeperParticipantActionPayload(int row, int column)
    {
        if (row < 0) throw new ArgumentOutOfRangeException(nameof(row));
        if (column < 0) throw new ArgumentOutOfRangeException(nameof(column));
        Row = row;
        Column = column;
    }

    [JsonPropertyName("row")]
    public int Row { get; }
    [JsonPropertyName("column")]
    public int Column { get; }
}

/// <summary>
/// Versioned, data-only action proposal matching Hermit's provider-neutral proposal envelope
/// plus the Mine Keeper-specific row/column payload.
/// </summary>
public sealed class MinesweeperParticipantActionProposal
{
    public MinesweeperParticipantActionProposal(
        string contractVersion,
        string actionId,
        Guid sessionId,
        long expectedRevision,
        string participantId,
        string actionType,
        MinesweeperParticipantActionPayload payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contractVersion);
        ArgumentException.ThrowIfNullOrWhiteSpace(actionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(participantId);
        ArgumentException.ThrowIfNullOrWhiteSpace(actionType);
        if (sessionId == Guid.Empty) throw new ArgumentException("Session id cannot be empty.", nameof(sessionId));
        if (expectedRevision < 0) throw new ArgumentOutOfRangeException(nameof(expectedRevision));
        Payload = payload ?? throw new ArgumentNullException(nameof(payload));

        ContractVersion = contractVersion;
        ActionId = actionId;
        SessionId = sessionId;
        ExpectedRevision = expectedRevision;
        ParticipantId = participantId;
        ActionType = actionType;
    }

    [JsonPropertyName("contractVersion")]
    public string ContractVersion { get; }
    [JsonPropertyName("actionId")]
    public string ActionId { get; }
    [JsonPropertyName("sessionId")]
    public Guid SessionId { get; }
    [JsonPropertyName("expectedRevision")]
    public long ExpectedRevision { get; }
    [JsonPropertyName("participantId")]
    public string ParticipantId { get; }
    [JsonPropertyName("actionType")]
    public string ActionType { get; }
    [JsonPropertyName("payload")]
    public MinesweeperParticipantActionPayload Payload { get; }
    [JsonIgnore]
    public int Row => Payload.Row;
    [JsonIgnore]
    public int Column => Payload.Column;
}

public enum MinesweeperParticipantDispatchStatus
{
    Applied,
    Denied,
    WrongSession,
    StaleRevision,
    Unsupported,
    Rejected
}

/// <summary>Action decision plus the authoritative post-decision observation.</summary>
public sealed class MinesweeperParticipantDispatchResult
{
    internal MinesweeperParticipantDispatchResult(
        string actionId,
        MinesweeperParticipantDispatchStatus status,
        MinesweeperObservation observation)
    {
        ActionId = actionId;
        Status = status;
        Observation = observation;
    }

    public string ActionId { get; }
    public MinesweeperParticipantDispatchStatus Status { get; }
    public MinesweeperObservation Observation { get; }
}

/// <summary>
/// Bridges a validated Hermit proposal to the existing FSM_UserIO semantic dispatcher.
/// The host must durably deduplicate ActionId before calling this method.
/// </summary>
public static class MinesweeperParticipantActionDispatcher
{
    public static MinesweeperParticipantDispatchResult Dispatch(
        MinesweeperSession session,
        MinesweeperParticipantActionProposal proposal,
        IMinesweeperParticipantAuthorizer participantAuthorizer,
        IMinesweeperIntentAuthorizer intentAuthorizer)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(proposal);
        ArgumentNullException.ThrowIfNull(participantAuthorizer);
        ArgumentNullException.ThrowIfNull(intentAuthorizer);

        return session.ExecuteAtomically(() =>
            DispatchCore(session, proposal, participantAuthorizer, intentAuthorizer));
    }

    private static MinesweeperParticipantDispatchResult DispatchCore(
        MinesweeperSession session,
        MinesweeperParticipantActionProposal proposal,
        IMinesweeperParticipantAuthorizer participantAuthorizer,
        IMinesweeperIntentAuthorizer intentAuthorizer)
    {
        if (proposal.ContractVersion != MinesweeperObservation.CurrentContractVersion)
            return Result(session, proposal, MinesweeperParticipantDispatchStatus.Unsupported);
        if (proposal.SessionId != session.SessionId)
            return Result(session, proposal, MinesweeperParticipantDispatchStatus.WrongSession);
        if (proposal.ExpectedRevision != session.Game.Revision)
            return Result(session, proposal, MinesweeperParticipantDispatchStatus.StaleRevision);

        var action = proposal.ActionType switch
        {
            "reveal-cell" => MinesweeperInputAction.RevealCell,
            "toggle-flag" => MinesweeperInputAction.ToggleFlag,
            "chord-cell" => MinesweeperInputAction.ChordCell,
            _ => (MinesweeperInputAction?)null
        };
        if (action is null)
            return Result(session, proposal, MinesweeperParticipantDispatchStatus.Unsupported);
        if (proposal.Row >= session.Game.Configuration.Height ||
            proposal.Column >= session.Game.Configuration.Width)
            return Result(session, proposal, MinesweeperParticipantDispatchStatus.Rejected);

        if (!participantAuthorizer.IsAuthorized(session, proposal))
            return Result(session, proposal, MinesweeperParticipantDispatchStatus.Denied);

        var request = MinesweeperIntentAdapter.Translate(action.Value, proposal.Row, proposal.Column);
        var dispatched = MinesweeperIntentDispatcher.Dispatch(session, request, intentAuthorizer);
        var status = dispatched.Status switch
        {
            MinesweeperDispatchStatus.Applied => MinesweeperParticipantDispatchStatus.Applied,
            MinesweeperDispatchStatus.Denied => MinesweeperParticipantDispatchStatus.Denied,
            MinesweeperDispatchStatus.Unsupported => MinesweeperParticipantDispatchStatus.Unsupported,
            _ => MinesweeperParticipantDispatchStatus.Rejected
        };
        return Result(session, proposal, status);
    }

    private static MinesweeperParticipantDispatchResult Result(
        MinesweeperSession session,
        MinesweeperParticipantActionProposal proposal,
        MinesweeperParticipantDispatchStatus status) =>
        new(proposal.ActionId, status, MinesweeperObservationProjector.Observe(session));
}
