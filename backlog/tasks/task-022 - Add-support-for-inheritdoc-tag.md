---
id: TASK-022
title: Add support for inheritdoc tag
status: To Do
assignee: []
created_date: '2026-12-23T21:20:14Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#inheritdoc
type: feature
ordinal: 22000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag inheritdoc (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#inheritdoc) is not supported by the translator and was a common request on the issues page. An inheritdoc element optionally takes cref and path attributes to inherit documentation from a base/parent member. This needs cross-reference resolution between members in the same document (not just a single-element renderer), so the approach will differ from the other tag tasks created by TASK-011; scope it in the plan. Add support in src/Core plus tests in tests/Core.Tests (strict-equality style like TagRendererTests.cs). Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A member with an inheritdoc element inherits the referenced member documentation, with strict-equality tests pinning the output
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
