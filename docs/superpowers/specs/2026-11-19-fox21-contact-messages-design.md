# FOX-21 – Store contact form messages with EF Core

Status: approved by Mohammed, 2026-11-19 ("Yes, start FOX-21")

## Why

Sprint 3 task FOX-21: data sent through the site's contact form must be stored in the database
using Entity Framework Core. The real contact form is Chery's FOX-18, which is not on GitHub yet,
so FOX-21 builds the storage plus a plain test form she can replace.

## What gets stored

One row per message in table `foxContactMessage` in the same database as Umbraco:

| Column | Notes |
|---|---|
| `Id` | int, key |
| `Name` | required, max 100 |
| `Email` | required, valid email, max 254 |
| `Message` | required, max 4000 |
| `Culture` | the page language, e.g. `en-US` or `sv-SE` |
| `CreatedUtc` | when it was sent, UTC |

## Goals / non-goals

- Goal: an EF Core `DbContext` registered the Umbraco way (`AddUmbracoDbContext`), with a real EF Core
  migration that runs automatically on startup, so teammates get the table without manual steps.
- Goal: one service, `IContactMessageService.SaveAsync(...)`, that Chery's form calls.
- Goal: a simple working form at `/contact` and `/sv/contact` (English/Swedish texts, required fields,
  email check, thank-you message) to prove it works.
- Non-goal: styling the form, spam protection, emails, or a backoffice screen to read messages
  (possible follow-ups; FOX-18 owns the form's look and validation UX).

## Approaches considered

1. **Umbraco EF Core (`AddUmbracoDbContext`) + EF migration applied on startup (chosen).** The way
   Umbraco documents EF Core; shares Umbraco's connection and transactions.
2. Plain `AddDbContext` with its own connection string: works, but ignores Umbraco scopes.
3. Umbraco's NPoco migrations: not EF Core, so it would not meet FOX-21.

## Builder's calls

- Migrations are created with the `dotnet-ef` tool (local tool manifest, version 10.0.11 to match Umbraco's
  EF Core) and a design-time factory, so `dotnet ef` does not have to boot Umbraco.
- The migration targets SQLite, which the whole team uses.
- The test form posts back to the same URL (antiforgery token) and redirects after saving (no double submit).
