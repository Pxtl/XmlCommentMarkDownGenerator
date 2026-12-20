---
id: TASK-002
title: Merge dotnet-repo-template
status: In Progress
assignee:
  - '@pxtl-clod'
created_date: '2026-12-19T18:24:03Z'
updated_date: '2026-12-20T11:21:43Z'
labels: []
dependencies:
  - TASK-001
type: chore
ordinal: 2000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Bring in Pxtl's dotnet-repo-template (github.com/Pxtl/dotnet-repo-template) for coding standards and repo scaffolding: AGENTS.md, CONTRIBUTING.md, Standard.props, doc/standards/ docs, TODO.md, LICENSE. Projects should import Standard.props; AGENTS.md must also carry the Backlog.md workflow section (yamlbaoth style).
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 AGENTS.md, CONTRIBUTING.md, Standard.props, doc/standards/, TODO.md, LICENSE present and consistent with dotnet-repo-template
- [ ] #2 All csproj files import Standard.props
- [ ] #3 AGENTS.md includes the backlog.md CLI instructions section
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
Implemented in PR #30 (branch merge-dotnet-repo-template, stacked on #29): template files added (AGENTS.md incl. Backlog.md section, CONTRIB.md, Standard.props, doc/standards/, LICENSE, .editorconfig, .gitignore); all 5 csproj import Standard.props; dotnet format whitespace applied (1TBS); MSBuild.Model namespace aligned with folder. Build 0 warnings, 9/9 tests pass. Rebased onto master after #29 merged (head 8dcbb9c, 2 commits). Awaiting review.
<!-- SECTION:NOTES:END -->
