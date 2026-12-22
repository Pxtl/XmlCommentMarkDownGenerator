---
id: TASK-009
title: Deployment pipeline and versioning strategy
status: Done
assignee: []
created_date: '2026-12-21T22:22:47Z'
updated_date: '2026-12-21T22:40:00Z'
labels: []
dependencies: []
type: feature
ordinal: 9000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Publish the public packages to nuget.org from a GitHub Actions pipeline, and replace the old auto-numbered 0.x versioning (e.g. `0.2.6270.2853`) with a sane strategy.  The CLI is published as the `xmldocdowner` dotnet tool; the MSBuild task keeps its already-published package id.  `version.props` is the single source of truth for the version; publishing is triggered by pushing a `v<Version>` tag, and the pipeline fails if the tag and `version.props` disagree.
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Versioning source of truth is now `<Version>` in `version.props` (repo root), imported by the two public csprojs (MSBuild task + CLI). Publishing is tag-driven: `.github/workflows/publish.yml` runs on `v*` tag pushes, fails if the tag and `version.props` disagree, then builds, tests, packs both public packages, smoke-tests the tool from the packed nupkg, and pushes to nuget.org using the `NUGET_API_KEY` repo secret.

Artifacts:
- `PxtlCa.XmlCommentMarkDownGenerator` (MSBuild task; keeps its already-published id; the auto-numbered 0.x series ends here — first pipeline version is 0.4.0, per semver the API is still unstable so we stay in 0.x).
- `xmldocdowner` (dotnet tool; the CLI is already net10.0, so no wrapper project is needed; `dotnet tool install --global xmldocdowner`).

The non-standard `PackageVersion` property was removed from the MSBuild csproj. Tests: `ToolPackageTests` (pins the DotnetTool package type, the `xmldocdowner` command/entry point in DotnetToolSettings.xml, and the net10.0 tool layout); `PackageIntegrationTests` now reads the version from `version.props` via the new shared `VersionProps` test-lib helper.
<!-- SECTION:NOTES:END -->
