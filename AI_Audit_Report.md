# AI review report — Exam 12

## Prompt used

> Propose test cases for SauceDemo UI smoke testing. Cover login with the standard test account, ascending price sort, adding the first two sorted products to cart, successful checkout, footer copyright, and the Twitter, Facebook, and LinkedIn footer links. Include Desktop (1920x1080), Laptop (1366x768), and Tablet (768x1024) viewports. For each social link specify expected href and target. Prefer stable data-test/id locators, Page Objects, explicit waits, and NUnit data-driven cases. Do not assume a new tab's current URL changes when clicking a target="_blank" link. List assumptions that need verification against the live page.

## Test-case selection

| Proposed case | Decision | Reason |
|---|---|---|
| Login, sort price ascending, add first two, checkout | KEEP | Core smoke journey and business completion can be asserted with the confirmation heading. |
| Verify footer copyright and all three social href/target values | KEEP | Directly covers the stated footer requirement without navigating away from the page. |
| Run footer/sorting checks at desktop, laptop, and tablet sizes | KEEP | Exercises all requested viewport classes through JSON-backed NUnit cases. |
| Click a social link and assert the current tab URL contains the social domain | CHANGE | The anchors use target="_blank"; the original tab remains on SauceDemo. Assert href and target instead. |
| Use a fixed delay before checking the inventory page | REJECT | A fixed delay is flaky and violates the explicit-wait requirement. Wait for the page's stable title element. |
| Expect every social link to share one generic URL | REJECT | Each network has its own destination. Verify each configured href separately. |

## AI draft defects found and corrected

| Defect | Draft behavior | Why it is wrong / verification | Correction |
|---|---|---|---|
| Invented footer selector | `[data-test='footer-twitter']` | SauceDemo uses `[data-test='social-twitter']`; the guessed selector does not identify the live anchor. | Read the real social anchor through `InventoryPage` and its private locator. |
| Fixed sleep | `Thread.Sleep(2000)` | Timing varies across machines and the wait does not prove the needed condition. | Page Object actions and explicit waits use `WebDriverWait`. |
| Wrong tab assumption | Clicked the link then asserted `driver.Url` | The anchor opens a new tab (`target="_blank"`), leaving the original URL unchanged. | Verify the anchor's exact href and target without navigating away. |
| No NUnit test attribute / unmanaged setup | Draft exposed a helper only | It could not run as a test and had no controlled browser/config lifecycle. | Replaced implementation with a Page Object-based review helper; executable coverage lives in `SmokeViewportTests`. |

The first three issues are stated in the starter draft and its review comments; the corrected file now uses shared Page Objects. A real run against SauceDemo confirmed the social footer and showed that its current X link is `https://x.com/saucelabs`.

## Review checklist

- [x] No `Thread.Sleep` remains in project source.
- [x] Page locators are private to Page Object classes; tests do not call `By.*`.
- [x] Assertions cover checkout completion and footer values.
- [x] Base URL, browser, headless mode, timeout, and default viewport load from `appsettings.json`.
- [x] Six JSON-driven cases include Desktop, Laptop, Tablet and all three social networks.
- [ ] Three consecutive green local/CI runs with screenshots: record after executing in an environment with Chrome and SauceDemo access.
- [ ] Live-site href verification and GitHub CI green status: confirm after running against the live site and publishing the repository.


## Latest live-site observations

A real headless run reached SauceDemo and completed 4 of 7 cases. It confirmed the footer's Twitter/X destination is `https://x.com/saucelabs`; the two JSON expectations were updated accordingly. The Cart page was visibly reached, but the page-ready assertion was too strict; it was changed to wait for the Cart route and heading text. These last two corrections still need a browser run to confirm.

A later run in the Codex execution environment could not start ChromeDriver because Selenium Manager could not reach the Chrome for Testing metadata endpoint. That run is an environment/setup failure and does not verify the code changes.
