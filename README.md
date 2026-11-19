# umbraco-webapp
CMS group project using Umbraco and ASP.NET Core

Explore Sweden: a tourism website with a homepage, city pages, attraction pages and site search.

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
