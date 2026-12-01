# Run only AFTER testing, reviewing, and signing in via: gh auth login
$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
Set-Location $repo
git init -b main
git add .
git status --short
Write-Host 'Inspect staged files for sensitive content before proceeding.' -ForegroundColor Yellow
# Continue manually after the audit:
# git commit -m "Initial open-source UTRIQ SiteCheck MVP"
# gh repo create UTRIQ-SiteCheck --public --source . --remote origin --push
