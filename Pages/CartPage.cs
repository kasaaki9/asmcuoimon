using OpenQA.Selenium;

namespace SauceDemo.Exam.De12.Pages;

public sealed class CartPage : BasePage
{
    private readonly By _title = By.CssSelector("[data-test='title']");
    private readonly By _cartItems = By.CssSelector("button[data-test^='remove']");
    private readonly By _checkout = By.CssSelector("[data-test='checkout']");

    public CartPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }
    public bool IsLoaded => Wait.Until(d =>
        d.Url.Contains("cart", StringComparison.OrdinalIgnoreCase) &&
        d.FindElement(_title).Text.Contains("Your Cart", StringComparison.OrdinalIgnoreCase));
    public int ItemCount => Driver.FindElements(_cartItems).Count;
    public void Checkout() => Click(_checkout);
}
