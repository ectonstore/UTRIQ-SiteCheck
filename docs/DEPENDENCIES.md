# Dependency and licensing notes

Direct project dependencies (declared in `.csproj` and `package.json`):

| Dependency | Version pinned | License family | Purpose |
|---|---|---|---|
| .NET / ASP.NET Core | 10 LTS | MIT / Microsoft notices | Runtime and MVC |
| EF Core SQLite | 10.0.15 | MIT | Local SQLite persistence |
| AngleSharp | 1.10.5 | MIT | HTML parser |
| xUnit v2 | 2.9.3 | Apache-2.0 | Test framework |
| xunit.runner.visualstudio | 3.1.1 | Apache-2.0 | Test discovery |
| Microsoft.NET.Test.Sdk | 17.14.1 | MIT | Test execution |
| Tailwind CSS | 3.4.17 | MIT | CSS utility build |

**Caution:** exact transitive package licenses **must be audited after `dotnet restore` and `npm install`**. These are expected compatible licenses, not a claim that a fresh machine executed an automated dependency audit. Do not import commercial artwork, proprietary fonts or vendor secrets in PRs.
