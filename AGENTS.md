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
- InteractiveServer render mode (Program.cs:59-60)
- MP4 files served as video/mp4 via custom StaticFileOptions (Program.cs:51-56)
- No .sln file - build directly via .csproj
- No test project - tests would go in `CodeNestWebsite.Tests/` if added
- **Known issue:** `Navbar..css` has a double-dot typo in csproj (line 16)
