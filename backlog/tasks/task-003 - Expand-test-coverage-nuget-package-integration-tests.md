---
id: TASK-003
title: Expand test coverage + nuget-package integration tests
status: In Progress
assignee:
  - '@pxtl-clod'
created_date: '2026-12-19T18:24:03Z'
updated_date: '2026-12-20T15:03:38Z'
labels: []
dependencies:
  - TASK-002
type: feature
ordinal: 3000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Increase automated test coverage for all main components. Existing tests are sparse (a handful of MSTest methods from 8 years ago). Especially add integration tests that consume the built nuget package like a real user: dummy consumer project referencing the nupkg (local folder feed or filesystem nuget source), run its build so the packaged .targets invokes the MSBuild task, and assert the generated markdown.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Unit tests cover the main conversion components (XmlToMarkDown, tag renderers, front-matter parsing, merge/sequence logic, warning/error control)
- [ ] #2 Integration test builds the nupkg and installs it into a dummy project via a local nuget feed
- [ ] #3 Integration test runs the dummy project build so the packaged .targets fires the MSBuild task and asserts on generated output
- [ ] #4 dotnet test runs the whole suite green
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
- [ ] #4 committed, pushed, PR created, reviewed, and merged
<!-- DOD:END -->
