using OpenQA.Selenium;

namespace SauceDemo.Exam.De12.Pages;

/// <summary>Câu 1 — Page Object giỏ hàng, xác nhận sản phẩm và bắt đầu checkout.</summary>
public sealed class CartPage : BasePage
{
    private readonly By _cartItems = By.CssSelector("button[data-test^='remove']");
    private readonly By _checkout = By.CssSelector("[data-test='checkout']");

    public CartPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }
    public bool IsLoaded => Wait.Until(d => d.Url.Contains("cart", StringComparison.OrdinalIgnoreCase));
    public int ItemCount => Driver.FindElements(_cartItems).Count;
    public void Checkout() => Click(_checkout);
}
