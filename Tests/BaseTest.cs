using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using SauceDemo.Exam.De10.Config;

namespace SauceDemo.Exam.De10.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Y5 & Y6).
/// - Khởi tạo WebDriver theo cấu hình từ appsettings.json (Browser, Headless, WindowSize, TimeoutSeconds).
/// - Ghi log bắt đầu/kết thúc từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        Driver = CreateDriver(Settings);
        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.Name} | Browser={Settings.Browser} | Headless={Settings.Headless} | Timeout={Settings.TimeoutSeconds}s");
    }

    [TearDown]
    public void BaseTearDown()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        TestContext.Progress.WriteLine($"[END]   {testName} | Status={outcome}");

        if (outcome == TestStatus.Failed && Driver != null)
        {
            CaptureFailureScreenshot(testName);
        }

        Driver?.Quit();
        Driver?.Dispose();
    }

    private static IWebDriver CreateDriver(TestSettings settings)
    {
        switch (settings.Browser.Trim().ToLowerInvariant())
        {
            case "chrome":
            {
                var options = new ChromeOptions();
                if (settings.Headless)
                {
                    options.AddArgument("--headless=new");
                }
                options.AddArgument($"--window-size={settings.WindowSize}");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
                options.AddArgument("--disable-gpu");
                options.AddUserProfilePreference("credentials_enable_service", false);
                options.AddUserProfilePreference("profile.password_manager_enabled", false);
                options.AddUserProfilePreference("profile.password_manager_leak_detection", false);
                return new ChromeDriver(options);
            }
            case "edge":
            {
                var options = new EdgeOptions();
                if (settings.Headless)
                {
                    options.AddArgument("--headless=new");
                }
                options.AddArgument($"--window-size={settings.WindowSize}");
                options.AddArgument("--no-sandbox");
                options.AddArgument("--disable-dev-shm-usage");
                return new EdgeDriver(options);
            }
            default:
                throw new NotSupportedException($"Unsupported browser in appsettings.json: '{settings.Browser}'");
        }
    }

    private void CaptureFailureScreenshot(string testName)
    {
        try
        {
            if (Driver is not ITakesScreenshot takesScreenshot)
            {
                return;
            }

            var screenshotsDir = ResolveScreenshotsDirectory();
            Directory.CreateDirectory(screenshotsDir);

            var invalidChars = Path.GetInvalidFileNameChars();
            var safeTestName = new string(testName
                .Select(c => invalidChars.Contains(c) || c == '"' || c == ' ' ? '_' : c)
                .ToArray());

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var filePath = Path.Combine(screenshotsDir, $"FAIL_{safeTestName}_{timestamp}.png");

            takesScreenshot.GetScreenshot().SaveAsFile(filePath);
            TestContext.AddTestAttachment(filePath, "Failure Screenshot");
            TestContext.Progress.WriteLine($"[SCREENSHOT] Saved failure screenshot to: {filePath}");
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[SCREENSHOT_ERROR] Could not capture screenshot: {ex.Message}");
        }
    }

    private static string ResolveScreenshotsDirectory()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "SauceDemo.Exam.De10.csproj")))
            {
                return Path.Combine(dir.FullName, "screenshots");
            }
            dir = dir.Parent;
        }
        return Path.Combine(TestContext.CurrentContext.TestDirectory, "screenshots");
    }
}
