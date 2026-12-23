---
id: TASK-023
title: Add support for include tag
status: To Do
assignee: []
created_date: '2026-12-23T21:20:15Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#include
type: feature
ordinal: 23000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag include (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#include) is not supported by the translator. An include element takes file and path attributes to pull documentation content from another file (e.g. shared snippets in the dotnet/runtime repo). It needs file access relative to the source document, so scope the file-resolution behavior in the plan. Add support in src/Core plus tests in tests/Core.Tests. Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 An include element inserts the content from the referenced file path, with strict-equality tests pinning the output
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
