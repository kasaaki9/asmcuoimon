using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De12.Pages;

/// <summary>
/// Câu 1 — Page Object danh sách sản phẩm, sort, giỏ hàng và footer.
/// Câu 2 — Hỗ trợ sort và thêm sản phẩm cho luồng smoke; mọi locator nằm trong Page.
/// </summary>
public sealed class InventoryPage : BasePage
{
    private readonly By _title = By.CssSelector("[data-test='title']");
    private readonly By _sort = By.CssSelector("[data-test='product-sort-container']");
    private readonly By _inventoryItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _productName = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _productPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _addButton = By.CssSelector("button[data-test^='add-to-cart']");
    private readonly By _footerCopy = By.CssSelector(".footer_copy");
    private readonly By _footerLinks = By.CssSelector(".social a");

    public InventoryPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    public bool IsLoaded => WaitVisible(_title).Text == "Products";

    public void SortBy(string option)
    {
        new SelectElement(WaitVisible(_sort)).SelectByValue(option);
        Wait.Until(d => d.FindElement(_sort).GetAttribute("value") == option);
    }

    public IReadOnlyList<string> GetProductNames() => WaitAllVisible(_inventoryItems)
        .Select(item => item.FindElement(_productName).Text)
        .ToArray();

    public IReadOnlyList<decimal> GetProductPrices() => WaitAllVisible(_inventoryItems)
        .Select(item => decimal.Parse(item.FindElement(_productPrice).Text.TrimStart('$'),
            System.Globalization.CultureInfo.InvariantCulture))
        .ToArray();

    public void AddFirstProductsToCart(int count)
    {
        var initialCount = CurrentCartCount(Driver);
        for (var added = 1; added <= count; added++)
        {
            var targetCount = initialCount + added;
            var clicked = false;
            Wait.Until(d =>
            {
                if (CurrentCartCount(d) >= targetCount) return true;
                if (clicked) return false;

                // Re-query after each React update; adding an item replaces its button and can stale the card.
                var button = d.FindElements(_addButton)
                    .FirstOrDefault(candidate => candidate.Displayed && candidate.Enabled);
                if (button is null) return false;
                button.Click();
                clicked = true;
                return false;
            });
        }

        Wait.Until(d => CurrentCartCount(d) == initialCount + count);
    }

    private int CurrentCartCount(IWebDriver driver)
    {
        var badge = driver.FindElements(_cartBadge).FirstOrDefault();
        return badge is null ? 0 : int.Parse(badge.Text, System.Globalization.CultureInfo.InvariantCulture);
    }

    public void OpenCart()
    {
        Click(_cartLink);
        Wait.Until(d => d.Url.Contains("cart", StringComparison.OrdinalIgnoreCase));
    }

    public string FooterCopyright => GetText(_footerCopy);

    public (string Href, string Target) GetSocialLink(string social)
    {
        var hrefSelector = social.ToLowerInvariant() switch
        {
            "twitter" => "a[href*='twitter.com'], a[href*='x.com']",
            "facebook" => "a[href*='facebook.com']",
            "linkedin" => "a[href*='linkedin.com']",
            _ => throw new ArgumentOutOfRangeException(nameof(social), social, "Unknown social network.")
        };
        var link = WaitVisible(By.CssSelector(hrefSelector));
        return (link.GetAttribute("href") ?? string.Empty, link.GetAttribute("target") ?? string.Empty);
    }

    public int SocialLinkCount => WaitAllVisible(_footerLinks).Count;
}
