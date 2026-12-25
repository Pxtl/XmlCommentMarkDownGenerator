---
id: TASK-027
title: CLI subcommands via System.CommandLine
status: To Do
assignee: []
created_date: '2026-12-24T21:54:55Z'
labels: []
dependencies: []
references:
  - https://github.com/Pxtl/xmldocdowner/pull/43
type: feature
ordinal: 27000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Review feedback on PR #43 (TASK-010): the CLI option set is getting clumsy in CommandLineParser's root command. Switch to subcommands using System.CommandLine. Three commands to start: (1) merge - the YAML frontmatter merge mode (sourcedir/targetdir); 'merge' may not be the best verb ('process' is an alternative) - suggestions welcome; (2) convert - the simple single-file xml-to-markdown conversion currently done at the root command; (3) exportschema - export the frontmatter schema. For exportschema, add a file path argument and write to the file when provided, using console out only when no file path argument is given (format from extension or explicit option since both yaml and json formats are offered). Update CLI tests and README for the new command structure.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 CLI uses System.CommandLine with subcommands instead of root-command options
- [ ] #2 convert subcommand performs the single-file xml-to-markdown conversion with input and output options
- [ ] #3 merge subcommand performs the frontmatter merge mode (sourcedir, targetdir, etc.)
- [ ] #4 exportschema [file] writes the schema to the given file path, or to console when no path is provided, supporting both yaml and json formats
- [ ] #5 CLI process tests and README updated for the subcommand structure
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
