# Performance and accessibility testing (FOX-27)

Tested on 2026-11-25 on `main` after PR #16 (FOX-25), with English and Swedish content published.

## How it was tested

- **Tool:** Google Lighthouse 12.8.2, the same audit as Chrome DevTools (F12 → Lighthouse), run from the command line against headless Chrome 158.
- **Categories:** Performance, Accessibility, Best Practices and SEO.
- **Settings:** Lighthouse's **mobile** setting (a mid-range phone on a slow 4G connection, the strictest test), plus one run with the **desktop** setting.
- **Pages (5):** the homepage `/en/`, a city page `/sv/stockholm/` (hero image, content blocks, weather box), an attraction page `/en/stockholm/gamla-stan/`, search results `/en/search?q=Stockholm` and the contact form `/sv/contact`.
- **Server:** the site ran locally with `dotnet run` (Debug build, local SQLite). Azure will be different, so the performance numbers are for comparison, not final values.

## Results before fixes (mobile)

| Page | Performance | Accessibility | Best Practices | SEO | LCP |
|---|---|---|---|---|---|
| Homepage `/en/` | 90 | 95 | 100 | 100 | 2.9 s |
| Stockholm `/sv/stockholm/` | 85 | 95 | 100 | 100 | 3.7 s |
| Gamla Stan | 99 | 95 | 100 | 100 | 1.8 s |
| Search results | 95 | 94 | 100 | 100 | 2.8 s |
| Contact `/sv/contact` | 91 | 95 | 100 | 100 | 2.8 s |

LCP (Largest Contentful Paint) is the time until the biggest element, usually the hero image or heading, is shown. Google counts under 2.5 s as good.

### Problems found

