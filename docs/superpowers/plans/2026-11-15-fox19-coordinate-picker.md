# FOX-19 Coordinate Picker Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A custom Umbraco property editor ("Coordinate Picker") for a new CityPage `location` property, which the weather reads before the old Latitude/Longitude fields.

**Architecture:** A plain-JS Lit web component in `wwwroot/App_Plugins/CoordinatePicker` registered as a `propertyEditorUi` on the `Umbraco.Plain.String` schema. It stores `"lat,lng"`. A startup handler creates the data type (fixed key) and adds `location` to CityPage when missing. A `CityCoordinates` helper is used by the CityPage view and `WeatherRefreshJob`.

**Tech Stack:** Umbraco 18.2.1, .NET 10, Lit via `@umbraco-cms/backoffice/external/lit`, Open-Meteo geocoding API, xUnit.

**Spec:** `docs/superpowers/specs/2026-11-15-fox19-coordinate-picker-design.md`

## Global Constraints

- Stored value format: `"<latitude>,<longitude>"` with `.` as decimal separator, e.g. `59.3293,18.0686`.
- Latitude range −90…90, longitude −180…180; both or neither.
- Data type name `Coordinate Picker`, key `3f6c1a52-9b7e-4d0c-8a41-0f19c0de1919`, editor alias `Umbraco.Plain.String`, UI alias `Fox.PropertyEditorUi.CoordinatePicker`.
- CityPage property: name `Location`, alias `location`, `Variations = Nothing`, description `Search for a place or enter coordinates. Used for the weather.`
- No new runtime NuGet packages in the web project; no npm build step.
- Startup setup never overwrites existing items (same rule as `LanguageSetupHandler`).

## Review Focus

