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

### 6. Create test content

In **Content**, create and **Save and publish**:

```text
Home (HomePage)
└── Stockholm (CityPage)
    └── Gamla Stan (AttractionPage)
```

Then check:

- `/` shows the homepage with a Stockholm card
- `/stockholm/` lists its attractions
- `/stockholm/gamla-stan/` shows the attraction
- `/search?q=Stockholm` returns the city and the attraction

Gothenburg and Swedish Lapland are placeholder cards on the homepage until CityPages with those exact names are created.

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
