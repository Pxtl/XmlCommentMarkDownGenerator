---
id: TASK-006
title: User noted bug in COut handling of input
status: Done
assignee: []
created_date: '2026-12-20T20:52:34Z'
updated_date: '2026-12-21T07:08:52Z'
labels: []
dependencies: []
type: bug
ordinal: 6000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
https://github.com/Pxtl/XmlCommentMarkDownGenerator/pull/22

User has PR to fix an extremely silly bug. However their PR is based on another PR that has been rejected.  Re-write their fix.

Also add automated testing of cin and cout.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Re-wrote the PR #22 fix on the modernized CLI: `Program.cs` selected the output writer from `options.ConsoleIn` instead of `options.ConsoleOut` (one-line fix). PR #22's `XmlToMarkDown` text-handling hunk was not carried over; it belongs to the rejected PR / TASK-008 (Collapse whitespace).

New `tests/PxtlCa.XmlCommentMarkDownGenerator.Cli.Tests` project (added to slnx): process-level tests of the built CLI covering all four cin/cout combinations (`CinCout_WritesMarkdownToStdout`, `CinFileOut_WritesMarkdownToFile_NotStdout`, `FileInCout_WritesMarkdownToStdout`, `FileInFileOut_WritesMarkdownToFile`). Verified the tests catch the original bug: with the fix reverted, 2 of 4 fail (`CinFileOut` writes to stdout and never creates the file; `FileInCout` crashes with `ArgumentNullException` from `new StreamWriter(null)`).
<!-- SECTION:NOTES:END -->
