# SauceDemo Exam De12 — E2E smoke and viewport checks

Automated UI checks for https://www.saucedemo.com/ using .NET 8, NUnit 4, Selenium WebDriver, explicit waits, and Page Objects.

[![CI](https://github.com/kasaaki9/asmcuoimon/actions/workflows/tests.yml/badge.svg)](https://github.com/kasaaki9/asmcuoimon/actions/workflows/tests.yml)

Public repository: [kasaaki9/asmcuoimon](https://github.com/kasaaki9/asmcuoimon). Green run evidence: [PR #2 checks, 7/7 passed](https://github.com/kasaaki9/asmcuoimon/actions/runs/49477066070), [post-merge main run](https://github.com/kasaaki9/asmcuoimon/actions/runs/49477350956), and its successful rerun (attempt 2).

## Team

Two GitHub contributors are confirmed. Add the other group members and assign the actual work before submission.

- HieuXD ([@Hieulazy](https://github.com/Hieulazy)) — POM and test implementation
- hocodedoc ([@kasaaki9](https://github.com/kasaaki9)) — repository owner and review
- Group member 3 — **TBD**
- Group member 4 — **TBD**

## Run locally

Prerequisites: .NET 8 SDK, Google Chrome, and network access to SauceDemo. Selenium Manager resolves the matching ChromeDriver.

```bash
dotnet restore SauceDemo.Exam.De12.csproj
dotnet build SauceDemo.Exam.De12.csproj --configuration Release
dotnet test SauceDemo.Exam.De12.csproj --configuration Release \
  --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

Headless run (PowerShell):

```powershell
$env:HEADLESS = 'true'
dotnet test SauceDemo.Exam.De12.csproj --configuration Release
```

Settings are in `appsettings.json`. `HEADLESS=true` overrides the configured headless value. The six viewport cases are loaded from `TestData/smoke_viewport_cases.json`. Failed tests save a PNG and attach it to the NUnit test result; TRX reports and screenshots are uploaded by GitHub Actions.

## Screenshots

The smoke test saves a screenshot of the completed order to `screenshots/` after a passing run. Failure screenshots are also captured automatically. These checkout-complete images came from successful GitHub Actions runs.

- [PR #2 run](screenshots/smoke_checkout_success_pr2.png)
- [Post-merge main run](screenshots/smoke_checkout_success_main.png)
- [Earlier successful CI run](screenshots/smoke_checkout_success_github_actions.png)

## Git and pull requests

Use a separate branch per contributor and Conventional Commit messages, for example `feat: add checkout flow`, `fix: wait for cart page`, `test: cover footer links`, `ci: upload trx artifacts`, and `docs: update README`. Open pull requests into `main`, wait for the required Actions check to pass, and merge only after review. [PR #1](https://github.com/kasaaki9/asmcuoimon/pull/1) and [PR #2](https://github.com/kasaaki9/asmcuoimon/pull/2) are merged.

## Project layout

- `Pages/` — login, inventory, cart, checkout, and shared explicit-wait behavior
- `Tests/` — smoke checkout and JSON-driven viewport/footer tests
- `Config/` — settings loader
- `TestData/` — Desktop, Laptop, and Tablet test cases
- `screenshots/` — failure evidence (generated during a failing run)
- `.github/workflows/tests.yml` — headless CI workflow
- `AI_Audit_Report.md` — prompt, test-case review, and draft defect review

The workflow uploads TRX reports and screenshots as the `test-results-and-screenshots` artifact. The latest verified TRX run contains 7 passed and 0 failed. Two group member names are still needed to replace the TBD entries above.
