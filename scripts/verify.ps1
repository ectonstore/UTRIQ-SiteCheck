$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
Set-Location $repo
Write-Host 'UTRIQ SiteCheck: release verification' -ForegroundColor Cyan
dotnet --info
if ($LASTEXITCODE -ne 0) { throw '.NET SDK check failed' }
dotnet restore .\UTRIQ.SiteCheck.sln
if ($LASTEXITCODE -ne 0) { throw 'Restore failed' }
dotnet build .\UTRIQ.SiteCheck.sln -c Release --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
dotnet test .\UTRIQ.SiteCheck.sln -c Release --no-build
if ($LASTEXITCODE -ne 0) { throw 'Tests failed' }
npm install --no-audit --no-fund
if ($LASTEXITCODE -ne 0) { throw 'npm install failed' }
npm run css:build
if ($LASTEXITCODE -ne 0) { throw 'Tailwind build failed' }
Write-Host 'All executed checks passed.' -ForegroundColor Green
