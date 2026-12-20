---
id: TASK-001
title: Modernize to .NET Standard 2.0
status: In Progress
assignee:
  - '@pxtl-clod'
created_date: '2026-12-19T18:23:29Z'
updated_date: '2026-12-20T08:40:39Z'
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
- [ ] #1 Core XML->Markdown conversion library targets netstandard2.0
- [ ] #2 MSBuild task project targets netstandard2.0 and references Microsoft.Build.Framework from nuget
- [ ] #3 CLI is a modern console executable (net10.0) that references the core library
- [ ] #4 Test projects target net10.0 using xunit.v3 (mtp) and build/run under dotnet test
- [ ] #5 No packages.config, MSTest, or Rhino.Mocks remain; old-style csproj files removed
- [ ] #6 dotnet pack produces a working nupkg with the build/ targets file
- [ ] #7 All previously passing behavior is preserved (existing test scenarios ported)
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
Implemented in PR #29 (branch feature/netstandard2.0). Awaiting review.
<!-- SECTION:NOTES:END -->
