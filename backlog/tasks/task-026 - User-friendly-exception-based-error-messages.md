---
id: TASK-026
title: User-friendly exception-based error messages
status: To Do
assignee: []
created_date: '2026-12-24T21:53:28Z'
labels: []
dependencies: []
references:
  - https://github.com/Pxtl/xmldocdowner/pull/43
type: feature
ordinal: 26000
---

## Description

<!-- SECTION:DESCRIPTION:BEGIN -->
Review feedback on PR #43 (TASK-010): the CLI surfaces user errors via Console.WriteLine in Program.cs, and a top-level unhandled exception shows a raw stacktrace and exit 134. Create a new Exception class in Core for user-friendly error messages. Both top-level handlers (CLI and MSBuild task) catch this class of error and present the message directly to the user cleanly - no full stacktrace, no 'unhandled exception' framing. The CLI exits non-zero; the MSBuild task logs via its task logger and fails the build. Migrate the existing Console.WriteLine error sites in the CLI (bad options, missing/unreadable input file, bad merge-mode arguments) to throw the new exception instead.
<!-- SECTION:DESCRIPTION:END -->

## Acceptance Criteria
<!-- AC:BEGIN -->
- [ ] #1 New public Exception subclass in Core carries a user-facing message
- [ ] #2 CLI top-level handler catches it, prints only the message, exits non-zero without a stacktrace
- [ ] #3 MSBuild GenerateMarkdown catches it, logs the message via ITaskLogger, fails the build without a stacktrace
- [ ] #4 Existing CLI Console.WriteLine error sites throw the new exception instead
- [ ] #5 Unit tests cover CLI clean-message behavior and MSBuild clean-failure behavior
<!-- AC:END -->

## Definition of Done
<!-- DOD:BEGIN -->
- [ ] #1 build succeeds without warnings
- [ ] #2 automated test coverage of new functionality
- [ ] #3 automated tests pass
<!-- DOD:END -->
