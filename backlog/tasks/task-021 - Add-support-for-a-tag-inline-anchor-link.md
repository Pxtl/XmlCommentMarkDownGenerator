---
id: TASK-021
title: Add support for a tag (inline anchor link)
status: To Do
assignee: []
created_date: '2026-12-23T21:19:22Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#a
type: feature
ordinal: 21000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag a (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#a) is not supported by the translator. An a element with an href attribute is an inline hyperlink. Add a renderer in src/Core/TagRenderer.cs that emits a markdown link [text](href) as an inline element (inline elements keep a single space around them per the whitespace rules in XmlToMarkDown.cs), plus tests in tests/Core.Tests. Note the existing seePage/seeAnchor renderers handle see elements with href/cref; keep this a distinct inline element. Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 An a element with an href renders as a markdown link inside surrounding text, with a strict-equality test pinning the output
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
