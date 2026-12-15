using System.Diagnostics;
using NUnit.Framework;
using SauceDemo.Exam.De10.Pages;

namespace SauceDemo.Exam.De10.Tests;

/// <summary>
/// Phiên bản đã thẩm định và sửa lỗi từ bản nháp AI (Y7).
/// Đã loại bỏ tài khoản bịa ("slow_user"), bỏ Thread.Sleep(10000), bỏ ImplicitWait,
/// chuyển sang POM + WebDriverWait tường minh + cấu hình từ appsettings.json.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_PerformanceDraft : BaseTest
{
    [Test]
    public void HandleSlowLogin_VerifiedWithExplicitWait()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        var stopwatch = Stopwatch.StartNew();
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("performance_glitch_user", "secret_sauce");

        Assert.That(inventoryPage.IsLoaded(), Is.True, "Inventory page should load cleanly with WebDriverWait.");
        stopwatch.Stop();

        TestContext.Progress.WriteLine(
            $"[AI_VERIFIED] performance_glitch_user login succeeded in {stopwatch.Elapsed.TotalSeconds:F2}s without Thread.Sleep or ImplicitWait.");

        Assert.Multiple(() =>
        {
            Assert.That(Driver.Url, Does.Contain("inventory.html"));
            Assert.That(inventoryPage.GetTitle(), Is.EqualTo("Products"));
            Assert.That(inventoryPage.GetProductNames(), Has.Count.GreaterThan(0));
        });
    }
}
