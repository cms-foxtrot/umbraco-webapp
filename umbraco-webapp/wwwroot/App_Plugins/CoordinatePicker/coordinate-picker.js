// FOX-19: Coordinate Picker property editor for the Umbraco backoffice.
// Saves one value, "latitude,longitude" with dots, for example "59.3293,18.0686".
// Editors can search for a place (Open-Meteo geocoding, no API key) or type the numbers themselves.

import { html, css, nothing } from "@umbraco-cms/backoffice/external/lit";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { UmbFormControlMixin } from "@umbraco-cms/backoffice/validation";
import { UmbChangeEvent } from "@umbraco-cms/backoffice/event";

const GEOCODING_URL = "https://geocoding-api.open-meteo.com/v1/search";
const NUMBER_PATTERN = /^-?\d{1,3}(\.\d+)?$/;

/** Turns "57,7089" or " 57.7089 " into 57.7089. Returns null if the text is not a plain decimal number. */
function parseNumber(text) {
    const normalized = (text ?? "").trim().replace(",", ".");
    return NUMBER_PATTERN.test(normalized) ? Number(normalized) : null;
}

/** Rounds to 4 decimals (about 10 m) and drops trailing zeros: 59.32930 -> "59.3293". */
function formatNumber(number) {
    return String(Number(number.toFixed(4)));
}

export class FoxCoordinatePickerElement extends UmbFormControlMixin(UmbLitElement, undefined) {
    static properties = {
        readonly: { type: Boolean },
        mandatory: { type: Boolean },
        _latitude: { state: true },
        _longitude: { state: true },
        _query: { state: true },
        _results: { state: true },
        _searchMessage: { state: true },
        _searching: { state: true },
    };

    // The value this editor last saved, so it does not overwrite what the editor is still typing.
    #ownValue;

    constructor() {
        super();
        this.readonly = false;
        this.mandatory = false;
        this._latitude = "";
        this._longitude = "";
        this._query = "";
        this._results = [];
        this._searchMessage = "";
        this._searching = false;

        this.addValidator("valueMissing", () => "Choose a location.", () => this.mandatory && !this.value);
        this.addValidator("customError", () => this.#validationMessage(), () => this.#validationMessage() !== "");
    }

    get value() {
        return super.value;
    }

    set value(value) {
        super.value = value;

        if (value === this.#ownValue) {
            return;
        }

        const [latitude = "", longitude = ""] = (value ?? "").split(",");
        this._latitude = latitude.trim();
        this._longitude = longitude.trim();
    }

    #validationMessage() {
        const hasLatitude = this._latitude.trim() !== "";
        const hasLongitude = this._longitude.trim() !== "";

        if (!hasLatitude && !hasLongitude) {
            return "";
        }

        if (!hasLatitude || !hasLongitude) {
            return "Enter both latitude and longitude, or leave both empty.";
        }

        const latitude = parseNumber(this._latitude);
        if (latitude === null || Math.abs(latitude) > 90) {
            return "Latitude must be a number between -90 and 90, for example 59.3293.";
        }

        const longitude = parseNumber(this._longitude);
        if (longitude === null || Math.abs(longitude) > 180) {
            return "Longitude must be a number between -180 and 180, for example 18.0686.";
        }

        return "";
    }

    /** The coordinates as numbers, or null when they are missing or invalid. */
    #coordinates() {
        if (this.#validationMessage() !== "" || this._latitude.trim() === "") {
            return null;
        }

