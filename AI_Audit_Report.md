# BÁO CÁO THẨM ĐỊNH AI (Y7) — ĐỀ 10: Kiểm thử Tài khoản Chậm (performance_glitch_user) & Tối ưu Chờ Tường minh

[![Automated Tests CI](https://github.com/nguyenchauvanphat0108-art/De10/actions/workflows/tests.yml/badge.svg)](https://github.com/nguyenchauvanphat0108-art/De10/actions/workflows/tests.yml)

- **Repository GitHub:** https://github.com/nguyenchauvanphat0108-art/De10
- **Nhóm:** Nhóm Đề 10 (4 thành viên):
  - Thành viên 1 (Architect / POM): Nguyễn Châu Văn Phát - TB02274
  - Thành viên 2 (Automation & Explicit Wait): Cho Hoàng Hiếu Trung - TB02324
  - Thành viên 3 (Data-Driven, Parallel & Report): Trần Phúc Thiên - TB02226
  - Thành viên 4 (AI Audit, Git PR, CI/CD & Docs): Trần Phạm Hoàng Minh - TB02231
- **Thành viên phụ trách chính (M4):** Trần Phạm Hoàng Minh - TB02231 (AI Audit, Git PR, CI/CD & Docs)
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator và assertion đều phải đối chiếu trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case

```text
Hãy đóng vai QA Automation Engineer với Selenium WebDriver (.NET 8 + NUnit 4).
Hệ thống kiểm thử: https://www.saucedemo.com/
Đề tài: Kiểm thử hiệu năng tài khoản chậm (performance_glitch_user) so sánh với standard_user và tối ưu bằng Explicit Wait (WebDriverWait), tuyệt đối không dùng Thread.Sleep.
Hãy sinh danh sách các test case (gồm cả kịch bản Login, Sort, Add to Cart, Checkout và trường hợp tiêu cực/edge case) kèm locator và điều kiện kiểm tra.
```

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)
> *(Thẩm định 7 test case AI đề xuất, trong đó có 5 ca BỎ/SỬA kèm lý do đối chiếu thực tế trên `saucedemo.com`)*

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|---------------------------|-----------------------------|----------------|
| 1   | Đăng nhập `performance_glitch_user` và chờ tường minh tiêu đề `Products` hiển thị | **GIỮ** | Đúng trọng tâm đề bài, kiểm chứng `WebDriverWait` thay cho `Thread.Sleep` khi tài khoản bị trễ phản hồi ~5s. |
| 2   | So sánh thời gian checkout đầy đủ giữa `standard_user` và `performance_glitch_user` | **GIỮ** | Bao phủ trọn vẹn luồng thêm giỏ hàng + checkout và đo chênh lệch bằng `Stopwatch`. |
| 3   | Đăng nhập bằng tài khoản `slow_user` với mật khẩu `secret_sauce` | **SỬA** | AI bịa tên user `slow_user` không tồn tại trên `saucedemo.com` (sẽ báo lỗi `Epic sadface`). Phải sửa thành `performance_glitch_user`. |
| 4   | Chờ trang Inventory tải xong bằng `Thread.Sleep(10000)` và kiểm tra URL chứa `"inventory"` | **SỬA** | Vi phạm quy tắc cấm `Thread.Sleep` và assert lỏng lẻo (URL có thể đổi trước khi DOM render xong). Phải sửa thành `WebDriverWait` chờ `inventory.html` + tiêu đề `[data-test='title']` có text `"Products"`. |
| 5   | Nhấn nút "Forgot Password" trên trang Login để kiểm tra reset mật khẩu cho tài khoản chậm | **BỎ** | Trên giao diện thật `https://www.saucedemo.com/` hoàn toàn không có tính năng hay nút "Forgot Password" (AI tự bịa tính năng). |
| 6   | Lọc sản phẩm theo giá trên `performance_glitch_user` bằng `By.XPath("//select/option[3]")` | **SỬA** | XPath theo vị trí chỉ mục dễ gãy; trên trang thật dropdown có `[data-test='product-sort-container']` và giá trị `lohi` / `hilo`. Chuyển sang `SelectElement` + `data-test` trong `InventoryPage`. |
| 7   | Kiểm tra thanh toán bằng thẻ tín dụng thật qua cổng Stripe tích hợp | **BỎ** | `saucedemo.com` chỉ có form thông tin `firstName`, `lastName`, `postalCode` giả lập, không có bước nhập thẻ tín dụng hay cổng thanh toán ngoài. |

## 3. Biên bản Bắt lỗi AI (BẮT BUỘC — đối chiếu `Tests/AI_Generated_Draft.cs`)
> *(Kết quả rà soát và kiểm chứng trực tiếp trên trang thật `https://www.saucedemo.com/`)*

| STT | Loại lỗi | Đoạn code AI viết sai trong `AI_Generated_Draft.cs` | Giải thích vì sao sai & Cách phát hiện trên trang thật | Cách nhóm đã sửa |
|-----|----------|-----------------------------------------------------|--------------------------------------------------------|------------------|
| 1   | Bịa dữ liệu tài khoản | `driver.FindElement(By.Id("user-name")).SendKeys("slow_user");` | Trên `saucedemo.com`, danh sách tài khoản hợp lệ dưới chân trang Login chỉ có `standard_user`, `locked_out_user`, `problem_user`, `performance_glitch_user`, `error_user`, `visual_user`. Dùng `slow_user` bị từ chối đăng nhập. | Đổi thành `"performance_glitch_user"` và tách dữ liệu test ra `TestData/performance_users.json`. |
| 2   | Dùng `Thread.Sleep` cứng | `Thread.Sleep(10000);` | Chờ cứng 10 giây làm chậm bộ test ngay cả khi trang đã tải xong sau 5s, vi phạm yêu cầu cốt lõi của Đề 10 (không `Thread.Sleep`). | Xóa hoàn toàn `Thread.Sleep`, thay bằng `WebDriverWait` trong `BasePage.WaitVisible` và `BasePage.WaitUrlContains` đọc `TimeoutSeconds` từ `appsettings.json`. |
| 3   | Trộn `ImplicitWait` cục bộ | `driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(15);` | Đặt `ImplicitWait` sau khi click Login không chờ điều kiện nghiệp vụ mà còn gây xung đột thời gian chờ nếu kết hợp với `WebDriverWait`. | Xóa `ImplicitWait`, cấu hình `WebDriverWait` với `IgnoreExceptionTypes(NoSuchElementException, StaleElementReferenceException)` trong `BasePage`. |
| 4   | Vi phạm POM & Assert lỏng lẻo | `driver.FindElement(By.Id(...))` và `Assert.That(driver.Url, Does.Contain("inventory"));` | Test gọi trực tiếp `By.Id` thay vì đi qua Page Object; class thiếu `[TestFixture]`/`[Test]`, không kế thừa `BaseTest`, và chỉ kiểm tra URL mà chưa kiểm tra tiêu đề `"Products"` & danh sách sản phẩm hiển thị. | Tái cấu trúc `AI_Generated_PerformanceDraft` kế thừa `BaseTest`, gắn `[TestFixture]` + `[Parallelizable(ParallelScope.Fixtures)]`, gọi `LoginPage` & `InventoryPage`, assert URL, tiêu đề `"Products"` và số lượng sản phẩm > 0. |

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [x] 1. Không còn `Thread.Sleep` trong toàn bộ dự án.
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên `saucedemo.com` (ưu tiên `data-test`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (`Products`, danh sách giá sắp xếp, `Sauce Labs Backpack`, `Thank you for your order!`).
- [x] 5. Không hardcode cấu hình/dữ liệu test (đã tách ra `appsettings.json` và `TestData/performance_users.json`).
- [x] 6. Chạy xanh ổn định 3 lần liên tiếp ở local và Chrome headless CI.

## 5. Quy trình GitHub PR & Kiểm chứng CI/CD
- Repository công khai: https://github.com/nguyenchauvanphat0108-art/De10
- Workflow CI (`.github/workflows/tests.yml`) tự động chạy khi `push` và `pull_request` vào `main` ở chế độ `HEADLESS=true` trên `ubuntu-latest`.
- Các nhánh thành viên (`feat/checkout-summary-pom`, `test/performance-data-coverage`, `docs/ci-audit-checklist`) đều được kiểm tra build & test qua Pull Request trước khi merge vào `main`.
