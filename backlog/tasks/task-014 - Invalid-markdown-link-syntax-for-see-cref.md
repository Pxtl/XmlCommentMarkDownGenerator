---
id: TASK-014
title: Invalid markdown link syntax for see cref
status: To Do
assignee: []
created_date: '2026-12-23T03:15:26Z'
updated_date: '2026-12-23T03:16:59Z'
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
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
