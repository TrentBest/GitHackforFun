using GitHackforFun.Core.Minesweeper;
using GitHackforFun.UserIO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GitHackforFun.Core.Tests;

[TestClass]
public sealed class MinesweeperParticipantActionDispatcherTests
{
    [TestMethod]
    public void AuthorizedHermitProposalUsesTheExistingSemanticDispatcherAndReturnsFreshObservation()
    {
        var session = CreateSession();
        var cell = session.Game.GetCells().First(cell => !cell.IsMine);
        var participant = new TestParticipantAuthorizer(true);
        var intent = new TestIntentAuthorizer(true);
        var proposal = Proposal(session, "reveal-cell", cell.Row, cell.Column);
        var json = System.Text.Json.JsonSerializer.Serialize(proposal);
        StringAssert.Contains(json, "\"payload\":{\"row\":");
        var roundTrip = System.Text.Json.JsonSerializer.Deserialize<MinesweeperParticipantActionProposal>(json);
        Assert.IsNotNull(roundTrip);
        Assert.AreEqual(proposal.SessionId, roundTrip.SessionId);
        Assert.AreEqual(proposal.Row, roundTrip.Row);
        Assert.AreEqual(proposal.Column, roundTrip.Column);

        var result = MinesweeperParticipantActionDispatcher.Dispatch(session, proposal, participant, intent);

        Assert.AreEqual(MinesweeperParticipantDispatchStatus.Applied, result.Status);
        Assert.AreEqual(proposal.ActionId, result.ActionId);
        Assert.AreEqual(1L, result.Observation.Revision);
        Assert.AreEqual("Revealed", result.Observation.Cells.Single(item =>
            item.Row == cell.Row && item.Column == cell.Column).State);
        Assert.AreEqual(1, participant.CallCount);
        Assert.AreEqual(1, intent.CallCount);
    }

    [TestMethod]
    public void StaleProposalIsRejectedBeforeAnyAuthorizationOrMutation()
    {
        var session = CreateSession();
        session.Game.ToggleFlag(0, 0);
        var participant = new TestParticipantAuthorizer(true);
        var intent = new TestIntentAuthorizer(true);
        var proposal = Proposal(session, "reveal-cell", 0, 1, expectedRevision: 0);

        var result = MinesweeperParticipantActionDispatcher.Dispatch(session, proposal, participant, intent);

        Assert.AreEqual(MinesweeperParticipantDispatchStatus.StaleRevision, result.Status);
        Assert.AreEqual(1L, result.Observation.Revision);
        Assert.AreEqual(0, participant.CallCount);
        Assert.AreEqual(0, intent.CallCount);
    }

    [TestMethod]
    public void WrongSessionProposalCannotMutateTheSuppliedSession()
    {
        var session = CreateSession();
        var participant = new TestParticipantAuthorizer(true);
        var intent = new TestIntentAuthorizer(true);
        var proposal = new MinesweeperParticipantActionProposal(
            MinesweeperObservation.CurrentContractVersion, "action-wrong-session",
            Guid.NewGuid(), 0, "hermit", "reveal-cell", new MinesweeperParticipantActionPayload(0, 0));

        var result = MinesweeperParticipantActionDispatcher.Dispatch(session, proposal, participant, intent);

        Assert.AreEqual(MinesweeperParticipantDispatchStatus.WrongSession, result.Status);
        Assert.AreEqual(0L, result.Observation.Revision);
        Assert.AreEqual(0, participant.CallCount);
        Assert.AreEqual(0, intent.CallCount);
    }

    [TestMethod]
    public void ParticipantDenialStopsBeforeSemanticIntentDispatch()
    {
        var session = CreateSession();
        var participant = new TestParticipantAuthorizer(false);
        var intent = new TestIntentAuthorizer(true);
        var proposal = Proposal(session, "reveal-cell", 0, 0);

        var result = MinesweeperParticipantActionDispatcher.Dispatch(session, proposal, participant, intent);

        Assert.AreEqual(MinesweeperParticipantDispatchStatus.Denied, result.Status);
        Assert.AreEqual(0L, result.Observation.Revision);
        Assert.AreEqual(1, participant.CallCount);
        Assert.AreEqual(0, intent.CallCount);
    }

