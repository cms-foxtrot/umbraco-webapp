# Responsive design testing

This document has two test rounds:

- **[FOX-25: final test of the whole site](#fox-25-final-test-of-the-whole-site-2026-11-25)** (Sprint 4), after the weather, Coordinate Picker and contact form were added.
- **[FOX-14: first test](#fox-14-first-test-2026-10-31)** (Sprint 2), when the responsive design was built.

## FOX-25: final test of the whole site (2026-11-25)

Tested on `main` after PR #15 (FOX-23), with the same 8 screen widths and the same automatic checks as FOX-14 (see below). The site ran locally with English and Swedish content published.

### What was tested

**Pages (12):** `/en/`, `/sv/`, `/en/stockholm/` and `/sv/stockholm/` (now with the weather box), `/en/stockholm/gamla-stan/`, `/sv/stockholm/gamla-stan/`, `/en/search`, `/en/search?q=Stockholm`, `/sv/search?q=zzz`, `/en/contact`, `/sv/contact`, `/en/contact?sent=true` (thank-you text).

**Extra states (15):** the contact form after sending it with empty fields and an invalid email (3 error messages) in English and Swedish at 320, 375, 414, 768 and 920px, and the open mobile menu at 320, 375, 414 and 768px.

That is **96 page and width combinations plus 15 states**. Each page was loaded in a frame of exactly that width in the browser and checked automatically for horizontal scrolling, elements sticking out past the screen edge, touch targets under 24px (phones and tablets) and text under 12px. The weather box and the contact form were also checked by eye at 320px.

**Not tested:** the Gothenburg and Swedish Lapland pages (FOX-154). They exist in Vitaliia's database but not in the local test content. They use the same CityPage template as Stockholm, which passed.

### Results before fixes

| Check | Result |
|---|---|
| Horizontal scrolling | Passed on all 96 combinations and 15 states |
| Overflowing elements | Passed on all 96 combinations and 15 states |
| Touch targets | Passed |
| Small text | Passed, except the uppercase homepage hero bottom line (11px), which was accepted in FOX-14 |
| Weather box at 320px | Passed: 288px wide, fits inside the page margins, stacks under the city text |
| Contact form with errors at 320px | Passed: the Swedish error messages wrap correctly under each field |
| Mobile menu | Opens at 320–768px without overflow; at 920px the full header menu is shown |
| Contact page spacing on phones | **Failed:** about 200px of empty space between the header and the page heading |
| Contact page heading | **Failed:** used the body font (DM Sans) instead of Playfair Display like every other page heading |

### Fixes

| Problem | Fix | File |
|---|---|---|
| Large gap above the contact page heading | The page assumed a fixed header (140px top padding). Now 90px like the search page, and 48px below 600px | `fox21-contact.css` |
| Contact heading in the wrong font | `Playfair Display`, `clamp(34px, 5vw, 56px)`, the same style as the search heading | `fox21-contact.css` |

### Results after fixes

The contact pages were checked again at all 8 widths (24 combinations): no horizontal scrolling, no overflow, no small touch targets or text, and the heading uses Playfair Display everywhere. On a 320px phone the gap under the header is now 53px instead of about 200px.

### Observations for other tasks

- **The contact page is not linked from the menu or the footer.** Visitors can only reach it by typing `/contact`. This belongs with the contact form (FOX-18).

## FOX-14: first test (2026-10-31)

Tested on 2026-10-31 on the `feature/FOX-14-responsive` branch, with English and Swedish content published.

### What was tested

**Pages (9):** `/en/`, `/sv/`, `/en/stockholm/`, `/sv/stockholm/`, `/en/stockholm/gamla-stan/`, `/sv/stockholm/gamla-stan/`, `/en/search` (empty), `/en/search?q=Stockholm` (results), `/sv/search?q=zzz` (no results).

**Screen widths (8):**

| Width | Device |
|---|---|
| 320px | Small phone (iPhone SE 1st gen) |
| 375px | Phone (iPhone SE, iPhone 13 mini) |
| 414px | Large phone |
| 768px | Tablet portrait |
| 920px | Small laptop, just above the mobile menu breakpoint (900px) |
| 1024px | Tablet landscape |
| 1280px | Laptop |
| 1440px | Desktop |

That is 72 page and width combinations. Each was checked automatically in the browser for:

- **Horizontal scrolling:** the page must not be wider than the screen.
- **Overflowing elements:** no element may stick out past the screen edge.
- **Touch targets (phones and tablets):** links and buttons should be at least 24px tall (WCAG 2.2, 2.5.8). Inline links inside a sentence are excluded.
- **Small text:** text smaller than 12px.

Key screens were also checked by eye: the header at 920px, the mobile menu and language switcher, the homepage hero, content blocks and the footer at 320px and 375px.

### Results before fixes

| Check | Result |
|---|---|
| Horizontal scrolling | Passed on all 72 combinations |
| Overflowing elements | Passed on all 72 combinations |
| Header at 920px | Logo, links, EN/SV switcher and button fit on one line |
| Touch targets | **Failed:** footer links 18px, breadcrumb links 21px |
| Small text | **Failed:** hero bottom line 9px on phones, card labels 11px |
| Hero bottom line at 320px | **Failed:** "SWEDEN • NORTHERN EUROPE" and "SCROLL TO EXPLORE ↓" wrapped onto two lines each |

### Fixes

| Problem | Fix | File |
|---|---|---|
| Footer links too small to tap | Padding around each link: 26px tall on desktop, 42px on phones | `explore-sweden.css` |
| Breadcrumb links too small to tap | 6px padding with a negative margin, so the tap area grows to 33px but the layout does not move | `fox12-pages.css` |
| Logo links 27px tall | 8px padding: 43px tall, same look | `explore-sweden.css` |
| Hero bottom line 9px and wrapping on phones | 11px on phones; "Scroll to explore" hidden below 600px | `explore-sweden.css` |
| Card labels 11px ("01 / CITY", "ATTRACTION") | 12px on homepage, city and search cards | `explore-sweden.css`, `fox12-pages.css`, `fox16-search.css` |

### Results after fixes

| Check | Result |
|---|---|
| Horizontal scrolling | Passed on all 72 combinations |
| Overflowing elements | Passed on all 72 combinations |
| Touch targets | Passed: footer links 42px on phones, breadcrumb links 33px, logo 43px |
| Small text | Passed, except the uppercase hero bottom line, which stays at 11px as on desktop |

### Layout per breakpoint

| Width | Layout |
|---|---|
| Above 900px | Full header menu with EN/SV switcher; destination and attraction cards in 3 columns |
| 600–900px | Hamburger menu; cards in 2 columns; page text and info box stack; image-with-text blocks stack |
| Below 600px | Cards in 1 column; footer columns and bottom line stack; "Scroll to explore" hidden |

### How to repeat the test

1. Run the site and publish the test content (see the README).
2. In Chrome or Edge, open DevTools (F12) and turn on the device toolbar (Ctrl+Shift+M).
3. Set the width to each value in the table above and open each page.
4. On each page, check that there is no horizontal scrollbar, the menu opens and closes, and the EN/SV switcher works.
