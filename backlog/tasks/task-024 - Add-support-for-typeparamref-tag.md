---
id: TASK-024
title: Add support for typeparamref tag
status: To Do
assignee: []
created_date: '2026-12-23T21:20:16Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#typeparamref
type: feature
ordinal: 24000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag typeparamref (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#typeparamref) is not supported by the translator. A typeparamref element with a name attribute references a previously declared type parameter. Add a renderer in src/Core/TagRenderer.cs that emits an inline code span for the type parameter name (inline elements keep a single space around them per the whitespace rules in XmlToMarkDown.cs), plus tests in tests/Core.Tests. Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A typeparamref element renders the type parameter as an inline code span, with a strict-equality test pinning the output
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
