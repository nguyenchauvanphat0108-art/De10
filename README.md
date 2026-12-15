# SauceDemo.Exam.De10 — Đề 10: Performance Glitch & Explicit Wait

[![Automated Tests CI](https://github.com/nguyenchauvanphat0108-art/De10/actions/workflows/tests.yml/badge.svg)](https://github.com/nguyenchauvanphat0108-art/De10/actions/workflows/tests.yml)

- **Repository GitHub Public:** https://github.com/nguyenchauvanphat0108-art/De10

## 1. Giới thiệu
- **Môn học:** Kiểm thử nâng cao bằng AI (.NET) — FPT Polytechnic
- **Mã đề:** `DE-10` — Kiểm thử Tài khoản Chậm (`performance_glitch_user`) & Tối ưu Chờ Tường minh
- **Hệ thống kiểm thử:** `https://www.saucedemo.com/`
- **Thành viên nhóm (4 người):**
  - Thành viên 1 (Architect / POM): Nguyễn Châu Văn Phát - TB02274
  - Thành viên 2 (Automation & Explicit Wait): Cho Hoàng Hiếu Trung - TB02324
  - Thành viên 3 (Data-Driven, Parallel & Report): Trần Phúc Thiên - TB02226
  - Thành viên 4 (AI Audit, Git PR, CI/CD & Docs): Trần Phạm Hoàng Minh - TB02231

## 2. Công nghệ & Kiến trúc
- **.NET 8 / C#**
- **NUnit 4** + `NUnit3TestAdapter` (`[Parallelizable(ParallelScope.Fixtures)]`, `[TestCaseSource]`)
- **Selenium WebDriver 4.25** + `WebDriverWait` (không sử dụng `Thread.Sleep` hoặc `ImplicitWait`)
- **GitHub Actions CI** (Chrome Headless + upload artifact `.trx` & `screenshots/`)

### Cấu trúc thư mục
```text
SauceDemo.Exam.De10/
├── .github/workflows/tests.yml       # CI/CD chạy Chrome Headless & upload .trx
├── Config/TestSettings.cs            # Đọc cấu hình appsettings.json & env HEADLESS
├── Models/PerformanceScenario.cs     # Model cho dữ liệu kiểm thử JSON
├── Pages/
│   ├── BasePage.cs                   # Các hàm chờ tường minh WebDriverWait dùng chung
│   ├── LoginPage.cs                  # POM trang đăng nhập
│   ├── InventoryPage.cs              # POM danh sách sản phẩm & sắp xếp
│   ├── CartPage.cs                   # POM giỏ hàng
│   └── CheckoutPage.cs               # POM luồng thanh toán
├── TestData/performance_users.json   # 7 kịch bản Data-Driven (Login, Sort, AddToCart, Checkout)
├── Tests/
│   ├── BaseTest.cs                   # Khởi tạo WebDriver, log tiến trình, chụp ảnh khi FAIL
│   ├── LegacyPerformanceWaitTests.cs # Kiểm thử performance_glitch_user & so sánh Stopwatch
│   ├── PerformanceDataDrivenTests.cs # Chạy 7 kịch bản JSON qua [TestCaseSource]
│   └── AI_Generated_Draft.cs         # Code AI đã được thẩm định & chuẩn hóa
├── AI_Audit_Report.md                # Báo cáo chọn lọc test case & bắt lỗi AI
├── appsettings.json                  # BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize
└── screenshots/                      # Ảnh lỗi tự động & minh chứng 3 lần chạy xanh
```

## 3. Cách chạy kiểm thử
Khôi phục gói và build:
```bash
dotnet restore
dotnet build
```

Chạy kiểm thử và xuất báo cáo `.trx`:
```bash
dotnet test --no-build --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

Chạy chế độ Chrome Headless (giống GitHub Actions CI):
- PowerShell (Windows):
```powershell
$env:HEADLESS="true"
dotnet test --no-build --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```
- Bash (Linux / macOS / CI):
```bash
HEADLESS=true dotnet test --no-build --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

## 4. Quy trình Git Branch / Pull Request & Kết quả
- **Quy trình phân nhánh nhóm:**
  - `feat/checkout-summary-pom` (Thành viên 1 & 2): Bổ sung kiểm tra `IsOverviewLoaded()` / `IsOrderComplete()` và xác thực tổng tiền checkout trong POM.
  - `test/performance-data-coverage` (Thành viên 3): Bổ sung kịch bản `Glitch_Sort_PriceLowToHigh` vào `TestData/performance_users.json`.
  - `docs/ci-audit-checklist` (Thành viên 4): Cập nhật tài liệu nhóm, link CI badge và báo cáo thẩm định AI.
- Toàn bộ 9 test case ban đầu (và 10 test case sau khi gộp nhánh data-driven) chạy xanh ổn định không dùng `Thread.Sleep`:
  - Minh chứng 3 lần chạy xanh: `screenshots/three_consecutive_green_runs.png`
  - Minh chứng 3 Pull Request đã merge vào `main`: `screenshots/pr_merged.png`
  - Minh chứng GitHub Actions `Automated Tests CI` chạy xanh: `screenshots/ci_green_actions.png`
