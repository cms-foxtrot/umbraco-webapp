# FOX-19 – Coordinate Picker (custom property editor)

Status: approved by Mohammed, 2026-11-15

## Why

FOX-19 asks for a custom property editor in Umbraco. City pages need coordinates for the
weather box (FOX-20/22), and today editors type latitude and longitude into two plain text
boxes, so a wrong number or a swapped value is easy to miss. A picker makes this faster and safer.

## What the editor sees

```
Location
┌─────────────────────────────────────────────┐
│ Search place: [ Göteborg            ] [Find] │
│   • Göteborg, Västra Götaland, Sweden        │  ← click a result to fill in
│ Latitude: [ 57.7089 ]  Longitude: [ 11.9746 ]│
│ ✓ Valid coordinates   ·  Show on map ↗      │
└─────────────────────────────────────────────┘
```

- **Search** a place name with the free Open-Meteo geocoding API (no key) and pick a result.
- **Validation**: latitude −90…90, longitude −180…180, both or neither. Invalid values block saving.
- **Show on map** opens the point on OpenStreetMap.

## Goals / non-goals

- Goal: one **Location** property on CityPage using the picker; the weather reads it.
- Goal: nothing breaks for teammates. If Location is empty, the weather falls back to the old
  Latitude/Longitude fields.
- Goal: no manual setup. The data type and the Location property are created on startup,
  like the Swedish language and dictionary items already are.
- Non-goal: an interactive map widget, removing the old fields, or copying old values automatically.

## Approaches considered

1. **One Location property with the picker, fallback to old fields (chosen).** One clean value,
   no break for the team during the switch.
2. Picker that writes into the existing two text fields: not possible, because an Umbraco property editor
   edits only its own property.
3. Replace the two fields outright: forces every teammate to redo setup at once.

## Decisions (builder's calls)

- Stored value: a plain string `"latitude,longitude"` with dots, e.g. `59.3293,18.0686`
  (schema `Umbraco.Plain.String`), so the C# side stays a simple string.
- Location is shared across languages (`Variations = Nothing`).
- Extension lives in `wwwroot/App_Plugins/CoordinatePicker/` (plain JS module + `umbraco-package.json`, no build step).
- The data type "Coordinate Picker" has a fixed key so the CityPage export imports cleanly on new databases.
- Weather code reads coordinates through one helper used by both the page and the background job.
