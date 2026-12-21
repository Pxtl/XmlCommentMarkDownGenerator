---
id: TASK-007
title: Finish user PR about br and seealso
status: Done
assignee: []
created_date: '2026-12-20T21:12:49Z'
updated_date: '2026-12-21T07:20:00Z'
labels: []
dependencies: []
type: feature
ordinal: 7000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
https://github.com/Pxtl/XmlCommentMarkDownGenerator/pull/26

Finish this work, add tests.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Re-implemented PR #26 on the modernized layout: added `br` (`"\n"`, no values) and `seealso` ("##### See also: {0}\n" from `cref`) entries to `TagRenderer.Dict`, same position as the user's PR. Added `Br_RendersLineBreak` and `SeeAlso_RendersHeadingWithCref` to `TagRendererTests`.

PR #26 (head on the pre-modernization layout) is superseded by this PR and can be closed after merge.
<!-- SECTION:NOTES:END -->
