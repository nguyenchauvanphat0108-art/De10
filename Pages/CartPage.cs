using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Page Object cho trang Giỏ hàng (Cart).
/// </summary>
public class CartPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _cartItemNames = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");
    private readonly By _continueShoppingButton = By.CssSelector("[data-test='continue-shopping']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 15) : base(driver, timeoutSeconds) { }

    public bool IsLoaded()
    {
        WaitUrlContains("cart.html");
        return WaitVisible(_pageTitle).Text.Equals("Your Cart", StringComparison.Ordinal);
    }

    public IReadOnlyList<string> GetCartItemNames() => GetTexts(_cartItemNames);

    public void ProceedToCheckout()
    {
        Click(_checkoutButton);
        WaitUrlContains("checkout-step-one.html");
    }

    public void ContinueShopping()
    {
        Click(_continueShoppingButton);
        WaitUrlContains("inventory.html");
    }
}
