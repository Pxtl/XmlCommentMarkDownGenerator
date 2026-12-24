---
id: TASK-011
title: Add tasks for all non-supported official tags
status: Done
assignee:
  - '@pxtl-clod'
created_date: '2026-12-23T02:23:40Z'
updated_date: '2026-12-23T21:21:50Z'
labels: []
dependencies: []
type: feature
ordinal: 11000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
`inheritdoc` is was common request on the issues page.

See 

https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags#inheritdoc

for the list of recommended tags.  For any that do not exist
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [x] #1 one task for each recommended tag that is not supported by the software
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Comparison of MS Learn recommended tags against src/Core/TagRenderer.cs + XmlToMarkDown.cs: supported = assembly/name/doc/members/member (structural), summary, remarks, param, paramref, typeparam, returns, value, exception, para, list-NO, code, example, c, br, see (cref/href), seealso. Unsupported = completionlist, safety, list (listheader/item/term), b, i, u, a, inheritdoc, include, typeparamref. Created one feature task per unsupported tag: TASK-015 completionlist, TASK-016 safety, TASK-017 list, TASK-018 b, TASK-019 i, TASK-020 u, TASK-021 a, TASK-022 inheritdoc, TASK-023 include, TASK-024 typeparamref.
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
Created one feature task per MS Learn recommended XML doc tag that the translator does not support: TASK-015 completionlist, TASK-016 safety, TASK-017 list (listheader/item/term), TASK-018 b, TASK-019 i, TASK-020 u, TASK-021 a, TASK-022 inheritdoc, TASK-023 include, TASK-024 typeparamref. Each task carries the official doc link, a description actionable by a future agent (renderer location, inline-vs-block whitespace rules, test expectations), and a single-line testable AC. inheritdoc and include are flagged as needing more than a single-element renderer (cross-reference / file resolution) and are scoped in their descriptions. All 10 are independent, no dependencies.
<!-- SECTION:FINAL_SUMMARY:END -->
