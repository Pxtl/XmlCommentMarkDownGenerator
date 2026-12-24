---
id: TASK-016
title: Add support for safety tag
status: To Do
assignee: []
created_date: '2026-12-23T21:18:19Z'
labels: []
dependencies: []
references:
  - >-
    https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#safety
type: feature
ordinal: 16000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
The C# recommended XML documentation tag safety (https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#safety) is not supported by the translator. A safety element documents the memory-safety guarantees of a member (e.g. the memory-safety rules for unsafe code). Add a renderer in src/Core/TagRenderer.cs that emits a markdown paragraph, plus tests in tests/Core.Tests (strict-equality style like TagRendererTests.cs). Related: TASK-011 created this task.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 A safety element renders its description as a markdown paragraph, with a strict-equality test pinning the output
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
