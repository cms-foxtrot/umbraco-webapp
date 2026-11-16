// FOX-19: turns the two picker fields into the stored value and back.
// Kept free of backoffice imports so it can be tested with `node --test umbraco-webapp.Tests/js/*.test.mjs`.

const NUMBER_PATTERN = /^-?\d{1,3}(\.\d+)?$/;

/** "57,7089" or " 57.7089 " becomes "57.7089". Only the dot is used inside numbers, so the stored comma stays unambiguous. */
export function normalize(text) {
    return (text ?? "").trim().replaceAll(",", ".");
}

/** Returns the number, or null if the text is not a plain decimal number. */
export function parseNumber(text) {
    const normalized = normalize(text);
    return NUMBER_PATTERN.test(normalized) ? Number(normalized) : null;
}

/** Rounds to 4 decimals (about 10 m) and drops trailing zeros: 59.32930 becomes "59.3293". */
export function formatNumber(number) {
    return String(Number(number.toFixed(4)));
}

/**
 * The value to save: "latitude,longitude", or undefined when both fields are empty.
 * Invalid input is saved as typed (with dots), so the editor sees the same text after a reload.
 */
export function toStoredValue(latitudeText, longitudeText) {
    const latitude = normalize(latitudeText);
    const longitude = normalize(longitudeText);

    if (latitude === "" && longitude === "") {
        return undefined;
    }

    const latitudeNumber = parseNumber(latitude);
    const longitudeNumber = parseNumber(longitude);

    if (latitudeNumber !== null && longitudeNumber !== null) {
        return `${formatNumber(latitudeNumber)},${formatNumber(longitudeNumber)}`;
    }

    return `${latitude},${longitude}`;
}

/** The two field texts for a stored value. A value that is not exactly two parts is shown whole in the latitude field. */
export function fromStoredValue(value) {
    const parts = (value ?? "").split(",");

    return parts.length === 2 ? [parts[0].trim(), parts[1].trim()] : [(value ?? "").trim(), ""];
}
