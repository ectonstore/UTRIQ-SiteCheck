"""Offline structural preflight only; not a substitute for dotnet build/test."""
from pathlib import Path
import json
import re
import sys
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parent.parent
PROJECTS = list(ROOT.rglob('*.csproj'))
ERRORS = []

for file in PROJECTS:
    tree = ET.parse(file)
    for element in tree.findall('.//ProjectReference'):
        path = file.parent / element.attrib['Include'].replace('\\', '/')
        if not path.exists():
            ERRORS.append(f'Broken reference: {file.relative_to(ROOT)} -> {path}')

for file in ROOT.rglob('*.json'):
    try:
        json.loads(file.read_text(encoding='utf-8'))
    except Exception as ex:
        ERRORS.append(f'Invalid JSON {file}: {ex}')

sln = (ROOT / 'UTRIQ.SiteCheck.sln').read_text(encoding='utf-8')
for project in PROJECTS:
    if project.name not in sln:
        ERRORS.append(f'Missing project from solution: {project.name}')

expected = [
    'README.md', 'README.ar.md', 'LICENSE', 'CONTRIBUTING.md',
    'SECURITY.md', 'CODE_OF_CONDUCT.md', 'CHANGELOG.md',
    '.github/workflows/ci.yml', '.github/PULL_REQUEST_TEMPLATE.md',
    'docs/ARCHITECTURE.md', 'docs/ROADMAP.md', 'docs/LIMITATIONS.md',
    'src/UTRIQ.SiteCheck.Web/Program.cs',
    'src/UTRIQ.SiteCheck.Web/Views/Home/Index.cshtml',
    'src/UTRIQ.SiteCheck.Web/Views/Scan/Result.cshtml',
]
for item in expected:
    if not (ROOT / item).is_file():
        ERRORS.append(f'Missing required file: {item}')

for file in ROOT.rglob('*'):
    if file.suffix in ('.db', '.pfx', '.key', '.pem'):
        ERRORS.append(f'Prohibited generated secret/database file: {file}')

print(f'Projects: {len(PROJECTS)} | C# files: {len(list(ROOT.rglob("*.cs")))} | Total files: {len([f for f in ROOT.rglob("*") if f.is_file()])}')
if ERRORS:
    for error in ERRORS:
        print('FAIL:', error, file=sys.stderr)
    sys.exit(1)
print('Offline structural preflight: PASS (compilation/tests NOT verified)')
