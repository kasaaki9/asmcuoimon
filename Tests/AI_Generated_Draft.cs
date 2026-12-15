using OpenQA.Selenium;
using SauceDemo.Exam.De12.Pages;

namespace SauceDemo.Exam.De12.Tests;

// Câu 5 — Draft AI đã được thẩm định và sửa; thao tác trang đi qua Page Object.
public class AI_Generated_SmokeViewportDraft
{
    public void VerifyTwitterLink(IWebDriver driver, string baseUrl, string username, string password,
        int timeoutSeconds)
    {
        var login = new LoginPage(driver, timeoutSeconds);
        login.Open(baseUrl);
        login.Login(username, password);
        var inventory = new InventoryPage(driver, timeoutSeconds);
        if (!inventory.IsLoaded)
            throw new WebDriverException("Inventory page did not load after login.");

        var link = inventory.GetSocialLink("twitter");
        if (link.Href != "https://twitter.com/saucelabs" || link.Target != "_blank")
            throw new WebDriverException("Twitter footer href or target did not match SauceDemo.");
    }
}
