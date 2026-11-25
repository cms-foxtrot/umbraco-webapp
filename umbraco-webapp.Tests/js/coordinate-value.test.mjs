// Tests for the Coordinate Picker's stored value. Run with: node --test "umbraco-webapp.Tests/js/*.test.mjs"
import { test } from "node:test";
import assert from "node:assert/strict";
import { toStoredValue, fromStoredValue } from "../../umbraco-webapp/wwwroot/App_Plugins/CoordinatePicker/coordinate-value.js";

test("valid coordinates are stored with dots and rounded to 4 decimals", () => {
    assert.equal(toStoredValue("59,3293", "18.068612"), "59.3293,18.0686");
});

test("both fields empty stores nothing", () => {
    assert.equal(toStoredValue(" ", ""), undefined);
});

test("a half-filled value with a decimal comma keeps the comma inside the number", () => {
    const stored = toStoredValue("59,3293", "");

    assert.equal(stored, "59.3293,");
    assert.deepEqual(fromStoredValue(stored), ["59.3293", ""]);
});

test("an invalid value round-trips to the same two fields", () => {
    assert.deepEqual(fromStoredValue(toStoredValue("95,5", "18,0686")), ["95.5", "18.0686"]);
});

test("a stored value with extra commas is shown whole in the latitude field", () => {
    assert.deepEqual(fromStoredValue("59,3293,"), ["59,3293,", ""]);
});

test("a normal stored value is split into latitude and longitude", () => {
    assert.deepEqual(fromStoredValue("59.3293,18.0686"), ["59.3293", "18.0686"]);
    assert.deepEqual(fromStoredValue(undefined), ["", ""]);
});
