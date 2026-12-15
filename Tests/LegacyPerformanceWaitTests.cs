using System.Diagnostics;
using NUnit.Framework;
using SauceDemo.Exam.De10.Pages;

namespace SauceDemo.Exam.De10.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacyPerformanceWaitTests : BaseTest
{
    [Test]
    public void LoginSlowUser_ExplicitWait_DisplaysProducts()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        var stopwatch = Stopwatch.StartNew();
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("performance_glitch_user", "secret_sauce");

        Assert.That(inventoryPage.IsLoaded(), Is.True, "Inventory page should load for performance_glitch_user.");
        stopwatch.Stop();

        TestContext.Progress.WriteLine(
            $"[PERF] performance_glitch_user Login elapsed: {stopwatch.Elapsed.TotalSeconds:F2}s (Timeout={Settings.TimeoutSeconds}s)");

        Assert.That(inventoryPage.GetTitle(), Is.EqualTo("Products"));
    }

    [Test]
    public void CheckoutFlow_CompareResponseTime_StandardVsPerformanceGlitch()
    {
        var standardSeconds = MeasureCheckoutFlowSeconds("standard_user", "secret_sauce");
        var glitchSeconds = MeasureCheckoutFlowSeconds("performance_glitch_user", "secret_sauce");

        var diffSeconds = glitchSeconds - standardSeconds;
        TestContext.Progress.WriteLine(
            $"[COMPARE] standard_user={standardSeconds:F2}s | performance_glitch_user={glitchSeconds:F2}s | delta=+{diffSeconds:F2}s");

        Assert.Multiple(() =>
        {
            Assert.That(standardSeconds, Is.LessThan(Settings.TimeoutSeconds),
                "standard_user checkout should stay well below configured timeout.");
            Assert.That(glitchSeconds, Is.GreaterThan(standardSeconds),
                "performance_glitch_user should be measurably slower than standard_user.");
        });
    }

    private double MeasureCheckoutFlowSeconds(string username, string password)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var checkoutPage = new CheckoutPage(Driver, Settings.TimeoutSeconds);

        var sw = Stopwatch.StartNew();
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(username, password);
        Assert.That(inventoryPage.IsLoaded(), Is.True, $"Inventory failed to load for {username}.");

        inventoryPage.AddBackpackToCart();
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(1));

        inventoryPage.GoToCart();
        Assert.That(cartPage.IsLoaded(), Is.True);
        Assert.That(cartPage.GetCartItemNames(), Does.Contain("Sauce Labs Backpack"));

        cartPage.ProceedToCheckout();
        checkoutPage.FillCustomerInfoAndContinue("Nguyen", "Van A", "700000");
        Assert.That(checkoutPage.IsOverviewLoaded(), Is.True, "Checkout overview page should load.");
        Assert.That(checkoutPage.GetOverviewTitle(), Is.EqualTo("Checkout: Overview"));
        Assert.That(checkoutPage.GetTotalText(), Does.StartWith("Total: $"));

        checkoutPage.FinishCheckout();
        Assert.That(checkoutPage.IsOrderComplete(), Is.True, "Order completion banner should be displayed.");
        Assert.That(checkoutPage.GetCompleteHeader(), Is.EqualTo("Thank you for your order!"));
        sw.Stop();

        TestContext.Progress.WriteLine($"[STOPWATCH] {username} full checkout took {sw.Elapsed.TotalSeconds:F2}s");
        return sw.Elapsed.TotalSeconds;
    }
}
