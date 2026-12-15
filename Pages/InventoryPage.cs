using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Page Object cho trang Danh sách sản phẩm (Inventory) sau khi đăng nhập.
/// Toàn bộ locator đặt private theo chuẩn POM.
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _sortDropdown = By.CssSelector("[data-test='product-sort-container']");
    private readonly By _inventoryItemNames = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _inventoryItemPrices = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By _shoppingCartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _shoppingCartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _addToCartBackpack = By.CssSelector("[data-test='add-to-cart-sauce-labs-backpack']");
    private readonly By _removeBackpack = By.CssSelector("[data-test='remove-sauce-labs-backpack']");
    private readonly By _addToCartBikeLight = By.CssSelector("[data-test='add-to-cart-sauce-labs-bike-light']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 15) : base(driver, timeoutSeconds) { }

    public bool IsLoaded()
    {
        WaitUrlContains("inventory.html");
        return WaitVisible(_pageTitle).Text.Equals("Products", StringComparison.Ordinal);
    }

    public string GetTitle() => GetText(_pageTitle);

    public void SortBy(string sortValue)
    {
        SelectByValue(_sortDropdown, sortValue);
        WaitVisible(_inventoryItemNames);
    }

    public IReadOnlyList<string> GetProductNames() => GetTexts(_inventoryItemNames);

    public IReadOnlyList<decimal> GetProductPrices()
    {
        return GetTexts(_inventoryItemPrices)
            .Select(p => decimal.Parse(p.Replace("$", ""), System.Globalization.CultureInfo.InvariantCulture))
            .ToList();
    }

    public void AddBackpackToCart()
    {
        Click(_addToCartBackpack);
        WaitVisible(_removeBackpack);
    }

    public void AddBikeLightToCart()
    {
        Click(_addToCartBikeLight);
    }

    public int GetCartBadgeCount()
    {
        if (!IsElementVisible(_shoppingCartBadge))
        {
            return 0;
        }
        return int.Parse(GetText(_shoppingCartBadge));
    }

    public void GoToCart()
    {
        Click(_shoppingCartLink);
        WaitUrlContains("cart.html");
    }
}
