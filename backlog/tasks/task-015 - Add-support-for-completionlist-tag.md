---
id: TASK-015
title: Add support for completionlist tag
status: To Do
assignee: []
created_date: '2026-12-23T21:17:29Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#completionlist
type: feature
ordinal: 15000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag completionlist (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#completionlist) is not supported by the translator. A completionlist element references a member and requests an autocomplete list of the type of that member. Add a renderer in src/Core/TagRenderer.cs that emits a markdown representation, plus tests in tests/Core.Tests (strict-equality style like TagRendererTests.cs). Decide on the markdown shape in the PR (e.g. a bullet list of the referenced type names) and document it in the task notes. Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A completionlist element renders a markdown list derived from its cref reference, with a strict-equality test pinning the output
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
