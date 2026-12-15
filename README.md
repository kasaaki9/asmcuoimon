# Đề 12 — Kiểm thử E2E SauceDemo

Bộ kiểm thử giao diện tự động cho [SauceDemo](https://www.saucedemo.com/) được xây dựng bằng .NET 8, NUnit 4 và Selenium WebDriver. Dự án áp dụng Page Object Model (POM), explicit wait và kiểm thử hướng dữ liệu.

[![Trạng thái GitHub Actions](https://github.com/kasaaki9/asmcuoimon/actions/workflows/tests.yml/badge.svg)](https://github.com/kasaaki9/asmcuoimon/actions/workflows/tests.yml)

**Repository Public:** [kasaaki9/asmcuoimon](https://github.com/kasaaki9/asmcuoimon)

Bằng chứng chạy xanh: [CI của PR #2 — 7/7 test đạt](https://github.com/kasaaki9/asmcuoimon/actions/runs/49477066070), [CI trên nhánh main](https://github.com/kasaaki9/asmcuoimon/actions/runs/49477350956). GitHub Actions cũng lưu file TRX và ảnh chụp trong artifact.

## Thành viên nhóm

Repo hiện xác nhận được hai contributor. Điền tên thật của hai thành viên còn lại trước khi nộp.

- HieuXD ([@Hieulazy](https://github.com/Hieulazy)) — code và kiểm thử
- hocodedoc ([@kasaaki9](https://github.com/kasaaki9)) — chủ repository, contributor
- Thành viên 3 — **cần bổ sung tên**
- Thành viên 4 — **cần bổ sung tên**

## Công nghệ

- .NET 8 và C#
- NUnit 4
- Selenium WebDriver
- GitHub Actions, Chrome Headless và báo cáo TRX

## Cài đặt và chạy test

Yêu cầu: .NET 8 SDK, Google Chrome và kết nối mạng tới SauceDemo. Selenium Manager tự tìm ChromeDriver tương thích.

```powershell
dotnet restore SauceDemo.Exam.De12.csproj
dotnet build SauceDemo.Exam.De12.csproj --configuration Release
dotnet test SauceDemo.Exam.De12.csproj --configuration Release --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

Chạy Chrome có giao diện để demo:

```powershell
$env:HEADLESS = 'false'
dotnet test --filter "FullyQualifiedName~Smoke_LoginSortAddTwoCheckoutAndVerifyFooter"
```

Chạy headless như GitHub Actions:

```powershell
$env:HEADLESS = 'true'
dotnet test SauceDemo.Exam.De12.csproj --configuration Release
```

Cấu hình BaseUrl, Browser, Headless, TimeoutSeconds và WindowSize nằm trong `appsettings.json`. Sáu ca Desktop, Laptop và Tablet được nạp từ `TestData/smoke_viewport_cases.json`.

## Phạm vi kiểm thử

- Đăng nhập, sắp xếp sản phẩm theo giá tăng dần, thêm hai sản phẩm vào giỏ và hoàn tất checkout.
- Kiểm tra nội dung bản quyền ở footer cùng href và target của liên kết X/Twitter, Facebook và LinkedIn.
- Chạy các ca dữ liệu trên ba kích thước màn hình: Desktop, Laptop và Tablet.
- Chạy song song theo fixture, ghi log, xuất TRX và tự chụp ảnh khi test thất bại.

## Ảnh kết quả

Các ảnh dưới đây được chụp ở trang hoàn tất đơn hàng trong những lần GitHub Actions chạy thành công.

![Checkout thành công trong CI của PR #2](screenshots/smoke_checkout_success_pr2.png)

![Checkout thành công trên nhánh main](screenshots/smoke_checkout_success_main.png)

![Checkout thành công trong một lần CI trước](screenshots/smoke_checkout_success_github_actions.png)

Ảnh lỗi được lưu tự động vào `screenshots/` và đính kèm kết quả test. Artifact `test-results-and-screenshots` chứa TRX cùng ảnh của mỗi lần chạy CI.

## Git và Pull Request

Mỗi phần việc nên được thực hiện trên một nhánh riêng. Commit theo Conventional Commits, ví dụ: `feat: add checkout flow`, `fix: wait for cart page`, `test: cover footer links`, `ci: upload trx artifacts`, `docs: update README`.

Các PR đã merge vào `main`: [PR #1](https://github.com/kasaaki9/asmcuoimon/pull/1), [PR #2](https://github.com/kasaaki9/asmcuoimon/pull/2), [PR #3](https://github.com/kasaaki9/asmcuoimon/pull/3) và [PR #4](https://github.com/kasaaki9/asmcuoimon/pull/4). Workflow yêu cầu test GitHub Actions hoàn tất xanh trước khi merge.

## Cấu trúc dự án

- `Pages/` — Page Object cho đăng nhập, sản phẩm, giỏ hàng và checkout
- `Tests/` — luồng smoke và test footer/viewport hướng dữ liệu
- `Config/` — đọc cấu hình kiểm thử
- `TestData/` — dữ liệu JSON cho sáu ca kiểm thử
- `screenshots/` — ảnh checkout thành công và ảnh khi test lỗi
- `.github/workflows/tests.yml` — workflow chạy Chrome Headless và tải artifact
- `AI_Audit_Report.md` — prompt, chọn lọc test case và thẩm định lỗi AI

**Kết quả CI đã xác nhận:** 7 test đạt, 0 test lỗi. Bổ sung tên hai thành viên còn lại trước khi nộp bài.
