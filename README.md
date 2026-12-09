# Explore Sweden

A bilingual tourism website about Sweden, built with **Umbraco 18** and **ASP.NET Core (.NET 10)**. Editors manage cities, attractions and texts in the Umbraco Backoffice; visitors browse destinations, read practical travel tips, see the current weather and search the site in English or Swedish.

Group project by team **FOXTROT** in the course *CMS-utveckling* at Nackademin.

## Demo

**Prova sajten:** https://cms-foxtrot.github.io/umbraco-webapp/ ([svenska](https://cms-foxtrot.github.io/umbraco-webapp/sv/) · [engelska](https://cms-foxtrot.github.io/umbraco-webapp/en/))

Demon är en **statisk kopia** av webbplatsen på GitHub Pages, så den laddas direkt och kostar ingenting. Alla sidor, båda språken, menyn, bilderna och vädret (som det var när kopian gjordes) fungerar. Sökningen visar ett färdigt exempel och kontaktformuläret skickar inget, eftersom de behöver .NET-servern. Hela Umbraco-sajten startar du lokalt enligt [Local setup](#local-setup).

### Snabb rundtur

1. [Startsidan](https://cms-foxtrot.github.io/umbraco-webapp/sv/): tre resmål. Korten och menyn byggs från innehållet i Umbraco.
2. [Göteborg](https://cms-foxtrot.github.io/umbraco-webapp/sv/goeteborg/): vädret, höjdpunkter, innehållsblock och sevärdheter.
3. [Liseberg](https://cms-foxtrot.github.io/umbraco-webapp/sv/goeteborg/liseberg/): en sevärdhet med tips och länk tillbaka till staden.
4. [Sök efter "norrsken"](https://cms-foxtrot.github.io/umbraco-webapp/sv/search/): ger Svenska Lappland och Abisko.
5. [Kontaktformuläret](https://cms-foxtrot.github.io/umbraco-webapp/sv/contact/): så ser det ut. På servern valideras och sparas meddelandet med EF Core.
6. **EN | SV** i menyn byter till samma sida på det andra språket.

### Skärmbilder

| Startsida | Stadssida med väder |
|---|---|
| ![Startsidan](docs/screenshots/01-startsida.jpg) | ![Göteborg](docs/screenshots/02-goteborg.jpg) |
| **Sevärdhet** | **Sökning** |
| ![Liseberg](docs/screenshots/03-sevardhet.jpg) | ![Sökning på norrsken](docs/screenshots/04-sok.jpg) |

Skärmbilderna togs från den publicerade sajten på Azure i november 2026.

### Var finns vad i koden?

| Del | Var | Jira |
|---|---|---|
| Document Types (export) | [`UmbracoExports/`](umbraco-webapp/UmbracoExports) | FOX-12 |
| Razor-mallar och layout | [`Views/`](umbraco-webapp/Views) | FOX-11, FOX-12 |
| Komponenter och innehållsblock | [`Views/Partials/`](umbraco-webapp/Views/Partials) | FOX-13 |
| Meny från innehållsträdet | [`SiteNavigationViewComponent`](umbraco-webapp/ViewComponents/SiteNavigationViewComponent.cs) | FOX-17 |
| Två språk och ordbok | [`Localization/`](umbraco-webapp/Localization) | FOX-15 |
| Sökning | [`SearchController`](umbraco-webapp/Controllers/SearchController.cs) | FOX-16 |
| Externt API och bakgrundsjobb | [`Weather/`](umbraco-webapp/Weather) | FOX-20, FOX-22 |
| Egen property editor | [`App_Plugins/CoordinatePicker/`](umbraco-webapp/wwwroot/App_Plugins/CoordinatePicker) | FOX-19 |
| Kontaktformulär och EF Core | [`ContactForm/`](umbraco-webapp/ContactForm), [`ContactController`](umbraco-webapp/Controllers/ContactController.cs) | FOX-18, FOX-21 |
| Automatiska tester | [`umbraco-webapp.Tests/`](umbraco-webapp.Tests) | FOX-19, FOX-21 |
| Responsiv design, testrapport | [`docs/responsive-testing.md`](docs/responsive-testing.md) | FOX-14, FOX-25 |
| Prestanda och tillgänglighet, testrapport | [`docs/performance-accessibility.md`](docs/performance-accessibility.md) | FOX-27 |
| Git-regler | [`CONTRIBUTING.md`](CONTRIBUTING.md) | FOX-23 |
| Publicering på Azure | [Published on Azure](#published-on-azure) | FOX-28 |
| Statisk demo | branchen [`gh-pages`](https://github.com/cms-foxtrot/umbraco-webapp/tree/gh-pages) | – |

Mer om gruppen finns under [Team](#team), om uppbyggnaden under [Architecture](#architecture) och om hur man startar projektet lokalt under [Local setup](#local-setup). Databasen och innehållet ligger inte i Git, så en ny lokal installation börjar utan sidor.

## Features

- **Homepage** with a hero section and destination cards built from the published city pages
- **City pages** (Stockholm, Gothenburg, Swedish Lapland) with description, highlights, photos, content blocks and a list of attractions
- **Attraction pages** (for example Gamla Stan, Liseberg, Icehotel) with location, practical tips and a link back to the city
- **Content blocks** that editors can add to pages: Text Section, Image With Text and Quote Block
- **English and Swedish** versions of every page, with an EN | SV language switcher
- **Site search** (`/search`) across cities and attractions, including Swedish characters (å, ä, ö)
- **Current weather** on city pages from the Open-Meteo API, refreshed by a background job
- **Contact form** (`/contact`) in both languages; messages are stored in the database with EF Core
- **Coordinate Picker**, a custom Backoffice property editor for a city's location
- **Shared layout** with a navigation menu built from the content tree, a mobile menu and a footer
- **Responsive design** for mobile, tablet and desktop

## Technology

| Area | Technology |
|---|---|
| CMS | Umbraco 18.2.1 |
| Backend | C#, ASP.NET Core MVC, .NET 10 |
| Frontend | Razor views, HTML, CSS, JavaScript, Lit (Backoffice editor) |
| Database | SQLite, Entity Framework Core (contact messages) |
| External API | [Open-Meteo](https://open-meteo.com/) weather and geocoding (free, no API key) |
| Hosting | Azure App Service, free tier (F1), during the course · static demo on GitHub Pages |
| Tests | xUnit, Node test runner |
| Tools | Visual Studio 2026, Git, GitHub, Jira |

## Team

| Member | Main responsibilities |
|---|---|
| Vitaliia Sivakova (team lead) | GitHub repository, homepage (FOX-11), Document Types and templates (FOX-12), search (FOX-16), weather API and background job (FOX-20, FOX-22), Gothenburg and Swedish Lapland (FOX-154), Azure, README and presentation |
| Mohammed Suleiman | Project setup, reusable components and content blocks (FOX-13), responsive design (FOX-14), languages (FOX-15), navigation (FOX-17), Coordinate Picker (FOX-19), EF Core (FOX-21), Git rules (FOX-23) |
| Chery | Contact form (FOX-18), testing (FOX-24) and bug fixing (FOX-26) |

## Requirements

- .NET 10 SDK
- Visual Studio 2026
- Umbraco 18.2.1 (restored automatically through NuGet)

## Local setup

Code, templates and Document Type exports are stored in GitHub. Your Umbraco database, content and media are **local only**, so every team member has to set them up once.

### 1. Clone and run

1. Clone the repository and open `umbraco-webapp.slnx` in Visual Studio.
2. Build the solution and run the `Umbraco.Web.UI` profile.
3. The site opens at `https://localhost:44324`.

### 2. Install Umbraco

On the first run you are redirected to the Umbraco installer.

1. Enter your name, email and password.
2. Keep the default SQLite database.
3. Finish the installer and log in to the Backoffice.

The database is created in `umbraco/Data/` and the connection string in `appsettings.Local.json`. Both are ignored by Git.

### 3. Import the Document Types

The exports are in `umbraco-webapp/UmbracoExports/`:

| File | Document Type |
|---|---|
| `10006c56-8b48-4dbb-86cb-1c8e2b50d5ba.udt` | Text Section (element type) |
| `ece097a7-e8a8-41b5-854c-37a0f9a4636b.udt` | Image With Text (element type) |
| `5dd64695-b652-4bdc-8619-5b9ffd047c13.udt` | Quote Block (element type) |
| `1a5aca59-5aa8-4131-a617-a676a1698aa9.udt` | AttractionPage |
| `c13fa3b1-21c1-4453-97f6-e7edf9663c0b.udt` | CityPage |
| `66542c35-ac30-4b8f-a28d-7f89cdf319a3.udt` | HomePage |

In **Settings → Document Types → `...` → Import**, import them in this order:

1. Text Section, Image With Text and Quote Block
2. AttractionPage
3. CityPage (allows AttractionPage as a child)
4. HomePage (allows CityPage as a child)

CityPage and AttractionPage have a **Content Blocks** property (alias `contentBlocks`, Block List). A `.udt` file does not contain the Block List data type itself, so check that the property exists after the import. If it is missing, add it by hand: **Add property** → name `Content Blocks` → **Block List** → under **Blocks**, add Text Section, Image With Text and Quote Block → **Submit** → **Save**. On the second Document Type, choose the same Block List configuration instead of creating a new one.

### 4. Link the templates

On a new database the imported Document Types have no template yet.

1. In **Settings → Templates → `...` → Create**, create a template named `HomePage`, then `CityPage`, then `AttractionPage`. Do not edit the code in the editor; Umbraco loads the existing view from `Views/`. Click **Save**.
2. Open each Document Type, go to the **Templates** tab, choose the template with the same name and click **Save**.

Never delete or rename a template in the Backoffice. Umbraco then deletes the matching `.cshtml` file from `Views/`. If that happens, restore it with `git restore umbraco-webapp/Views`.

### 5. Check the structure

In each Document Type, check the **Structure** tab:

| Document Type | Allow at root | Allowed child node types |
|---|---|---|
| HomePage | Yes | CityPage |
| CityPage | No | AttractionPage |
| AttractionPage | No | None |

### 6. Languages (English and Swedish)

When the site starts, it adds the Swedish language (`sv-SE`) and the interface texts (menu, labels, search page) as dictionary items in **Translation**. You do not need to create them. Edits made in the Backoffice are kept; missing items are added again on the next start. The texts are defined in `Localization/SiteTexts.cs`.

The page Document Types vary by culture, so every page has an English and a Swedish version. Images are shared between the languages.

Set the language URLs once per database:

1. In **Content**, hover over **Home** → `...` → **Culture and Hostnames**.
2. Leave **Culture** on **Inherit**.
3. Add the hostname `/en` with **English (United States)** and the hostname `/sv` with **Swedish (Sweden)**.
4. Click **Save**.

### 7. Create test content

In **Content**, create the pages below. Use the language dropdown at the top of the editor to fill in both English and Swedish, then **Save and publish** both languages. Publish **Home** in a language before its child pages in that language.

```text
Home / Hem (HomePage)
└── Stockholm (CityPage)
    └── Gamla Stan / Gamla stan (AttractionPage)
```

Then check:

- `/en/` and `/sv/` show the homepage with a Stockholm card
- `/en/stockholm/` and `/sv/stockholm/` list the attractions
- `/en/stockholm/gamla-stan/` shows the attraction
- `/en/search?q=Stockholm` and `/sv/search?q=Stockholm` return the city and the attraction
- The **EN | SV** switcher in the header opens the same page in the other language

Gothenburg and Swedish Lapland are placeholder cards on the homepage until CityPages with those exact names are created. Name them **Gothenburg / Göteborg** and **Swedish Lapland / Svenska Lappland** (English / Swedish) so the placeholder cards are replaced.

### 8. Weather on city pages

City pages show the current weather from [Open-Meteo](https://open-meteo.com/). The API is free and needs no API key.

Each CityPage has a **Location** property that uses the **Coordinate Picker**, our custom property editor (see below). Set it on every city:

1. Open the CityPage in **Content** and scroll to **Location**.
2. Type the place name, for example `Göteborg`, click **Find** and choose the right result. Latitude and longitude are filled in for you. You can also type them yourself, for example Stockholm `59.3293` / `18.0686`, Gothenburg `57.7089` / `11.9746` and Swedish Lapland (Kiruna) `67.8558` / `20.2253`.
3. Check **Show on map ↗** if you are unsure, then **Save and publish**. Location is shared across languages, so it only needs to be set once.

The weather is cached for two hours. A background job (`Weather/WeatherRefreshJob.cs`) refreshes it for all published cities every 30 minutes. Pages without coordinates simply show no weather box.

The older **Latitude** and **Longitude** text fields still work: when Location is empty, the weather uses them instead. Once every city has a Location, they can be removed from CityPage.

### 9. Coordinate Picker (custom property editor)

The Coordinate Picker (FOX-19) is a backoffice property editor in `wwwroot/App_Plugins/CoordinatePicker/`:

- `umbraco-package.json` registers it as a property editor UI (`Fox.PropertyEditorUi.CoordinatePicker`) on top of Umbraco's plain string editor.
- `coordinate-picker.js` is the editor itself, a web component built with Lit from the backoffice. No npm or build step is needed.

It saves one text value, `latitude,longitude` with dots, for example `59.3293,18.0686`. The place search uses the free [Open-Meteo geocoding API](https://open-meteo.com/en/docs/geocoding-api), no API key needed. Values outside −90…90 / −180…180, or only one of the two numbers, block publishing. A draft can still be saved with them, so fix the red message before you publish.

You do not need to set anything up. When the site starts, `Weather/CoordinatePickerSetupHandler.cs` creates the **Coordinate Picker** data type and adds **Location** to CityPage if they are missing. Existing data types and properties are never changed.

To use the picker on another Document Type, add a property and choose the **Coordinate Picker** data type. In C#, read the value with `Coordinates.TryParseLocation(...)`.

### 10. Contact form messages (EF Core)

Messages sent through the contact form are stored in the `foxContactMessage` table with Entity Framework Core (FOX-21). The table is in the same database as Umbraco and has the columns `Id`, `Name`, `Email`, `Message`, `Culture` (`en-US` or `sv-SE`) and `CreatedUtc`.

You do not need to set anything up. When the site starts, `ContactForm/ContactMessageMigrationHandler.cs` applies the EF Core migrations from `ContactForm/Migrations/` and creates the table if it is missing.

A simple form for testing is at `https://localhost:44324/en/contact` and `/sv/contact`. It checks that name, email and message are filled in, saves the message and shows a thank-you text.

**Using it from another form (FOX-18):** bind the form to `ContactFormModel`, check `ModelState.IsValid` and call the service:

```csharp
await _contactMessageService.SaveAsync(form, culture, cancellationToken);
```

`IContactMessageService` is registered in `ContactForm/ContactFormComposer.cs`. See `Controllers/ContactController.cs` for a complete example.

**Changing the table:** edit `ContactMessage` or `ContactDbContext`, then create a new migration from the repository root and commit the files it creates:

```powershell
dotnet tool restore
dotnet ef migrations add <ShortDescription> --project umbraco-webapp/umbraco-webapp.csproj --context ContactDbContext --output-dir ContactForm/Migrations
```

### Tests

Unit tests for the coordinate parsing and the contact form are in `umbraco-webapp.Tests`. Run them with:

```powershell
dotnet test umbraco-webapp.Tests
```

If Visual Studio is running the site, stop it first, because the running site locks the build output.

The Coordinate Picker's JavaScript tests use Node's built-in test runner (Node 22 or later, no npm install):

```powershell
node --test "umbraco-webapp.Tests/js/*.test.mjs"
```

## Architecture

The site is a single ASP.NET Core application with Umbraco (a monolith). Umbraco routes each URL to a published content page and renders the template with the same name as its Document Type. The search page and the contact page are normal MVC controllers.

### Project structure

```text
umbraco-webapp/
├── ContactForm/        EF Core: contact messages, DbContext and migrations (table foxContactMessage)
├── Controllers/        SearchController (GET /search) and ContactController (/contact, /sv/contact)
├── Localization/       English/Swedish interface texts, created as dictionary items on startup
├── Models/             View models for search, cards, hero, breadcrumbs and navigation
├── ViewComponents/     SiteNavigation (header and footer menu) and CityWeather (weather box)
├── Views/
│   ├── HomePage.cshtml, CityPage.cshtml, AttractionPage.cshtml   Umbraco templates
│   ├── Search/Index.cshtml                                       search page
│   ├── Shared/_Layout.cshtml                                     shared layout (header, footer)
│   └── Partials/                                                 reusable components and content blocks
├── Weather/            Open-Meteo client, cache, coordinates and the background refresh job
├── UmbracoExports/     Document Type exports (.udt) for teammates
├── umbraco/models/     Strongly typed models generated by Models Builder
└── wwwroot/
    ├── css/            Site styles: explore-sweden.css plus one file per feature (fox12, fox13, fox16, fox20)
    ├── js/             Mobile menu
    └── App_Plugins/    Coordinate Picker property editor
umbraco-webapp.Tests/   Unit tests (xUnit and JavaScript)
docs/                   Responsive testing report and design notes
```

### Document Types

| Document Type | Alias | Main properties | Children |
|---|---|---|---|
| HomePage | `homePage` | `pageTitle`, `introduction`, `heroImage`, `content` | CityPage |
| CityPage | `cityPage` | `cityTitle`, `cityDescription`, `cityImage`, `highlights`, `contentBlocks`, `location` | AttractionPage |
| AttractionPage | `attractionPage` | `attractionTitle`, `description`, `image`, `location`, `contentBlocks` | none |
| Text Section, Image With Text, Quote Block | element types | used as blocks in `contentBlocks` | – |

Text properties vary by culture (English and Swedish). Images and the city coordinates (`location` on CityPage) are shared between the languages. On AttractionPage, `location` is a translated text, not coordinates.

### Key features in code

| Feature | How it works |
|---|---|
| Search | `SearchController` reads published content through `IPublishedContentQuery`, so drafts never appear. Matching is case-insensitive and every word must match. |
| Languages | Hostnames `/en` and `/sv` set the culture. `SiteText` reads interface texts from the Umbraco dictionary. |
| Weather | `WeatherService` calls Open-Meteo through `IHttpClientFactory` and caches the result for two hours. `WeatherRefreshJob` (an Umbraco `IDistributedBackgroundJob`) refreshes all cities every 30 minutes. |
| Navigation | `SiteNavigationViewComponent` builds the menu from the published city pages below the homepage. |
| Coordinate Picker | A Lit web component registered in `umbraco-package.json`. `CoordinatePickerSetupHandler` creates its data type on startup. |
| Contact form | `ContactController` validates `ContactFormModel` and saves the message with EF Core (`AddUmbracoDbContext`, same database as Umbraco). `ContactMessageMigrationHandler` applies the migrations on startup. |

## Published on Azure

During the course the site ran on Azure App Service with an **Azure for Students** subscription (FOX-28). The Azure resources were removed after the exam, so nothing keeps running or costs money. The [demo](#demo) is now a static copy on GitHub Pages. This is how the Azure version was set up:

| Resource | Value |
|---|---|
| Region | Sweden Central |
| App Service plan | Windows, F1 (Free), 32-bit |
| Runtime | .NET 10, `ASPNETCORE_ENVIRONMENT=Production`, HTTPS only |
| Database | A copy of the SQLite database, stored with the site (`journal_mode=delete`) |

It is published with:

```powershell
dotnet publish umbraco-webapp/umbraco-webapp.csproj -c Release -r win-x86 --self-contained false -o publish
```

The output is uploaded with zip deploy. The connection string and the site URL are app settings in Azure, not in Git. The database and media are copied separately, and **a new deploy must not overwrite the database on Azure**.

Limits we saw on the free tier: 60 CPU minutes per day, the site goes to sleep without visitors (slow first page), and the weather job only runs while the site is awake. SQLite works for this course project, but a real production site should use a database server such as Azure SQL.

## Working with Git

Create a branch for each Jira task and open a Pull Request into `main`:

```powershell
git switch main
git pull origin main
git switch -c feature/FOX-XX-short-description
```

Before committing, run `git status` and check what you are adding.

- **Do not commit** `umbraco/Data/`, `umbraco/Logs/`, `appsettings.Local.json`, `bin/` or `obj/`. These are already in `.gitignore`.
- **`umbraco/models/*.generated.cs`** are rewritten by Models Builder whenever a Document Type is saved, often with only comment or line-ending changes. Commit them only when you changed a Document Type on purpose. Otherwise run `git restore umbraco-webapp/umbraco/models`.
- **When you create or change a Document Type**, export it (**Settings → Document Types → `...` → Export**) to `umbraco-webapp/UmbracoExports/` and commit the `.udt` file, so the rest of the team can import it.

**Never push directly to `main`.** The full Git rules (branch and commit names, Pull Requests, reviews, merge conflicts) are in [CONTRIBUTING.md](CONTRIBUTING.md). New Pull Requests get a checklist from `.github/pull_request_template.md`.

## Team workflow

We plan and follow the work in **Jira** (project FOX) with four sprints:

| Sprint | Dates | Goal |
|---|---|---|
| 1 | 15–21 Oct | Install Umbraco, GitHub repository, database and a first homepage |
| 2 | 22 Oct – 1 Nov | Document Types, templates, components, responsive design, languages, search and navigation |
| 3 | 2–13 Nov | Advanced features: custom property editor, external API, background job, more destinations |
| 4 | 16–21 Nov | Testing, bug fixing, performance, Azure, documentation and the final presentation |

How we work:

1. Every Jira task has its own branch named after the task, for example `feature/FOX-16-search`, and the commits mention the task key (`feat(FOX-16): …`).
2. Changes go to `main` only through a Pull Request. The rule is that another team member reviews it before it is merged; reviews on GitHub were introduced in Sprint 4.
3. The Jira status follows the work: **Att göra** → **Pågående** → **Under granskning** (Pull Request open) → **Klart** (merged and working).
4. A task is done when it is merged to `main`, works locally for the whole team and new content exists in both English and Swedish.
5. We discuss progress and blockers in our Discord group and in short meetings at the start of each sprint.

## Credits

- Weather and place search: [Open-Meteo](https://open-meteo.com/), licensed under CC BY 4.0.
- Attraction photos in the local test content come from [Wikimedia Commons](https://commons.wikimedia.org/): *Balder rollercoaster* by Lennart Guldbrandsson (public domain), *Haga Kyrkogata 18* by Vogler (CC BY-SA 4.0), *Main hall Icehotel Jukkasjärvi* by Laplandish (CC BY-SA 3.0) and *Aurora in Abisko National Park* by ClaudiaTen (CC BY-SA 4.0).