        return { latitude: parseNumber(this._latitude), longitude: parseNumber(this._longitude) };
    }

    #save() {
        const coordinates = this.#coordinates();
        const bothEmpty = this._latitude.trim() === "" && this._longitude.trim() === "";

        // Invalid input is kept as typed; the validator blocks saving until it is fixed.
        this.#ownValue = bothEmpty
            ? undefined
            : coordinates
              ? `${formatNumber(coordinates.latitude)},${formatNumber(coordinates.longitude)}`
              : `${this._latitude.trim()},${this._longitude.trim()}`;

        this.value = this.#ownValue;
        this.dispatchEvent(new UmbChangeEvent());
    }

    #onLatitudeInput(event) {
        this._latitude = event.target.value ?? "";
        this.#save();
    }

    #onLongitudeInput(event) {
        this._longitude = event.target.value ?? "";
        this.#save();
    }

    #onSearchKeydown(event) {
        if (event.key === "Enter") {
            event.preventDefault();
            this.#search();
        }
    }

    async #search() {
        const query = this._query.trim();
        if (query.length < 2) {
            this._results = [];
            this._searchMessage = "Type at least two letters.";
            return;
        }

        this._searching = true;
        this._searchMessage = "";

        try {
            const url = `${GEOCODING_URL}?name=${encodeURIComponent(query)}&count=5&language=en&format=json`;
            const response = await fetch(url);
            if (!response.ok) {
                throw new Error(`Geocoding returned ${response.status}`);
            }

            const data = await response.json();
            this._results = data.results ?? [];
            this._searchMessage = this._results.length === 0 ? `No places found for "${query}".` : "";
        } catch {
            this._results = [];
            this._searchMessage = "Search is unavailable right now. You can still enter the coordinates yourself.";
        } finally {
            this._searching = false;
        }
    }

    #pick(place) {
        this._latitude = formatNumber(place.latitude);
        this._longitude = formatNumber(place.longitude);
        this._results = [];
        this._query = "";
        this.#save();
    }

    #placeLabel(place) {
        return [place.name, place.admin1, place.country].filter(Boolean).join(", ");
    }

    render() {
        return html`
            ${this.readonly ? nothing : this.#renderSearch()}

            <div class="fields">
                <uui-input
                    label="Latitude"
                    placeholder="Latitude, e.g. 59.3293"
                    inputmode="decimal"
                    .value=${this._latitude}
                    ?readonly=${this.readonly}
                    @input=${this.#onLatitudeInput}>
                    <span slot="prepend" class="prefix">Lat</span>
                </uui-input>
                <uui-input
                    label="Longitude"
                    placeholder="Longitude, e.g. 18.0686"
                    inputmode="decimal"
                    .value=${this._longitude}
                    ?readonly=${this.readonly}
                    @input=${this.#onLongitudeInput}>
                    <span slot="prepend" class="prefix">Lng</span>
                </uui-input>
            </div>

            ${this.#renderStatus()}
        `;
    }

    #renderSearch() {
        return html`
            <div class="search">
                <uui-input
                    label="Search for a place"
                    placeholder="Search for a place, e.g. Göteborg"
                    .value=${this._query}
                    @input=${(event) => (this._query = event.target.value ?? "")}
                    @keydown=${this.#onSearchKeydown}>
                </uui-input>
                <uui-button
                    look="secondary"
                    label="Find"
                    .state=${this._searching ? "waiting" : undefined}
                    @click=${this.#search}>
                    Find
                </uui-button>
            </div>

            ${this._results.length > 0
                ? html`
                      <ul class="results">
                          ${this._results.map(
                              (place) => html`
                                  <li>
                                      <button type="button" @click=${() => this.#pick(place)}>
                                          <uui-icon name="icon-map-location"></uui-icon>
                                          <span>${this.#placeLabel(place)}</span>
                                          <small>${formatNumber(place.latitude)}, ${formatNumber(place.longitude)}</small>
                                      </button>
                                  </li>
                              `,
                          )}
                      </ul>
                  `
                : nothing}
            ${this._searchMessage ? html`<p class="message">${this._searchMessage}</p>` : nothing}
        `;
    }

    #renderStatus() {
        const error = this.#validationMessage();
        if (error) {
            return html`<p class="status invalid">${error}</p>`;
        }

        const coordinates = this.#coordinates();
        if (!coordinates) {
            return html`<p class="status">No location yet. The weather box is hidden until one is set.</p>`;
        }

        const { latitude, longitude } = coordinates;
        const mapUrl = `https://www.openstreetmap.org/?mlat=${latitude}&mlon=${longitude}#map=11/${latitude}/${longitude}`;

        return html`
            <p class="status valid">
                ✓ Valid coordinates ·
                <a href=${mapUrl} target="_blank" rel="noopener noreferrer">Show on map ↗</a>
            </p>
        `;
    }

    static styles = css`
        :host {
            display: block;
        }

        .search,
        .fields {
            display: flex;
            gap: var(--uui-size-space-3);
        }

        .search {
            margin-bottom: var(--uui-size-space-3);
        }

        .search uui-input,
        .fields uui-input {
            flex: 1;
        }

        .prefix {
            padding: 0 var(--uui-size-space-3);
            color: var(--uui-color-text-alt);
            align-self: center;
        }

        .results {
            list-style: none;
            margin: 0 0 var(--uui-size-space-3);
            padding: 0;
            border: 1px solid var(--uui-color-border);
            border-radius: var(--uui-border-radius);
        }

        .results li + li {
            border-top: 1px solid var(--uui-color-border);
        }

        .results button {
            display: flex;
            align-items: center;
            gap: var(--uui-size-space-3);
            width: 100%;
            padding: var(--uui-size-space-3);
            border: 0;
            background: none;
            font: inherit;
            text-align: left;
            cursor: pointer;
        }

        .results button:hover,
        .results button:focus-visible {
            background: var(--uui-color-surface-emphasis);
        }

        .results small {
            margin-left: auto;
            color: var(--uui-color-text-alt);
        }

        .message,
        .status {
            margin: var(--uui-size-space-2) 0 0;
            color: var(--uui-color-text-alt);
        }

        .status.valid {
            color: var(--uui-color-positive-standalone);
        }

        .status.invalid {
            color: var(--uui-color-danger-standalone);
        }
    `;
}

customElements.define("fox-coordinate-picker", FoxCoordinatePickerElement);

export default FoxCoordinatePickerElement;
