# CodeNestWebsite Agent Guidance

## Project Overview
- Blazor Server app (.NET 10) in `CodeNestWebsite/` directory
- Localization: Arabic (default), English, French
- State: `AppState` (singleton), `LanguageService` (scoped)

## Development Commands
**From repository root:**
- Build: `dotnet build CodeNestWebsite/CodeNestWebsite.csproj`
- Run: `dotnet run --project CodeNestWebsite/CodeNestWebsite.csproj`

## Code Organization
- **Components:** `CodeNestWebsite/Components/` (Razor pages/components)
- **Styles:** `CodeNestWebsite/wwwroot/css/` (page-specific CSS, referenced as None items in csproj)
- **Services:** `AppState.cs`, `LanguageService.cs`
- **Config:** `appsettings.json`, `appsettings.Development.json`

## Notable Details
- Default culture is Arabic (`ar`), not English
- InteractiveServer render mode (Program.cs:68-69)
- Videos are YouTube iframes, not local mp4 files
- Progress tracking & comments: localStorage-based (via JSInterop)
- Comments support: edit, delete, likes, replies, persisted to localStorage
- All UI text uses LanguageService keys — never hardcode strings
- No .sln file - build directly via .csproj
- **Known issue:** `Navbar..css` has a double-dot typo in csproj (line 16)
