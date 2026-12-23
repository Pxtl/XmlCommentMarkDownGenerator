---
id: TASK-012
title: Improve msbuild output path
status: To Do
assignee: []
created_date: '2026-12-23T02:53:02Z'
updated_date: '2026-12-23T03:08:51Z'
labels: []
dependencies: []
type: enhancement
ordinal: 12000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Currently the msbuild project defaults output to `$(MSBuildProjectDirectory)\..\docs` (formerly `$(MSBuildProjectDirectory)\..\Docs`).  Ideally it should be allowing the user to provide a property somehow (not sure how one does this in csproj/msbuild/targets stuff).  And by default it should be using `$(SolutionDir)` as root, failing over to `$(MSBuildProjectDirectory)\..` if SolutionDir is not defined, and ignoring both if the path provided by the user as a property is rooted (instead of relative).

The default path should still be `docs` within whichever root above.

Similarly there's also an input target property path for loading in header documents.

See `SourceDocumentDirPath` and `TargetDocumentDirPath`.  User-friendly control over those in msbuild mode would be nice.

See 

https://github.com/Pxtl/xmldocdowner/issues/16
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
