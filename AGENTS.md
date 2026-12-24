
# AGENTS.md
# SHARED AI AGENT RULES - QUAN LY NHAN SU


## 1. PROJECT OVERVIEW

Project: QuanLyNhanSu

Technology stack:
- Frontend: Vue 3, TypeScript, Pinia, Vue Router, Apollo Client, vue-i18n (vi/en/fr), Tailwind CSS,
  in-house `Win*` component library (Windows 11 Fluent Design). PrimeVue is NOT used.
- Backend: ASP.NET Core (.NET 10), C#
- Data Access: EF Core (Code-First, migrations) combined with SQL views and stored procedures for complex processing
- API: HotChocolate GraphQL (primary); REST only for file/binary download
- Auth: ASP.NET Identity + JWT, permission-code RBAC with data scopes
- Database: Microsoft SQL Server

Detailed per-area rules (read before working in that folder):
- frontend/CLAUDE.md and frontend/.claude/rules/*.md
- backend/CLAUDE.md and backend/.claude/rules/*.md

Project structure:
- frontend/: Frontend application
- backend/: Backend application
- database/: SQL scripts, stored procedures, views
- docs/: Technical documentation and business requirements
- .claude/: Claude Code configuration
- .github/: GitHub Copilot configuration
- AI_WORKFLOW/: AI agent task tracking and handoff

IMPORTANT:
Always inspect the actual source code and existing folder structure before making changes.
Do not assume that the documented structure is always identical to the current implementation.

## 2. SHARED AGENT PRINCIPLES

All AI agents must follow this document.

Supported agents:
- Claude Code
- GitHub Copilot
- OpenAI Codex

Rules:
- Follow existing project architecture.
- Reuse existing components, services and utilities.
- Do not create duplicate implementations.
- Do not introduce unnecessary dependencies.
- Do not invent API contracts or business rules.
- Do not modify unrelated modules.
- Preserve existing functionality unless explicitly requested.
- Use TypeScript types properly.
- Avoid using `any` unless absolutely necessary.
- Preserve Vietnamese localization and existing naming conventions.

## 3. BEFORE STARTING A TASK

Before modifying source code, every agent MUST:

1. Read AGENTS.md.
2. Read AI_WORKFLOW/TASK.md.
3. Read AI_WORKFLOW/HANDOFF.md if it contains an active handoff.
4. Inspect the current Git branch and working tree.
5. Review existing code related to the task.
6. Identify dependencies and affected modules.
7. Propose an implementation plan.

Never assume another agent's work is complete without inspecting it.

## 4. FRONTEND RULES

Technology:
- Vue 3 (`<script setup lang="ts">`)
- TypeScript
- In-house `Win*` components (`frontend/src/components/ui`), Windows 11 Fluent Design
- Pinia, Vue Router, Apollo Client + GraphQL Codegen, vue-i18n

Rules:
- Build UI with the existing `Win*` components; follow Windows 11 Fluent Design.
- Target look: modern, professional enterprise ERP. In the current phase keep the existing layout structure;
  visual changes come only in later modules, still in Windows 11 style.
- Follow the existing component architecture.
- Use Composition API according to existing project conventions.
- Reuse shared components.
- Keep business logic out of presentation components when the existing architecture supports separation.
- Use existing API services.
- Do not call APIs directly from UI components if the project already has a service layer.
- Follow existing routing and navigation conventions.
- Follow existing dialog, sidebar, form and notification patterns.
- Validate forms consistently.
- Handle loading, empty, error and success states.
- Ensure responsive layouts.
- Do not introduce another UI library without approval.

## 5. BACKEND RULES

Technology:
- ASP.NET Core, C#
- EF Core + SQL views / stored procedures
- HotChocolate GraphQL (REST only for file download)
- JWT + permission-code RBAC

Rules:
- Follow the existing layered architecture (Api → Application → Domain; Infrastructure implements data access).
- Use EF Core by default; use views / stored procedures for complex multi-table processing (timekeeping, payroll).
  Do not use raw ADO.NET (`SqlConnection`/`SqlCommand`).
- Use parameterized SQL queries (EF interpolated `SqlQuery`/`FromSql`/`ExecuteSql`); never concatenate SQL.
- Authorize with `[Authorize(Policy = DanhSachQuyen.X)]` and filter by the user's data scope in services.
- Avoid SQL injection.
- Do not duplicate business logic across resolvers and services.
- Validate input data.
- Handle exceptions consistently.
- Respect authentication and authorization.
- Do not expose sensitive information in API responses.
- Do not change existing GraphQL contracts without reviewing their impact.

## 6. DATABASE RULES

Database: SQL Server

Rules:
- Inspect existing tables, views and stored procedures before changes.
- Follow existing naming conventions.
- Preserve existing data.
- Do not arbitrarily rename or delete columns.
- Do not introduce foreign keys if the existing project convention does not use them.
- Use transactions for multi-step operations when appropriate.
- Use parameterized queries.
- Consider backward compatibility.
- Document schema changes.
- Never execute destructive scripts against production without explicit approval.

## 7. BUSINESS LOGIC RULES

- Business requirements take priority over assumptions.
- Review existing documentation before implementing business logic.
- If requirements are unclear, ask for clarification.
- Do not silently change business rules.
- Preserve approval workflows and permission boundaries.
- Ensure data consistency across related modules.
- Consider historical records and audit requirements.

## 8. MULTI-AGENT COLLABORATION

IMPORTANT: Only one agent should actively modify the same task in the shared working tree at a time.

Before taking over work:
1. Read HANDOFF.md.
2. Inspect Git status and current changes.
3. Review files modified by the previous agent.
4. Verify what has actually been completed.
5. Continue from the documented next action.

When handing over work:
1. Stop modifying source code.
2. Review Git status and diff.
3. Update TASK.md.
4. Update HANDOFF.md.
5. Record completed work.
6. Record unfinished work.
7. Record tests actually executed.
8. Specify the exact next action.

Never overwrite, delete, revert or discard another agent's changes without explicit authorization.

Do not assume that switching agents automatically transfers chat history.
The AI_WORKFLOW documents are the shared source of task context.

## 9. GIT SAFETY

Agents MUST NOT execute these operations without explicit authorization:

- git reset --hard
- git clean -fd
- Force push
- Discard another agent's changes
- Revert another agent's commits
- Commit or push changes
- Deploy applications
- Run production database migrations

Before modifying files:
- Inspect git status.
- Identify existing user changes.
- Preserve all unrelated changes.

## 10. TESTING AND QUALITY

After implementation, run relevant checks where available:

Frontend:
- Type checking
- Lint
- Unit tests
- Build

Backend:
- Build
- Unit tests
- Integration tests where available

Database:
- Review SQL syntax
- Review affected dependencies
- Check transaction and rollback behavior

Never claim a test passed unless it was actually executed.

Review the final diff before reporting completion.

## 11. TASK COMPLETION REPORT

Every agent must report:

1. Task summary
2. Files created
3. Files modified
4. Business logic implemented
5. Tests executed and results
6. Known issues
7. Remaining work
8. Recommended next action

## 12. IMPORTANT PRINCIPLE

DO NOT prioritize speed over correctness.

DO NOT invent requirements.

DO NOT overwrite existing work.

DO NOT modify unrelated code.

Always inspect, plan, implement, test and document.
