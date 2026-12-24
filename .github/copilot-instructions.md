
# GitHub Copilot Instructions
# Project: QuanLyNhanSu

## 1. SHARED PROJECT RULES

The root AGENTS.md is the single source of truth for shared
coding standards, architecture and project safety rules.

Before changing source code, read and follow AGENTS.md.
Do not create conflicting rules in this file.

Technology stack (details in AGENTS.md):
- Frontend: Vue 3, TypeScript, in-house `Win*` components (Windows 11 Fluent). PrimeVue is NOT used.
- Backend: ASP.NET Core, C#
- Data Access: EF Core + SQL views / stored procedures (no raw ADO.NET)
- API: HotChocolate GraphQL (REST only for file download)
- Database: Microsoft SQL Server

Per-area rules: frontend/CLAUDE.md + frontend/.claude/rules/*.md,
backend/CLAUDE.md + backend/.claude/rules/*.md.

Inspect the actual repository structure before implementation.
Do not assume folder names or architecture without checking.

## 2. SHARED WORKFLOW FILES

The following files coordinate work between Claude Code,
GitHub Copilot and other AI agents:

- AI_WORKFLOW/TASK.md
- AI_WORKFLOW/HANDOFF.md
- AI_WORKFLOW/DECISIONS.md

Before starting a coding task, read all three files.

If a handoff exists, use it as the starting context.
Verify its statements against the current source code and Git diff.

## 3. BEFORE IMPLEMENTATION

You MUST:

1. Read AGENTS.md.
2. Read AI_WORKFLOW/TASK.md.
3. Read AI_WORKFLOW/HANDOFF.md.
4. Read AI_WORKFLOW/DECISIONS.md.
5. Inspect the current Git branch and working tree.
6. Review the previous agent's changes.
7. Identify completed and pending work.
8. Confirm the task scope before modifying files.

Do not start coding based only on chat history.

## 4. DURING IMPLEMENTATION

- Follow AGENTS.md.
- Follow approved decisions in DECISIONS.md.
- Continue existing implementations where possible.
- Reuse existing components and services.
- Avoid unnecessary refactoring.
- Do not invent business requirements or API contracts.
- Do not overwrite unfinished work from another agent.
- Update TASK.md when significant milestones are completed.
- Record important approved decisions in DECISIONS.md.

## 5. HANDOFF PROTOCOL

When continuing work from Claude Code:

1. Read HANDOFF.md carefully.
2. Inspect git status and git diff.
3. Verify files created and modified by Claude.
4. Do not discard or overwrite existing changes.
5. Continue from the documented Next Action.

When handing work back to Claude:

1. Stop modifying source files.
2. Review git status and git diff.
3. Update TASK.md.
4. Update HANDOFF.md.
5. Record completed and pending work.
6. Record tests actually executed.
7. Specify the exact next action for Claude.

Never claim work is complete without verification.

## 6. GIT AND DATA SAFETY

Do not execute without explicit user authorization:

- git reset --hard
- git clean -fd
- Force push
- Discard another agent's changes
- Commit or push
- Deploy applications
- Execute production database migrations
- Delete production data

Do not modify unrelated files.

## 7. TESTING

Run relevant checks when available:

Frontend:
- Type checking
- Lint
- Unit tests
- Build

Backend:
- Build
- Unit tests
- Integration tests

Database:
- Review SQL syntax and dependencies.
- Check data integrity and transaction behavior.

Report only tests actually executed and their real results.

## 8. COMPLETION REPORT

At the end of a task, report:

- Summary of work
- Files created
- Files modified
- Tests executed and results
- Remaining issues
- Next recommended action
- Handoff status