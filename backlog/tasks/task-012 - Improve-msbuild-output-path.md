---
id: TASK-012
title: Improve msbuild output path
status: Done
assignee: []
created_date: '2026-12-23T02:53:02Z'
updated_date: '2026-12-23T23:21:17Z'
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
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
MSBuild .targets now drives the generator from the SourceDocumentDirPath and TargetDocumentDirPath MSBuild properties. User values are used as-is when rooted (absolute: leading / or \, or containing : for a windows drive) and resolved against $(MSBuildProjectDirectory) when relative. Defaults: source dir = project dir; target dir = $(SolutionDir)docs when building from a solution, otherwise $(MSBuildProjectDirectory)\..\docs. $(SolutionDir) is treated as unset when empty or the literal MSBuild sentinel *Undefined*.

Implementation notes: Condition attributes cannot contain a property function nested inside quotes (MSB4090), so StartsWith/Contains/EndsWith results are precomputed into XCMG* helper properties, then plain string comparisons drive the snapshot/join/default logic. Trailing-separator normalization appends \ only when the docs root does not already end in / or \.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Added user-friendly MSBuild control for where the generator reads markdown headers (SourceDocumentDirPath) and writes output (TargetDocumentDirPath), per issue #16. Both are ordinary MSBuild properties: rooted values are used as-is, relative values resolve against the project directory, and the defaults are the project dir (source) and a docs folder under $(SolutionDir) (falling back to the project-parent dir when no solution). Four new end-to-end NuGet-package tests cover the rooted, relative, solution-dir, and source-dir cases. Full suite 54/54, build clean. README documents both properties. PR against upstream main.
<!-- SECTION:FINAL_SUMMARY:END -->
