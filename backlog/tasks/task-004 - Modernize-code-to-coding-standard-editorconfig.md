---
id: TASK-004
title: Modernize code to coding standard (editorconfig)
status: Done
assignee: []
created_date: '2026-12-20T08:58:23Z'
updated_date: '2026-12-21T06:29:44Z'
labels: []
dependencies:
  - TASK-002
type: feature
ordinal: 4000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Modernize the codebase to Pxtl's coding standard (dotnet-repo-template). Add the csproj settings that enforce .editorconfig in the build, and run the commands to apply the editorconfig (dotnet format) so existing code complies. The template merge (TASK-002) provides Standard.props and .editorconfig; this task applies them to the code.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 All csproj files enforce the coding standard (.editorconfig) in the build
- [x] #2 Existing code applies the .editorconfig (formatted with dotnet format)
- [x] #3 Build succeeds with no style warnings
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
- [x] #4 committed, pushed, PR created, reviewed, and merged
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Implemented in PR #30 (branch merge-dotnet-repo-template, stacked on PR #29): all csproj import Standard.props (build-time enforcement), dotnet format whitespace applied, MSBuild.Model namespace aligned.

Task was left open in error; the work was already complete in PR #30. Verified 2026-12-21: all 5 csproj import Standard.props (EnforceCodeStyleInBuild=true); full `dotnet format` (whitespace + style) reports 0 of 45 files to change; build 0 warnings; 38/38 tests pass. Marked Done.
<!-- SECTION:NOTES:END -->
