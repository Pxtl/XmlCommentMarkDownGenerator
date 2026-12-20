---
id: TASK-004
title: Modernize code to coding standard (editorconfig)
status: To Do
assignee: []
created_date: '2026-12-20T08:58:23Z'
updated_date: '2026-12-20T08:58:34Z'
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
- [ ] #1 All csproj files enforce the coding standard (.editorconfig) in the build
- [ ] #2 Existing code applies the .editorconfig (formatted with dotnet format)
- [ ] #3 Build succeeds with no style warnings
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
- [ ] #4 committed, pushed, PR created, reviewed, and merged
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Implemented in PR #30 (branch merge-dotnet-repo-template, stacked on PR #29): all csproj import Standard.props (build-time enforcement), dotnet format whitespace applied, MSBuild.Model namespace aligned.
<!-- SECTION:NOTES:END -->
