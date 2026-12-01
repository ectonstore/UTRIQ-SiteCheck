# Verification record — initial source archive

Date: 2026-12-01.

## Verified in the authoring environment

- All declared source/documentation/test files generated and staged in the archive.
- Static file and solution-reference audit, JSON/XML/YAML parsing, JavaScript syntax check and archive CRC validation (see final response for concrete results).

## NOT executed (do not claim success)

- `dotnet restore` — .NET SDK absent and installer/NuGet unreachable from container.
- `dotnet build` — .NET SDK absent.
- `dotnet test` — .NET SDK absent.
- Actual MVC app launch and screenshots — impossible without .NET runtime.
- NuGet/npm transitive vulnerability/license audit — package restore unavailable.

## Required release gate (Windows)

```powershell
dotnet --info
dotnet restore .\UTRIQ.SiteCheck.sln
dotnet build .\UTRIQ.SiteCheck.sln -c Release --no-restore
dotnet test .\UTRIQ.SiteCheck.sln -c Release --no-build --logger "console;verbosity=normal"
npm install
npm run css:build
dotnet run --project .\src\UTRIQ.SiteCheck.Web --no-launch-profile --urls http://127.0.0.1:5186
```

Open the app at `http://127.0.0.1:5186`. Confirm dashboard, language switch, responsive dark theme, history, safe public scan, progress, HTML/JSON report downloads, and screenshot capture. The GitHub Actions workflow repeats build/tests/CSS on every PR.
