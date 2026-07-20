# CodeNestWebsite Agent Guidance

## Dev Commands (run from repo root)
- Build: `dotnet build CodeNestWebsite/CodeNestWebsite.csproj`
- Run: `dotnet run --project CodeNestWebsite/CodeNestWebsite.csproj`
- Dev URLs: http://localhost:5012 / https://localhost:7208 (see `Properties/launchSettings.json`)
- No tests, linter, or formatter config exists.

## Project Structure
- **Blazor Server** (.NET 10, InteractiveServer render mode) in `CodeNestWebsite/`
- **Solution:** `CodeNestWebsite.slnx` (not `.sln`)
- **Pages:** `/` → `Index.razor` (single-page landing with sections), `/course/{CourseName}` → `Course.razor`, `/not-found` → `NotFound.razor`
- **Routing:** `Routes.razor` uses `typeof(Program).Assembly` — adding a `.razor` file under `Pages/` is sufficient
- **Services:** `CodeNest.AppState` (singleton), `CodeNest.LanguageService` (scoped); both under namespace `CodeNest` (not `CodeNestWebsite`)

## Localization
- All UI strings live inline in `LanguageService.cs` — no `.resx` files
- Use `@Lang.Get("key")` never hardcode strings
- Languages: Arabic (default, `ar` → RTL), English (`en`), French (`fr`)
- Preference persisted in localStorage (`cn_lang`)
- RTL when `CurrentLanguage == "ar"` (checked via `AppState.IsRTL`)

## Known Quirks
- `Navbar..css` double-dot typo is consistent across csproj, App.razor, and filename — do not "fix" one without updating all three
- CSS files in `wwwroot/css/` are referenced as `<None>` items in csproj (not globbed)
- `BlazorDisableThrowNavigationException` is `true` in csproj
- Videos: **Section/landing page** use YouTube iframes; **course pages** use local mp4 from `wwwroot/courses/{CourseName}/` with custom content-type mappings (mp4/webm/ogg) and `Accept-Ranges: bytes` for seeking
- Static files have custom `FileExtensionContentTypeProvider` (Program.cs:52-67)

## Client-Side State (all localStorage, via `wwwroot/js/app.js`)
| Key | Purpose |
|---|---|
| `cn_theme` | `"light"` / `"dark"` |
| `cn_lang` | `"ar"` / `"en"` / `"fr"` |
| `cn_progress_{courseId}` | `{ watched: [], lastWatched: null }` |
| `cn_testimonials` | JSON array of testimonials |
| `course_comments_{courseName}` | Per-video comments for course pages |

## Persistence & Conventions
- **Comments:** Edit, delete, likes, replies — all persisted to localStorage
- **Course progress:** Tracked per-video via `markVideoCompleted` / `getCourseProgress`
- **Theme:** Dark/light toggle, persisted. CSS custom properties in `global.css`
- **Google Fonts / Icons:** CDN (Outfit, Cairo, Space Mono, Material Icons Round, Font Awesome)
- **Scroll animations:** Elements with `.reveal` class fade in via IntersectionObserver (app.js)
- **Active nav section:** Tracked via scroll position in `registerActiveSection`
- **Git ignores** `wwwroot/videos/*.mp4` and `wwwroot/courses/html/*.mp4` (videos hosted elsewhere)
