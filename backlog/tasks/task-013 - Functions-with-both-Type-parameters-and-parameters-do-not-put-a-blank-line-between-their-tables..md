---
id: TASK-013
title: >-
  Functions with both Type parameters and parameters do not put a blank line
  between their tables.
status: To Do
assignee: []
created_date: '2026-12-23T03:13:42Z'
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
