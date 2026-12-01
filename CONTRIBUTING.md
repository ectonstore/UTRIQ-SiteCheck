# Contributing to UTRIQ SiteCheck

Thank you for helping improve the project. We favor small, well-tested changes over wide refactors.

1. Check existing issues before starting large work; open a discussion/issue for scope changes.
2. Fork, create a branch (`fix/robots-rules`), and work exclusively with public/non-sensitive test data.
3. Run `dotnet restore`, `dotnet build -c Release`, `dotnet test -c Release`, and `npm run css:build` after `npm install`.
4. Add deterministic tests using local HTML fixtures/fake HTTP transport. **Do not run scanning tests against third-party websites.**
5. Update both READMEs when changing a user-visible workflow; update `CHANGELOG.md` for behavior changes.
6. Open a pull request, describe the behavior change, risks, tests run, and link relevant issues.

C# coding style: nullable enabled, explicit boundaries, DI, cancellation tokens for I/O, do not log full response bodies, and never disable the network allow/deny checks to make tests pass. Razor output must remain encoded and bilingual.

We enforce the [Code of Conduct](CODE_OF_CONDUCT.md). For vulnerabilities, follow [SECURITY.md](SECURITY.md) rather than opening a public issue.
