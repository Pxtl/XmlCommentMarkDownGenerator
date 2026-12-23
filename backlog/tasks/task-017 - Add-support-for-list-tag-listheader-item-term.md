---
id: TASK-017
title: Add support for list tag (listheader/item/term)
status: To Do
assignee: []
created_date: '2026-12-23T21:18:21Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#list
type: feature
ordinal: 17000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag list (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#list) is not supported by the translator. A list element with a type attribute (bullet, number, definition, table) contains listheader, item, and term child elements. Add renderers in src/Core/TagRenderer.cs for list/listheader/item/term that emit markdown lists/tables, plus tests in tests/Core.Tests (strict-equality style like TagRendererTests.cs). Cover at least the bullet and definition types. Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A bullet list and a definition list render as their markdown equivalents, with strict-equality tests pinning the outputs
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
