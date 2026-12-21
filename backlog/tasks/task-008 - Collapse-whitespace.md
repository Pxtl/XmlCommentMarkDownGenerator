---
id: TASK-008
title: Collapse whitespace
status: Done
assignee: []
created_date: '2026-12-20T21:14:04Z'
updated_date: '2026-12-21T07:30:00Z'
labels: []
dependencies: []
type: feature
ordinal: 8000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
In general xml/html should have collapsed whitespace, but the translator does not enforce that.  It should do that.  The only custom markdown whitespace should come from explicit whitespace-based tags like br and para.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Implemented as a final pass, `CollapseWhitespace` (public extension in `XmlToMarkDown`), applied at every markdown-producing entry point: the `ToMarkDown` string/Stream overloads, the CLI (`Program.cs`), and the MSBuild task (`GenerateMarkdown.cs`).

Per line, outside fenced code blocks: runs of whitespace collapse to a single space and lines are trimmed (fenced code content keeps raw whitespace; redundant blank lines still collapse to one). This is the XML/HTML collapsing the task asks for — only `br`/`para`/structural format strings produce intentional markdown whitespace.

Supersedes the text-node hunk of the user's old PR #22 (whose regex `[S*|\n]` was buggy: it would eat literal `S`s and dropped interior collapsing).

Tests: `Summary_TrimsLeadingAndTrailingWhitespace`, `Text_CollapsesWhitespaceAtElementBoundaries`, `CodeBlock_PreservesInteriorWhitespace`; `Md` helper now exercises the public entry overload; two existing exact-whitespace assertions updated to the collapsed form.
<!-- SECTION:NOTES:END -->
