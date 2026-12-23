---
id: TASK-019
title: Add support for i tag (inline italic)
status: To Do
assignee: []
created_date: '2026-12-23T21:19:20Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#i
type: feature
ordinal: 19000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag i (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#i) is not supported by the translator. An i element is inline formatting. Add a renderer in src/Core/TagRenderer.cs that emits markdown italic (*text*) as an inline element (inline elements keep a single space around them per the whitespace rules in XmlToMarkDown.cs), plus tests in tests/Core.Tests. Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 An i element renders as markdown italic inside surrounding text, with a strict-equality test pinning the output
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
