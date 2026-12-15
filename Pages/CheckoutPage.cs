using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Page Object cho luồng Thanh toán (Checkout Step One, Step Two và Complete).
/// </summary>
public class CheckoutPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _totalLabel = By.CssSelector("[data-test='total-label']");
    private readonly By _finishButton = By.CssSelector("[data-test='finish']");
    private readonly By _completeHeader = By.CssSelector("[data-test='complete-header']");
    private readonly By _backHomeButton = By.CssSelector("[data-test='back-to-products']");

    public CheckoutPage(IWebDriver driver, int timeoutSeconds = 15) : base(driver, timeoutSeconds) { }

    public void FillCustomerInfoAndContinue(string firstName, string lastName, string postalCode)
    {
        WaitUrlContains("checkout-step-one.html");
        Type(_firstNameInput, firstName);
        Type(_lastNameInput, lastName);
        Type(_postalCodeInput, postalCode);
        Click(_continueButton);
        WaitUrlContains("checkout-step-two.html");
    }

    public string GetOverviewTitle() => GetText(_pageTitle);

    public bool IsOverviewLoaded() => WaitUrlContains("checkout-step-two.html") && WaitVisible(_totalLabel).Displayed;

    public string GetTotalText() => GetText(_totalLabel);

    public void FinishCheckout()
    {
        WaitVisible(_totalLabel);
        Click(_finishButton);
        WaitUrlContains("checkout-complete.html");
    }

    public string GetCompleteHeader() => GetText(_completeHeader);

    public bool IsOrderComplete() => IsElementVisible(_completeHeader) && GetCompleteHeader().Equals("Thank you for your order!", StringComparison.Ordinal);

    public void BackToProducts()
    {
        Click(_backHomeButton);
        WaitUrlContains("inventory.html");
    }
}
