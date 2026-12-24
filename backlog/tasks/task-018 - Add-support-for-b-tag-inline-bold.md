---
id: TASK-018
title: Add support for b tag (inline bold)
status: To Do
assignee: []
created_date: '2026-12-23T21:18:22Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#b
type: feature
ordinal: 18000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag b (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#b) is not supported by the translator. A b element is inline formatting. Add a renderer in src/Core/TagRenderer.cs that emits markdown bold (**text**) as an inline element (inline elements keep a single space around them per the whitespace rules in XmlToMarkDown.cs), plus tests in tests/Core.Tests. Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A b element renders as markdown bold inside surrounding text, with a strict-equality test pinning the output
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
