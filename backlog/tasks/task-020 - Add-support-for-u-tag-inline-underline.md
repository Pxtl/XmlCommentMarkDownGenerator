---
id: TASK-020
title: Add support for u tag (inline underline)
status: To Do
assignee: []
created_date: '2026-12-23T21:19:21Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#u
type: feature
ordinal: 20000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag u (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#u) is not supported by the translator. A u element is inline formatting. Add a renderer in src/Core/TagRenderer.cs that emits markdown underline as an inline element (inline elements keep a single space around them per the whitespace rules in XmlToMarkDown.cs), plus tests in tests/Core.Tests. Markdown has no native underline; pick a representation (e.g. HTML <u> passthrough) and document it in the task notes. Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A u element renders an underlined span inside surrounding text, with a strict-equality test pinning the output
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
