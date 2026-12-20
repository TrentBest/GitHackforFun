#!/usr/bin/env python3
"""Fail-closed structural and content checks for the static GitHackforFun Pages site."""

from __future__ import annotations

from html.parser import HTMLParser
from pathlib import Path
import sys

from validate_renderer_policy import main as validate_renderer_policy


ROOT = Path(__file__).resolve().parents[1]
SITE = ROOT / "site"
ENTRY = SITE / "index.html"


class SiteInspector(HTMLParser):
    VOID = {"area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "param", "source", "track", "wbr"}

    def __init__(self) -> None:
        super().__init__(convert_charrefs=True)
        self.ids: set[str] = set()
        self.fragments: list[str] = []
        self.errors: list[str] = []
        self.title_text: list[str] = []
        self.in_title = False
        self.main_count = 0
        self.h1_count = 0
        self.lang_seen = False
        self.viewport_seen = False
        self.skip_link_seen = False
        self.script_srcs: list[str] = []
        self.anchor_stack: list[dict[str, object]] = []
        self.button_stack: list[dict[str, object]] = []

    def handle_starttag(self, tag: str, attrs: list[tuple[str, str | None]]) -> None:
        values = dict(attrs)
        element_id = values.get("id")
        if element_id:
            if element_id in self.ids:
                self.errors.append(f"duplicate id: {element_id}")
            self.ids.add(element_id)

        if tag == "html" and values.get("lang"):
            self.lang_seen = True
        if tag == "meta" and values.get("name") == "viewport":
            self.viewport_seen = True
        if tag == "main":
            self.main_count += 1
        if tag == "h1":
            self.h1_count += 1
        if tag == "title":
            self.in_title = True
        if tag == "script" and values.get("src"):
            self.script_srcs.append(values["src"] or "")
        if tag == "a":
            href = values.get("href") or ""
            if href.startswith("#"):
                self.fragments.append(href[1:])
            if href == "#main":
                self.skip_link_seen = True
            self.anchor_stack.append({"text": [], "label": values.get("aria-label")})
        if tag == "button":
            self.button_stack.append({"text": [], "label": values.get("aria-label")})

    def handle_endtag(self, tag: str) -> None:
        if tag == "title":
            self.in_title = False
        if tag == "a" and self.anchor_stack:
            item = self.anchor_stack.pop()
            if not item["label"] and not "".join(item["text"]).strip():
                self.errors.append("anchor has no accessible name")
        if tag == "button" and self.button_stack:
            item = self.button_stack.pop()
            if not item["label"] and not "".join(item["text"]).strip():
                self.errors.append("button has no accessible name")

    def handle_data(self, data: str) -> None:
        if self.in_title:
            self.title_text.append(data)
        if self.anchor_stack:
            self.anchor_stack[-1]["text"].append(data)
        if self.button_stack:
            self.button_stack[-1]["text"].append(data)


def main() -> int:
    if validate_renderer_policy() != 0:
        return 1

    if not ENTRY.is_file():
        print(f"ERROR: missing Pages entry point: {ENTRY}", file=sys.stderr)
        return 1

    source = ENTRY.read_text(encoding="utf-8")
    game_entry = SITE / "minekeeper" / "index.html"
    game_bootstrap = SITE / "minekeeper" / "_framework" / "blazor.webassembly.js"
    game_styles = SITE / "minekeeper" / "app.css"
    for required_file in (game_entry, game_bootstrap, game_styles):
        if not required_file.is_file():
            print(f"ERROR: missing playable Mine Keeper artifact: {required_file.relative_to(ROOT)}", file=sys.stderr)
            return 1
    game_html = game_entry.read_text(encoding="utf-8")
    browser_app = ROOT / "src" / "GitHackforFun.MineKeeper.Web" / "App.razor"
    if not browser_app.is_file():
        print("ERROR: missing Mine Keeper browser application source", file=sys.stderr)
        return 1
    browser_source = browser_app.read_text(encoding="utf-8")
    authorizer_start = browser_source.find("private sealed class LocalSessionAuthorizer")
    if authorizer_start < 0:
        print("ERROR: missing session-scoped Mine Keeper authorizer", file=sys.stderr)
        return 1
    authorizer_source = browser_source[authorizer_start:]
    for intent_name in ("RevealCell", "ToggleFlag", "ChordCell"):
        if f"MinesweeperIntentNames.{intent_name}" not in authorizer_source:
            print(f"ERROR: browser-local authorizer does not permit {intent_name}", file=sys.stderr)
            return 1
    if "ReferenceEquals(session, ownedSession)" not in authorizer_source:
        print("ERROR: browser-local authorizer must remain bound to its owned session", file=sys.stderr)
        return 1
    required_flag_controls = (
        'ToggleFlagAction',
        'Place flag',
        'Remove flag',
        '(_removeFlagAction && cell?.State != CellState.Flagged)',
        '(!_removeFlagAction && cell?.State == CellState.Flagged)',
    )
    for control_contract in required_flag_controls:
        if control_contract not in browser_source:
            print(f"ERROR: Mine Keeper flag action contract is incomplete: {control_contract}", file=sys.stderr)
            return 1
    if '<base href="./" />' not in game_html:
        print("ERROR: Mine Keeper must use a relative base path for GitHub Pages subdirectory hosting", file=sys.stderr)
        return 1
    if 'src="_framework/blazor.webassembly.js"' not in game_html:
        print("ERROR: Mine Keeper must load its local Blazor WebAssembly bootstrap", file=sys.stderr)
        return 1
    # Preserve the established playable route and keep the sibling Capsule Clinic discoverable.
    if 'href="minekeeper/"' not in source:
        print("ERROR: Observatory must retain its stable Mine Keeper route", file=sys.stderr)
        return 1
    capsule_link = "https://github.com/TrentBest/TheSingularityWorkshop.Experiences/tree/development/experiences/CapsuleClinic"
    if capsule_link not in source or capsule_link not in browser_source:
        print("ERROR: Observatory and Map Room must link to the separate Capsule Clinic Experience", file=sys.stderr)
        return 1
    if 'href="../"' not in browser_source:
        print("ERROR: Mine Keeper must retain its return path to the Observatory", file=sys.stderr)
        return 1
    inspector = SiteInspector()
    inspector.feed(source)
    inspector.close()

    if not inspector.lang_seen:
        inspector.errors.append("root html element must declare lang")
    if not inspector.viewport_seen:
        inspector.errors.append("responsive viewport metadata is required")
    if inspector.main_count != 1:
        inspector.errors.append(f"expected exactly one main element, found {inspector.main_count}")
    if inspector.h1_count != 1:
        inspector.errors.append(f"expected exactly one h1, found {inspector.h1_count}")
    if not "".join(inspector.title_text).strip():
        inspector.errors.append("document title is empty")
    if not inspector.skip_link_seen:
        inspector.errors.append("keyboard skip link to #main is required")
    if inspector.script_srcs:
        inspector.errors.append("Pages site must not load remote or unreviewed scripts")

    for fragment in inspector.fragments:
        if fragment not in inspector.ids:
            inspector.errors.append(f"broken in-page link: #{fragment}")

    required_claims = (
        "Illustrative field map",
        "playable Map Room",
        "WasPresented=false",
        "Physical keyboard, pointer, touch, voice, and controller capture remain host work.",
        "Beacon Run",
        "not implemented yet",
    )
    for claim in required_claims:
        if claim.casefold() not in source.casefold():
            inspector.errors.append(f"missing capability/status disclosure: {claim}")

    if inspector.errors:
        for error in inspector.errors:
            print(f"ERROR: {error}", file=sys.stderr)
        return 1

    print(
        "Pages site validation passed: accessible narrative entry point, playable Mine Keeper "
        "WebAssembly artifact, relative base path, local bootstrap, "
        f"{len(inspector.ids)} unique IDs, {len(inspector.fragments)} valid in-page links, "
        "and explicit implementation-status disclosures."
    )
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