- Decimal comma typed by a Swedish editor (`59,3293`) → accepted and stored with a dot.
- Only one of latitude/longitude filled → validation error, save blocked.
- `location` empty but old Latitude/Longitude set (teammates' databases) → weather still shows.
- Geocoding API down or no results → message in the editor, manual entry still works.
- Garbage stored value (`"abc"`, `"95,10"`) → no weather box, no exception.

---

### Task 1: Coordinate parsing with tests

**Files:**
- Modify: `umbraco-webapp/Weather/Coordinates.cs`
- Create: `umbraco-webapp.Tests/umbraco-webapp.Tests.csproj`, `umbraco-webapp.Tests/CoordinatesTests.cs`
- Modify: `umbraco-webapp.slnx`, `umbraco-webapp/Directory.Packages.props` (test package versions only)

**Interfaces:**
- Produces: `public static bool Coordinates.TryParseLocation(string? location, out decimal latitude, out decimal longitude)`; existing `TryParse(latText, lngText, ...)` unchanged.

- [ ] **Step 1: Write failing tests** in `CoordinatesTests`:
  - `TryParseLocation("59.3293,18.0686")` → true, 59.3293m, 18.0686m
  - `TryParseLocation(" -33.86 , 151.2 ")` → true
  - `TryParseLocation(null)`, `("")`, `("abc")`, `("59.3")`, `("95,10")`, `("10,190")`, `("1,2,3")` → false
  - existing `TryParse("59,3293", "18,0686")` → true (decimal comma still works)
- [ ] **Step 2:** `dotnet test` → fails (method missing).
- [ ] **Step 3:** Implement `TryParseLocation`: split on `,` into exactly 2 parts, reuse `TryParseValue`. The test project references the web project.
- [ ] **Step 4:** `dotnet test` → all pass.
- [ ] **Step 5:** Commit `test(FOX-19): add coordinate location parsing`.

### Task 2: City coordinates helper used by weather

**Files:**
- Create: `umbraco-webapp/Weather/CityCoordinates.cs`
- Modify: `umbraco-webapp/Views/CityPage.cshtml:15`, `umbraco-webapp/Weather/WeatherRefreshJob.cs` (loop body)

**Interfaces:**
- Consumes: `Coordinates.TryParseLocation`, `Coordinates.TryParse`
- Produces: `public static bool CityCoordinates.TryGet(IPublishedContent city, out decimal latitude, out decimal longitude)`: reads `city.Value<string>("location")` first, else `latitude`/`longitude`.

- [ ] **Step 1:** Implement the helper; replace both call sites.
- [ ] **Step 2:** `dotnet build` → 0 errors; `/en/stockholm/` still shows weather (fallback path).
- [ ] **Step 3:** Commit `feat(FOX-19): read city coordinates from location with fallback`.

### Task 3: Coordinate Picker backoffice editor

**Files:**
- Create: `umbraco-webapp/wwwroot/App_Plugins/CoordinatePicker/umbraco-package.json`
- Create: `umbraco-webapp/wwwroot/App_Plugins/CoordinatePicker/coordinate-picker.js`

**Interfaces:**
- Produces: extension alias `Fox.PropertyEditorUi.CoordinatePicker`, element `fox-coordinate-picker`, meta `propertyEditorSchemaAlias: "Umbraco.Plain.String"`, icon `icon-map-location`, group `pickers`.

- [ ] **Step 1:** Element extends `UmbFormControlMixin(UmbLitElement)`; `value` in/out as the stored string; emits `UmbChangeEvent` on change.
- [ ] **Step 2:** Search box + Find button → `https://geocoding-api.open-meteo.com/v1/search?name=<q>&count=5&language=en&format=json`; list `name, admin1, country`; click fills both fields rounded to 4 decimals. Shows "No places found" / "Search is unavailable, enter coordinates manually" on empty/failed.
- [ ] **Step 3:** Two inputs accept `,` or `.`; `addValidator("customError", …)` blocks save when out of range or only one is filled; status line shows ✓ valid + "Show on map ↗" link `https://www.openstreetmap.org/?mlat=<lat>&mlon=<lng>#map=11/<lat>/<lng>`.
- [ ] **Step 4:** Run site; in Settings → Data Types → Create, the UI "Coordinate Picker" is listed. No console errors in backoffice.
- [ ] **Step 5:** Commit `feat(FOX-19): add coordinate picker property editor`.

### Task 4: Automatic setup on startup

**Files:**
- Create: `umbraco-webapp/Weather/CoordinatePickerSetupHandler.cs`
- Modify: `umbraco-webapp/Weather/WeatherComposer.cs`

**Interfaces:**
- Consumes: constants from Global Constraints.
- Produces: `INotificationAsyncHandler<UmbracoApplicationStartedNotification>` that creates the data type and adds `location` to `cityPage` if missing (skips unless `RuntimeLevel.Run`).

- [ ] **Step 1:** Implement following `LanguageSetupHandler`'s style (`IDataTypeService.CreateAsync`, `IContentTypeService`, `Constants.Security.SuperUserKey`, log warnings on failure).
- [ ] **Step 2:** Run site twice: first run creates both; second run creates nothing and logs nothing new.
- [ ] **Step 3:** In backoffice, Stockholm shows the Location editor; search "Stockholm", pick, save & publish → weather still shows on `/en/` and `/sv/`.
- [ ] **Step 4:** Commit `feat(FOX-19): create coordinate picker data type and Location property on startup` (include regenerated `CityPage.generated.cs` only if it gained `Location`).

### Task 5: Export and docs

**Files:**
- Modify: `umbraco-webapp/UmbracoExports/c13fa3b1-21c1-4453-97f6-e7edf9663c0b.udt` (re-export CityPage)
- Modify: `README.md` (section 8 → Location picker; teammates: just pull, run, and pick a location)

- [ ] **Step 1:** Re-export CityPage, update README.
- [ ] **Step 2:** `git status` shows only intended files; commit `docs(FOX-19): update CityPage export and README`.
- [ ] **Step 3:** Push branch and open PR into `main` requesting review from a teammate.
