# AGENTS.md

See [CONTRIB.md](CONTRIB.md) for coding style guide(s). Read the CONTRIB.md and
any appropriate linked documents fully before making changes.

See [TODO.md](TODO.md) for the TODO list.  Delete items from the TODO list when
complete.  Each major TODO heading should be implemented as its own PR with its
own branch from main.

## Dev Environment

Codebase is using dotnet 10.0.  Use `dotnet build` to compile, and `dotnet test`
to run unit test suite.

## Testing

Unit tests are in `tests`.

## Refactoring

Do not attempt to refactor or otherwise clean-up the code unless specifically
instructed to do so. Do not remove comments unless they are untrue.

## Scratch space

Create any needed working files such as experiments within the `temp/` dir, which
is `.gitignore`d.  Create personal notes for future reference in `MEMORY.md`, which
is also gitignored.

<!-- BACKLOG.MD GUIDELINES START -->
<!-- backlog.md-instructions-version: 1.57.4 -->
<CRITICAL_INSTRUCTION>

## Backlog.md Workflow

This project uses Backlog.md for task and project management.

**At the beginning of each conversation in this project, run `backlog instructions overview` before answering or taking action. Re-read it only if you have not read it yet in the current conversation.**

Use the overview to decide whether to search, read, create, or update Backlog tasks.

Before task lifecycle actions, read the matching detailed guide:
- `backlog instructions task-creation` before creating or splitting tasks
- `backlog instructions task-execution` before planning, changing status or assignee, adding a plan or implementation notes, or implementing task work
- `backlog instructions task-finalization` before checking acceptance criteria, writing final summaries, or moving tasks to terminal statuses

Use `backlog <command> --help` before running unfamiliar commands. Help shows options, fields, and examples.

Do not edit Backlog task, draft, document, decision, or milestone markdown files directly. Use the `backlog` CLI so metadata, relationships, and history stay consistent.

</CRITICAL_INSTRUCTION>
<!-- BACKLOG.MD GUIDELINES END -->
