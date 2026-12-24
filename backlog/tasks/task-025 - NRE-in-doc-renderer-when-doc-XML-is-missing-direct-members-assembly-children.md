---
id: TASK-025
title: NRE in doc renderer when doc XML is missing direct members/assembly children
status: To Do
assignee: []
created_date: '2026-12-24T19:59:45Z'
labels: []
dependencies: []
references:
  - https://github.com/Pxtl/xmldocdowner/pull/44
type: bug
ordinal: 25000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Discovered during TASK-014 verification (PR #44): feeding the generator a compiler-style XML document in which `<members>` is NOT a direct child of `<doc>` crashes with an unhandled `NullReferenceException`.

## Repro (minimal)

```xml
<doc>
  <assembly>
    <name>X</name>
    <members>
      <member name="T:X.Foo"><summary>hi</summary></member>
    </members>
  </assembly>
</doc>
```

Run through any entry point that dispatches the `doc` renderer, e.g. CLI single mode:

```
xmldocdowner -i repro.xml --cout
```

Actual: `System.NullReferenceException` in the `doc` `TagRenderer` — `x.Element("members")` returns null because `<members>` is nested inside `<assembly>`, and the renderer does `x.Element("members").Elements("member")` with no null check. The CLI process dies with the raw stack (exit 134). The same unchecked chain exists for `x.Element("assembly").Element("name").Value`.

Expected: an actionable error that names the missing structure, e.g. "`<doc>` is missing a direct `<members>` element" — or the malformed document handled gracefully — instead of a raw NRE.

## Root cause

The `["doc"]` entry in `src/Core/TagRenderer.cs` assumes the exact compiler shape (`<doc>` with direct children `<assembly><name>` and `<members>`) and null-derefs on any deviation. No input validation exists in `XmlToMarkdown` or the CLI/MSBuild entry points.

## Context

`csc`-generated XML always has `<assembly>` and `<members>` as siblings under `<doc>`, so this is a robustness gap for hand-written or user-edited XML files, not a correctness bug in the supported input.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 Unit test: a <doc> root missing a direct <members> (or <assembly><name>) child produces an actionable error naming the missing element instead of an unhandled NullReferenceException
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
