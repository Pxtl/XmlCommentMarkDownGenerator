---
id: TASK-008
title: Collapse whitespace
status: Done
assignee: []
created_date: '2026-12-20T21:14:04Z'
updated_date: '2026-12-21T17:42:35Z'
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
Per review, the collapsing is done at the XML level, before any markdown is produced — not as a post-conversion markdown pass. The text-node branch of `ToMarkDown` now implements HTML-style whitespace collapsing:

- runs of whitespace collapse to a single space, and text is trimmed at block boundaries (adjacent to a block-level element, or at the edge of a block element's content);
- whitespace between inline elements (`c`, `see`, `paramref`, `typeparamref`, `br`, unknown tags) is kept as a single space, only if present in the source;
- whitespace-only text nodes vanish at block edges and become a single space between inlines.

Supporting changes: all `XDocument.Parse/Load` sites (Core string/Stream overloads, CLI, MSBuild task) now pass `LoadOptions.PreserveWhitespace`, because by default LINQ-to-XML silently drops whitespace-only text nodes, which would bypass the collapsing rules; the `c` tag format no longer pads with spaces ("`{0}`" instead of " `{0}` ") so its output is pure markdown with no whitespace of its own. `RemoveRedundantLineBreaks` stays, in its original placement (string/Stream overloads): adjacent block format strings (e.g. summary's trailing newline run into remarks' leading one) still produce 3+ newlines, and that cull is safe for `br` (`  \n`) and `para` (`\n\n`) output because it only touches runs of 3+ newlines.

Supersedes the text-node hunk of the user's old PR #22 (whose regex `[S*|\n]` was buggy: it would eat literal `S`s and dropped interior collapsing).

Tests: `Summary_TrimsLeadingAndTrailingWhitespace`, `Text_CollapsesWhitespaceAtElementBoundaries`, `CodeBlock_PreservesInteriorWhitespace`, `Text_KeepsSingleSpaceBetweenInlineElements`, `Text_DropsWhitespaceOnlyContentAtBlockEdge`; `Md` helper now exercises the public entry overload; two existing exact-whitespace assertions updated.

Known limitation (pre-existing, not changed here): a `para`'s format string only adds trailing newlines, so text directly preceding a `<para>` inside the same element sticks to the paragraph body ("textPara body") instead of getting its own line.
<!-- SECTION:NOTES:END -->
