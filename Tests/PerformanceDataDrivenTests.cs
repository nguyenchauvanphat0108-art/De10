using System.Diagnostics;
using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Exam.De10.Models;
using SauceDemo.Exam.De10.Pages;

namespace SauceDemo.Exam.De10.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class PerformanceDataDrivenTests : BaseTest
{
    public static IEnumerable<TestCaseData> GetScenarios()
    {
        var jsonPath = Path.Combine(AppContext.BaseDirectory, "TestData", "performance_users.json");
        var jsonContent = File.ReadAllText(jsonPath);
        var scenarios = JsonSerializer.Deserialize<List<PerformanceScenario>>(jsonContent)
                        ?? throw new InvalidOperationException("Failed to deserialize performance_users.json");

        foreach (var scenario in scenarios)
        {
            yield return new TestCaseData(scenario).SetName(scenario.CaseName);
        }
    }

    [TestCaseSource(nameof(GetScenarios))]
    public void ExecutePerformanceScenario_WithinExpectedThreshold(PerformanceScenario scenario)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var checkoutPage = new CheckoutPage(Driver, Settings.TimeoutSeconds);

        var stopwatch = Stopwatch.StartNew();

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(scenario.Username, scenario.Password);
        Assert.That(inventoryPage.IsLoaded(), Is.True, "Products page should load after login.");

        switch (scenario.Action)
        {
            case "Login":
                Assert.That(inventoryPage.GetTitle(), Is.EqualTo("Products"));
                break;

            case "Sort":
                inventoryPage.SortBy(scenario.SortValue);
                var prices = inventoryPage.GetProductPrices();
                if (scenario.SortValue == "lohi")
                {
                    Assert.That(prices, Is.Ordered.Ascending, "Prices should be sorted low-to-high.");
                }
                else if (scenario.SortValue == "hilo")
                {
                    Assert.That(prices, Is.Ordered.Descending, "Prices should be sorted high-to-low.");
                }
                break;

            case "AddToCart":
                inventoryPage.AddBackpackToCart();
                Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(1));
                inventoryPage.GoToCart();
                Assert.That(cartPage.IsLoaded(), Is.True);
                Assert.That(cartPage.GetCartItemNames(), Does.Contain("Sauce Labs Backpack"));
                break;

            case "Checkout":
                inventoryPage.AddBackpackToCart();
                inventoryPage.GoToCart();
                Assert.That(cartPage.IsLoaded(), Is.True);
                cartPage.ProceedToCheckout();
                checkoutPage.FillCustomerInfoAndContinue("Test", "User", "700000");
                Assert.That(checkoutPage.GetTotalText(), Does.StartWith("Total: $"));
                checkoutPage.FinishCheckout();
                Assert.That(checkoutPage.GetCompleteHeader(), Is.EqualTo("Thank you for your order!"));
                break;

            default:
                Assert.Fail($"Unknown scenario action: {scenario.Action}");
                break;
        }

        stopwatch.Stop();
        var elapsedSeconds = stopwatch.Elapsed.TotalSeconds;

        TestContext.Progress.WriteLine(
            $"[DATA-DRIVEN] {scenario.CaseName} | User={scenario.Username} | Action={scenario.Action} | Elapsed={elapsedSeconds:F2}s | MaxAllowed={scenario.MaxAllowedSeconds:F2}s");

        Assert.That(elapsedSeconds, Is.LessThanOrEqualTo(scenario.MaxAllowedSeconds),
            $"Scenario '{scenario.CaseName}' exceeded threshold of {scenario.MaxAllowedSeconds}s (actual: {elapsedSeconds:F2}s).");
    }
}
