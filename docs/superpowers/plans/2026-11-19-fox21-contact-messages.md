# FOX-21 Contact Messages Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Store contact form messages in a `foxContactMessage` table with EF Core, plus a simple `/contact` test form.

**Architecture:** `ContactDbContext` registered with `AddUmbracoDbContext`; an EF migration applied by a startup handler; `ContactMessageService` writes through `IEFCoreScopeProvider<ContactDbContext>`; a `ContactController` (same routing style as `SearchController`) renders and posts the form.

**Tech Stack:** Umbraco 18.2.1, EF Core 10.0.11 (SQLite), xUnit.

**Spec:** `docs/superpowers/specs/2026-11-19-fox21-contact-messages-design.md`

## Global Constraints

- Table `foxContactMessage`; columns and limits exactly as in the spec (Name 100, Email 254, Message 4000).
- EF Core packages/tools pinned to 10.0.11.
- All visitor-facing text in `SiteTexts` with English and Swedish.
- Routes `/contact` and `/{lang}/contact`, like search.
- No new packages beyond `Microsoft.EntityFrameworkCore.Design` (private asset) and the `dotnet-ef` local tool.

## Review Focus

- Name/Email/Message with only spaces → rejected, nothing saved.
- Over-long input (e.g. 5000-char message) → validation error, not a database exception.
- Swedish page `/sv/contact` → texts in Swedish and `Culture = sv-SE` stored.
- Refresh after sending → no second row (redirect after post).
- Startup on a database that already has the table → migration does nothing, no error.

---

### Task 1: Entity, DbContext and migration

**Files:** Create `ContactForm/ContactMessage.cs`, `ContactForm/ContactDbContext.cs`, `ContactForm/ContactDbContextDesignFactory.cs`, `ContactForm/Migrations/*` (generated); Modify `Directory.Packages.props`, `umbraco-webapp.csproj`; Create `.config/dotnet-tools.json`; Test `umbraco-webapp.Tests/ContactDbContextTests.cs`.

**Produces:** `ContactMessage { int Id; string Name; string Email; string Message; string Culture; DateTime CreatedUtc }`, `ContactDbContext(DbContextOptions<ContactDbContext>)` with `DbSet<ContactMessage> ContactMessages`.

- [ ] Failing test: in-memory SQLite, `Database.Migrate()`, add a message, read it back; table name is `foxContactMessage`.
- [ ] Implement entity + context (limits via `HasMaxLength`), design factory, run `dotnet ef migrations add AddContactMessages`.
- [ ] Test passes; commit `feat(FOX-21): add contact message table with EF Core`.

### Task 2: Save service and form model

**Files:** Create `ContactForm/ContactFormModel.cs`, `ContactForm/ContactMessageService.cs`, `ContactForm/ContactMessageMigrationHandler.cs`, `ContactForm/ContactFormComposer.cs`; Test `umbraco-webapp.Tests/ContactFormModelTests.cs`.

**Produces:** `ContactFormModel { Name, Email, Message }` with DataAnnotations; `ContactMessage.Create(ContactFormModel form, string culture, DateTime nowUtc)` (trims); `IContactMessageService.SaveAsync(ContactFormModel form, string culture, CancellationToken)`.

- [ ] Failing tests: whitespace-only fields invalid; bad email invalid; 4001-char message invalid; `Create` trims and copies culture/time.
- [ ] Implement; startup handler runs pending migrations (`RuntimeLevel.Run` only).
- [ ] Tests pass; commit `feat(FOX-21): save contact messages through an EF Core service`.

### Task 3: Test contact form

**Files:** Create `Controllers/ContactController.cs`, `Views/Contact/Index.cshtml`; Modify `Localization/SiteTexts.cs`.

- [ ] GET `/contact`, `/{lang}/contact` renders form; POST validates, saves, redirects to `?sent=true`.
- [ ] Run site: send a message in EN and SV, see thank-you, refresh does not duplicate; rows visible in the DB.
- [ ] Commit `feat(FOX-21): add simple contact form that stores messages`.

### Task 4: Docs

- [ ] README section on contact messages (where they are stored, how Chery's form calls the service, how to add a migration).
- [ ] Commit `docs(FOX-21): document contact message storage`.
