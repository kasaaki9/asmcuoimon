# SauceDemo Exam De12 — E2E smoke and viewport checks

Automated UI checks for https://www.saucedemo.com/ using .NET 8, NUnit 4, Selenium WebDriver, explicit waits, and Page Objects.

[![CI](https://github.com/kasaaki9/asmcuoimon/actions/workflows/tests.yml/badge.svg)](https://github.com/kasaaki9/asmcuoimon/actions/workflows/tests.yml)

Repository: [kasaaki9/asmcuoimon](https://github.com/kasaaki9/asmcuoimon). The badge will show a result after the workflow runs on GitHub.

## Team

Replace these placeholders with the actual four group members before submission; names were not provided in the starter material.

- Member 1 — POM and locators: **TBD**
- Member 2 — Smoke flow and explicit waits: **TBD**
- Member 3 — Data-driven tests, parallel execution, and reports: **TBD**
- Member 4 — AI audit, CI, and documentation: **TBD**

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

The smoke test saves a screenshot of the completed order to `screenshots/` after a passing run. Failure screenshots are also captured automatically. The image below is a debug capture showing the two items in Cart; it is not evidence of a passing checkout run.

![SauceDemo cart containing the two selected products](screenshots/Smoke_LoginSortAddTwoCheckoutAndVerifyFooter_20261215_122955994.png)

## Project layout

- `Pages/` — login, inventory, cart, checkout, and shared explicit-wait behavior
- `Tests/` — smoke checkout and JSON-driven viewport/footer tests
- `Config/` — settings loader
- `TestData/` — Desktop, Laptop, and Tablet test cases
- `screenshots/` — failure evidence (generated during a failing run)
- `.github/workflows/tests.yml` — headless CI workflow
- `AI_Audit_Report.md` — prompt, test-case review, and draft defect review

Repository: https://github.com/kasaaki9/asmcuoimon. Add the real team member names and links to merged Pull Requests after the group creates and merges them. The CI status must be verified from the repository's Actions page.
