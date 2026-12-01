param(
    [string]$BaseUrl = 'http://127.0.0.1:5186',
    [string]$ResultPath = ''
)
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$dest = Join-Path $repo 'docs\screenshots'
$edge = @(
    "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe",
    "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $edge) { throw 'Microsoft Edge not found. Open the app in a browser and capture screenshots manually.' }
try { $null = Invoke-WebRequest "$BaseUrl/health" -UseBasicParsing -TimeoutSec 10 }
catch { throw "Run the actual app first. Health endpoint not reachable: $BaseUrl" }
& $edge --headless --disable-gpu --hide-scrollbars --window-size=1440,960 "--screenshot=$(Join-Path $dest 'dashboard.png')" "$BaseUrl/"
if ($LASTEXITCODE -ne 0) { throw 'Dashboard screenshot failed' }
if ($ResultPath) {
    if (-not $ResultPath.StartsWith('/scan/result/')) { throw 'ResultPath must begin with /scan/result/' }
    & $edge --headless --disable-gpu --hide-scrollbars --window-size=1440,960 "--screenshot=$(Join-Path $dest 'results.png')" "$BaseUrl$ResultPath"
    if ($LASTEXITCODE -ne 0) { throw 'Results screenshot failed' }
}
Write-Host "Genuine screenshots captured from running app at $BaseUrl" -ForegroundColor Green
