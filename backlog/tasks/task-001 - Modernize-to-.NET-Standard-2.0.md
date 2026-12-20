---
id: TASK-001
title: Modernize to .NET Standard 2.0
status: Done
assignee:
  - '@pxtl-clod'
created_date: '2026-12-19T18:23:29Z'
updated_date: '2026-12-20T11:21:43Z'
labels: []
dependencies: []
type: chore
ordinal: 1000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Repo has not been touched in ~8 years. All projects target .NET Framework 4.5.2 with old-style csproj, packages.config, MSTest + Rhino.Mocks, and a hand-rolled nuspec that packs Debug bin output. It no longer builds in a modern environment. Convert to SDK-style projects so the code builds and tests on modern tooling.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 Core XML->Markdown conversion library targets netstandard2.0
- [x] #2 MSBuild task project targets netstandard2.0 and references Microsoft.Build.Framework from nuget
- [x] #3 CLI is a modern console executable (net10.0) that references the core library
- [x] #4 Test projects target net10.0 using xunit.v3 (mtp) and build/run under dotnet test
- [x] #5 No packages.config, MSTest, or Rhino.Mocks remain; old-style csproj files removed
- [x] #6 dotnet pack produces a working nupkg with the build/ targets file
- [x] #7 All previously passing behavior is preserved (existing test scenarios ported)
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
Implemented in PR #29 (branch feature/netstandard2.0). Merged to master (735f6ed).
<!-- SECTION:NOTES:END -->