    [TestMethod]
    public void IntentPolicyDenialAlsoStopsTheAction()
    {
        var session = CreateSession();
        var participant = new TestParticipantAuthorizer(true);
        var intent = new TestIntentAuthorizer(false);
        var proposal = Proposal(session, "reveal-cell", 0, 0);

        var result = MinesweeperParticipantActionDispatcher.Dispatch(session, proposal, participant, intent);

        Assert.AreEqual(MinesweeperParticipantDispatchStatus.Denied, result.Status);
        Assert.AreEqual(0L, result.Observation.Revision);
        Assert.AreEqual(1, participant.CallCount);
        Assert.AreEqual(1, intent.CallCount);
    }

    [TestMethod]
    public void UnsupportedActionAndTerminalSessionAreRejectedWithoutMutation()
    {
        var session = CreateSession();
        var participant = new TestParticipantAuthorizer(true);
        var intent = new TestIntentAuthorizer(true);
        var unsupported = Proposal(session, "reveal-everything", 0, 0);
        var unsupportedResult = MinesweeperParticipantActionDispatcher.Dispatch(
            session, unsupported, participant, intent);
        Assert.AreEqual(MinesweeperParticipantDispatchStatus.Unsupported, unsupportedResult.Status);
        Assert.AreEqual(0, participant.CallCount);

        var terminalSession = MinesweeperSession.Create(
            new BoardConfiguration(8, 8, 10), seed: 123, ensureFirstRevealSafe: false);
        var terminalMine = terminalSession.Game.GetCells().First(cell => cell.IsMine);
        terminalSession.Game.Reveal(terminalMine.Row, terminalMine.Column);
        var terminalProposal = Proposal(terminalSession, "reveal-cell", 0, 0);
        var terminalResult = MinesweeperParticipantActionDispatcher.Dispatch(
            terminalSession, terminalProposal, participant, intent);
        Assert.AreEqual(MinesweeperParticipantDispatchStatus.Rejected, terminalResult.Status);
        Assert.AreEqual("Lost", terminalResult.Observation.Status);
        Assert.IsTrue(terminalResult.Observation.Cells.Any(cell => cell.IsMine == true));
    }

    private static MinesweeperSession CreateSession() =>
        MinesweeperSession.Create(new BoardConfiguration(8, 8, 10), seed: 42);

    private static MinesweeperParticipantActionProposal Proposal(
        MinesweeperSession session,
        string actionType,
        int row,
        int column,
        long? expectedRevision = null) =>
        new(
            MinesweeperObservation.CurrentContractVersion,
            "action-" + Guid.NewGuid().ToString("N"),
            session.SessionId,
            expectedRevision ?? session.Game.Revision,
            "hermit",
            actionType,
            new MinesweeperParticipantActionPayload(row, column));

    private sealed class TestParticipantAuthorizer : IMinesweeperParticipantAuthorizer
    {
        private readonly bool _allowed;
        public TestParticipantAuthorizer(bool allowed) => _allowed = allowed;
        public int CallCount { get; private set; }
        public bool IsAuthorized(MinesweeperSession session, MinesweeperParticipantActionProposal proposal)
        {
            CallCount++;
            return _allowed;
        }
    }

    private sealed class TestIntentAuthorizer : IMinesweeperIntentAuthorizer
    {
        private readonly bool _allowed;
        public TestIntentAuthorizer(bool allowed) => _allowed = allowed;
        public int CallCount { get; private set; }
        public bool IsAuthorized(MinesweeperSession session, MinesweeperIntentRequest request)
        {
            CallCount++;
            return _allowed;
        }
    }
}
