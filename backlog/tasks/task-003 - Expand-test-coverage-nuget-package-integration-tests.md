---
id: TASK-003
title: Expand test coverage + nuget-package integration tests
status: Done
assignee:
  - '@pxtl-clod'
created_date: '2026-12-19T18:24:03Z'
updated_date: '2026-12-21T06:09:50Z'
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
- [x] #1 Unit tests cover the main conversion components (XmlToMarkDown, tag renderers, front-matter parsing, merge/sequence logic, warning/error control)
- [x] #2 Integration test builds the nupkg and installs it into a dummy project via a local nuget feed
- [x] #3 Integration test runs the dummy project build so the packaged .targets fires the MSBuild task and asserts on generated output
- [x] #4 dotnet test runs the whole suite green
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Implemented in PR #31 (branch feature/task-003-test-coverage): TagRendererTests + ConversionContextTests unit tests; PackageIntegrationTests (pack nupkg, local feed, consumer build, generated-markdown assertions, package-layout assertions); TestMerges reworked with a TestBuildEngine; fixed EmptyFrontMatterRegex anchoring bug, MSBuild task-enum NRE (string param + wrapper property throwing in setter), and Core package dependency leak (ExcludeAssets=all). 38/38 tests pass, build 0 warnings, dotnet format clean. Merged d897ef7.
<!-- SECTION:NOTES:END -->
