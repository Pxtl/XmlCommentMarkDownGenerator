---
id: TASK-013
title: >-
  Functions with both Type parameters and parameters do not put a blank line
  between their tables.
status: Done
assignee:
  - '@pxtl-clod'
created_date: '2026-12-23T03:13:42Z'
updated_date: '2026-12-23T21:08:59Z'
labels: []
dependencies: []
type: bug
ordinal: 13000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Review the following bug and confirm if it's real, and create testing for it.

https://github.com/Pxtl/xmldocdowner/issues/18

> Functions with both Type parameters and parameters do not put a blank line between their tables.  This produces malformed markdown, since you have the header looking like a normal line in the above table, and then the ------ line confusing the markdown processor.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Add failing test: member with typeparam+param renders two tables separated by a blank line.
2. Fix firstparam detection in XmlToMarkDown.ToMarkDown: a param/typeparam opens a table when its previous sibling is a different kind; when a table of either kind precedes it, use a new firstparamAfterTable renderer (blank line + header + row).
3. Multiple typeparams of one table share a single header (row-only afterwards).
4. Verify: repro test passes, full suite green, CLI sample output inspected.
<!-- SECTION:PLAN:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Root cause: name.EndsWith('param') also matched 'typeparam', so every typeparam became its own 'firstparam' table and no blank line was ever inserted between tables. Fix: explicit param/typeparam detection in XmlToMarkDown.ToMarkDown; a param/typeparam opens a table when its previous sibling is a different kind, using the new firstparamAfterTable renderer (leading blank line) when a table of either kind precedes it. Verified: 52/52 tests, 0 warnings; CLI run on a T,U+2-param member now renders one typeparam table, a blank line, then the param table. Regression fixtures (param-after-summary only) unchanged.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Fixed issue #18: members with both typeparams and params rendered one glued malformed table. Root cause was the EndsWith('param') heuristic, which also matched typeparam (so every typeparam got its own header row) and never inserted a separating blank line. XmlToMarkDown.ToMarkDown now detects the first param/typeparam of each kind explicitly and, when a table of either kind precedes it, renders it with the new firstparamAfterTable format (blank line + header + row). Multiple typeparams now share a single table. Two new strict-equality tests pin the rendering; full suite 52/52, build clean. PR against upstream main.
<!-- SECTION:FINAL_SUMMARY:END -->
