#!/usr/bin/env python3
"""Reject Three.js as a production or bundled renderer dependency.

The Workshop rendering boundary is owned by Renderer and Visualize. This guard
checks executable source and dependency manifests, not explanatory documentation.
"""

from __future__ import annotations

import re
from pathlib import Path
import sys


ROOT = Path(__file__).resolve().parents[1]
SCAN_ROOTS = (ROOT / "site", ROOT / "src", ROOT / "tools", ROOT / ".github")
SOURCE_SUFFIXES = {
    ".html", ".htm", ".js", ".mjs", ".cjs", ".jsx", ".ts", ".tsx",
    ".json", ".jsonc", ".cs", ".razor", ".csproj", ".props", ".targets",
    ".css", ".xml", ".yml", ".yaml",
}
FORBIDDEN = re.compile(
    r"""
    (?:                              # JavaScript module imports
        \bfrom\s*["']three(?:/[^"']*)?["']
      | \bimport\s*\(\s*["']three(?:/[^"']*)?["']\s*\)
      | \brequire\s*\(\s*["']three(?:/[^"']*)?["']\s*\)
      | \bimport\s+["']three(?:/[^"']*)?["']
    )
    | (?:                            # package / import-map declarations
        ["']three(?:\.js)?["']\s*:
      | <PackageReference\b[^>]*\bInclude\s*=\s*["']three(?:\.js)?["']
    )
    | (?:                            # direct global renderer API usage
        \bTHREE\s*\.
    )
    | (?:                            # common hosted distribution URLs
        https?://(?:unpkg\.com|cdn\.jsdelivr\.net|cdnjs\.cloudflare\.com)/[^\s"'<>]*\bthree(?:\.(?:module|min))?\.js
    )
    """,
    re.IGNORECASE | re.VERBOSE,
)


def main() -> int:
    violations: list[str] = []
    policy_file = Path(__file__).resolve()

    for scan_root in SCAN_ROOTS:
        if not scan_root.exists():
            continue
        for path in scan_root.rglob("*"):
            if not path.is_file() or path.resolve() == policy_file:
                continue
            if path.suffix.lower() not in SOURCE_SUFFIXES:
                continue
            # Ignore build output; the Pages validator checks the published app
            # bootstrap and the source dependency graph is checked here.
            if any(part in {"bin", "obj", ".git"} for part in path.parts):
                continue
            try:
                source = path.read_text(encoding="utf-8")
            except (UnicodeDecodeError, OSError):
                continue
            if FORBIDDEN.search(source):
                violations.append(str(path.relative_to(ROOT)))

    if violations:
        for path in sorted(violations):
            print(f"ERROR: forbidden Three.js dependency/reference found in {path}", file=sys.stderr)
        print("Use the Workshop-owned Renderer / Visualize pipeline instead.", file=sys.stderr)
        return 1

    print("Renderer policy passed: no Three.js imports, package declarations, or hosted distributions found.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
