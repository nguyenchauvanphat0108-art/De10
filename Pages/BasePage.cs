using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Y4).
/// Toàn bộ thao tác tìm phần tử và tương tác đều dùng WebDriverWait tường minh,
/// tuyệt đối không sử dụng Thread.Sleep hoặc ImplicitWait.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 15)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            if (elements.Count == 0) return null!;
            var el = elements[0];
            return el.Displayed ? el : null!;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            if (elements.Count == 0) return null!;
            var el = elements[0];
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected bool WaitInvisible(By locator)
    {
        return Wait.Until(d =>
        {
            var elements = d.FindElements(locator);
            return elements.Count == 0 || !elements[0].Displayed;
        });
    }

    protected bool WaitUrlContains(string partialUrl)
    {
        return Wait.Until(d => d.Url.Contains(partialUrl, StringComparison.OrdinalIgnoreCase));
    }

    protected void Click(By locator) => WaitClickable(locator).Click();

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();
        el.SendKeys(text);
    }

    protected string GetText(By locator) => WaitVisible(locator).Text;

    protected IReadOnlyList<string> GetTexts(By locator)
    {
        WaitVisible(locator);
        return Driver.FindElements(locator).Select(e => e.Text).ToList();
    }

    protected void SelectByValue(By locator, string value)
    {
        var selectElement = new SelectElement(WaitClickable(locator));
        selectElement.SelectByValue(value);
    }

    protected bool IsElementVisible(By locator)
    {
        var elements = Driver.FindElements(locator);
        return elements.Count > 0 && elements[0].Displayed;
    }
}
