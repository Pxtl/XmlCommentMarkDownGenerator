---
id: TASK-013
title: >-
  Functions with both Type parameters and parameters do not put a blank line
  between their tables.
status: In Progress
assignee:
  - '@pxtl-clod'
created_date: '2026-12-23T03:13:42Z'
updated_date: '2026-12-23T20:52:11Z'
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
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->

## Implementation Plan

<!-- SECTION:PLAN:BEGIN -->
1. Add failing test: member with typeparam+param renders two tables separated by a blank line.
2. Fix firstparam detection in XmlToMarkDown.ToMarkDown: a param/typeparam opens a table when its previous sibling is a different kind; when a table of either kind precedes it, use a new firstparamAfterTable renderer (blank line + header + row).
3. Multiple typeparams of one table share a single header (row-only afterwards).
4. Verify: repro test passes, full suite green, CLI sample output inspected.
<!-- SECTION:PLAN:END -->
