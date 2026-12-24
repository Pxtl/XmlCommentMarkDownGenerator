---
id: TASK-014
title: Invalid markdown link syntax for see cref
status: Done
assignee: []
created_date: '2026-12-23T03:15:26Z'
updated_date: '2026-12-24T08:05:56Z'
labels: []
dependencies:
  - TASK-010
  - TASK-012
type: bug
ordinal: 14000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Bug from github board

https://github.com/Pxtl/xmldocdowner/issues/19

Note that control over output paths provided by the other work-items will heavily change this if the cref points to a user-defined class in another file.

Body of bug follows

---

The TagRenderer for `see cref` constructs the following markdown format: `[[{1}|{0}]]`
This doesn't seem to be a valid link under any markdown specification.
Looking deeper into this, this is a format for `seePage`. Valid format `[{1}]({0})` exists for `seeAnchor`, but it is used [only if the reference name in XML starts with `!:#`](https://github.com/Pxtl/XmlCommentMarkDownGenerator/blob/master/PxtlCa.XmlCommentMarkDownGenerator/XmlToMarkDown.cs#L60)

Am I missing something about the markdown specification or doc comments?
Would you accept a PR that generates universally working markdown fora a doc comment like below?

---

* Original doc comment
```xml
    /// <summary>
    /// This struct is used to transfer data from <see cref="Class1"/> to <see cref="Class2"/>
    /// </summary>
```
* generated XML file
```xml
            <summary>
            This struct is used to transfer data from <see cref="T:MyNamespace.Class1"/>
            to <see cref="T:MyNamespace.Class2"/>
            </summary>
```

* Current output of the tool
```md
 This struct is used to transfer data from [[| T:MyNamespace.Class1]] to [[|T:MyNamespace.Class2]] 
```

* Current output of the tool renders as
 This struct is used to transfer data from [[| T:MyNamespace.Class1]] to [[|T:MyNamespace.Class2]] 

* Proposed output of the tool
```md
 This struct is used to transfer data from [Class1](#MyNamespace.Class1) to [Class2](#MyNamespace.Class2) 
```

* Proposed output of the tool would render as
 This struct is used to transfer data from [Class1](#MyNamespace.Class1) to [Class2](#MyNamespace.Class2)
<!-- SECTION:DESCRIPTION:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [x] #1 build succeeds without warnings
- [x] #2 automated test coverage of new functionality
- [x] #3 automated tests pass
<!-- DOD:END -->

## Implementation Notes

<!-- SECTION:NOTES:BEGIN -->
Replaced the invalid wikilinks with standard markdown anchor links.

- seePage: `[label](#anchor)`; label is inner text or, when absent, the last dot-segment of the cref.
- seeAnchor: `[label](#anchor)`; `!:#` prefix stripped, anchor lowercased; label is inner text or the anchor when absent.
- exception: `[name](#anchor): body`.
- New XmlToMarkDown helpers: LastDotSegment, ToHeadingAnchor (GitHub-style: lowercase, spaces to hyphens, other punctuation dropped), MemberCrefAnchor.
- MemberCrefAnchor: same-assembly crefs reuse the ExtractNameAndBodyFromMember heading logic; cross-assembly targets strip the target namespace (assumes the namespace == assembly convention the heading renderer already relies on).
- CLI single-mode E2E verified: emitted links match the rendered headings (e.g. `M:TestAssembly.Foo.Bar(System.String)` -> `#method-foobarsystemstring`).
<!-- SECTION:NOTES:END -->

## Final Summary

<!-- SECTION:FINAL_SUMMARY:BEGIN -->
`see`/`seeAnchor`/`exception` now emit standard markdown anchor links that resolve to generated headings; cross-assembly crefs link by name only (namespace == assembly convention).
<!-- SECTION:FINAL_SUMMARY:END -->