| # | Problem | Where | Category |
|---|---|---|---|
| 1 | Grey text (`--muted`, #727a76) has a contrast of **4.07:1** on cream and **4.41:1** on white. WCAG AA requires 4.5:1. | Every page: intro texts, card texts, info boxes | Accessibility |
| 2 | Headings skip a level: the search page goes from `h1` to the result cards' `h3`. | Search results | Accessibility |
| 3 | Google Fonts loaded with `@import` inside `explore-sweden.css`. The browser can only start loading the fonts after that CSS file arrives, and nothing is shown until both are done (about 0.8 s on mobile). | Every page | Performance |
| 4 | Hero and card images use the original upload (267 KiB JPG), also on phones. | Homepage, city and attraction pages, cards | Performance |
| 5 | The image-with-text block sends a 900px image to phones. | Content blocks on city pages | Performance |
| 6 | CSS and HTML are not compressed (gzip/brotli), and static files have short cache times. | Server | Performance |

## Fixes

| # | Fix | Files |
|---|---|---|
| 1 | `--muted` changed to **#69716d**: 4.64:1 on cream and 5.02:1 on white. The difference is barely visible. | `explore-sweden.css` |
| 2 | The search summary ("1 result for Stockholm") is now the `h2` above the results, with the same look as before. | `Views/Search/Index.cshtml`, `fox16-search.css` |
| 3 | Fonts are linked in the page `<head>` with `preconnect`, and loaded without blocking the page (`media="print" onload`, `<noscript>` fallback). Text appears right away in the fallback font and switches when the font arrives (`display=swap`). | `_Layout.cshtml`, `explore-sweden.css` |
| 4 | New helper `ImageUrls` asks Umbraco's image resizer (ImageSharp) for **WebP** images at the needed width. Hero images get a `srcset` (640, 800, 1024, … up to the original width, never larger) so phones download a smaller file, and `fetchpriority="high"` because they are the LCP element. Cards use 640×420 and 900px versions. | `Models/ImageUrls.cs`, `PageHero.cshtml`, `HomePage.cshtml`, `CityPage.cshtml`, `AttractionPage.cshtml`, `SearchController.cs` |
| 5 | The image-with-text block gets a `srcset` with a 480px version for phones. | `imageWithText.cshtml` |
| 6 | **Not changed in code.** Compressing pages over HTTPS that contain a security token (the contact form's antiforgery token) can make the site vulnerable to the BREACH attack, so this should be set up for static files only, on Azure (see below). | – |

While testing image sizes we measured the Stockholm photo: the original is only 1000×667 px. Asking for a 1600px or 2400px version made the file **bigger** (471 KiB and 742 KiB) without being sharper, so the helper never makes an image wider than the original. At the same width, WebP was about 5% smaller than JPG at quality 80.

| Stockholm hero image | Size |
|---|---|
| Original JPG (before) | 267 KiB |
| WebP 640px (phones) | 104 KiB |
| WebP 800px (Lighthouse's mobile test) | 162 KiB |
| WebP 1000px (large screens) | 271 KiB |

## Results after fixes (mobile)

Each page was visited once before the test, as on a site that is already running.

| Page | Performance | Accessibility | Best Practices | SEO | LCP |
|---|---|---|---|---|---|
| Homepage `/en/` | 90 → **100** | 95 → **100** | 100 | 100 | 2.9 → **1.6 s** |
| Stockholm `/sv/stockholm/` | 85 → **89** | 95 → **100** | 100 | 100 | 3.7 → **3.2 s** |
| Gamla Stan | 99 → **100** | 95 → **100** | 100 | 100 | 1.8 → **0.9 s** |
| Search results | 95 → **100** | 94 → **100** | 100 | 100 | 2.8 → **0.9 s** |
| Contact `/sv/contact` | 91 → **92–100** | 95 → **100** | 100 | 100 | 2.8 → **1.6–2.7 s** |

**Desktop setting (after fixes):** Performance 99–100, Accessibility 100, Best Practices 100 and SEO 100 on all five pages, with no failing audits.

### What is left

- **Stockholm (89) and contact (92–100) on mobile:** the server answers in about 10 ms, but on Lighthouse's slow-4G simulation the page waits for the two Google Fonts files (about 37 KiB each) from another server. The result changes from run to run: the contact page scored 100 in one run and 92 in another. **Self-hosting the fonts** (WOFF2 files in `wwwroot/fonts`) would remove this.
- **First visit after a restart:** the first request to a city page waits for the Open-Meteo API until the weather is cached. After that, the background job keeps it cached (every 30 minutes, cached for 2 hours), so visitors normally don't notice.
- **Not tested:** Gothenburg and Swedish Lapland, which are not in the local content. They use the same template as Stockholm.

## Recommendations for Azure (FOX-28)

1. **Release build:** publish with `dotnet publish -c Release`. The Debug build used here is slower.
2. **Compression for static files:** compress CSS, JavaScript and images, but not HTML pages with forms. Azure Front Door or a CDN can do this, or the `CompressionEnabled` build setting for static web assets.
3. **Long cache times** for `/css`, `/js` and `/media` files. Media URLs already change when an image changes (`v=` in the URL).
4. **HTTPS only**, which the site already redirects to.

## Accessibility checks that passed

Lighthouse's accessibility audit (based on axe-core) found no problems after the fixes. Among other things, it checks:

- every image has an `alt` text
- every form field has a label (contact form, search)
- links and buttons have names
- the page has a language (`<html lang="en">` / `"sv"`)
- headings are in order
- colour contrast is sufficient
- touch targets are large enough

Together with FOX-25 (layout and touch targets on 8 screen widths), the site meets the most common WCAG 2.2 AA requirements we can test automatically. Keyboard use and screen readers still need a manual check.

## How to repeat the test

1. Run the site and visit the pages once.
2. In Chrome, open the page, press F12, choose **Lighthouse**, select **Mobile** and all categories except PWA, and click **Analyze page load**.
3. Or from the command line, with Node.js installed:

   ```powershell
   npx lighthouse https://localhost:44324/sv/stockholm/ --chrome-flags="--ignore-certificate-errors" --view
   ```

Run each page two or three times. Performance scores change a little between runs.
