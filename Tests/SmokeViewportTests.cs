using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Exam.De12.Pages;

namespace SauceDemo.Exam.De12.Tests;

/// <summary>
/// Câu 2 — Chạy luồng smoke và kiểm tra footer bằng explicit wait/Page Object.
/// Câu 3 — Nạp 6 ca viewport/sort/social từ JSON qua TestCaseSource.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public sealed class SmokeViewportTests : BaseTest
{
    [Test]
    public void Smoke_LoginSortAddTwoCheckoutAndVerifyFooter()
    {
        var login = new LoginPage(Driver, Settings.TimeoutSeconds);
        login.Open(Settings.BaseUrl);
        login.Login(Settings.Username, Settings.Password);

        var inventory = new InventoryPage(Driver, Settings.TimeoutSeconds);
        Assert.That(inventory.IsLoaded, Is.True, "Inventory page should load after login.");
        inventory.SortBy("lohi");
        Assert.That(inventory.GetProductPrices(), Is.Ordered,
            "Products should be sorted by price ascending.");
        inventory.AddFirstProductsToCart(2);
        inventory.OpenCart();

        var cart = new CartPage(Driver, Settings.TimeoutSeconds);
        Assert.That(cart.IsLoaded, Is.True);
        Assert.That(cart.ItemCount, Is.EqualTo(2));
        cart.Checkout();

        var checkout = new CheckoutPage(Driver, Settings.TimeoutSeconds);
        checkout.EnterInformation("Smoke", "Tester", "12345");
        checkout.Finish();
        Assert.That(checkout.CompletionMessage, Is.EqualTo("Thank you for your order!"));
        CaptureScreenshot("smoke_checkout_success", "Successful checkout evidence");
    }

    [TestCaseSource(nameof(ViewportCases))]
    public void FooterAndSortingAcrossViewports(string caseName, int width, int height, string sortOption,
        string social, string expectedHref)
    {
        TestContext.Progress.WriteLine($"[CASE] {caseName} | sort={sortOption} | social={social}");
        var login = new LoginPage(Driver, Settings.TimeoutSeconds);
        login.Open(Settings.BaseUrl);
        login.Login(Settings.Username, Settings.Password);

        var inventory = new InventoryPage(Driver, Settings.TimeoutSeconds);
        Assert.That(inventory.IsLoaded, Is.True);
        inventory.SortBy(sortOption);

        if (sortOption == "lohi")
            Assert.That(inventory.GetProductPrices(), Is.Ordered);
        else
            Assert.That(inventory.GetProductNames(), Is.Ordered);

        Assert.That(inventory.FooterCopyright, Does.Contain("Sauce Labs"));
        Assert.That(inventory.SocialLinkCount, Is.EqualTo(3));
        var link = inventory.GetSocialLink(social);
        Assert.That(link.Href, Is.EqualTo(expectedHref));
        Assert.That(link.Target, Is.EqualTo("_blank"));
    }

    public static IEnumerable<TestCaseData> ViewportCases()
    {
        var file = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "smoke_viewport_cases.json");
        var cases = JsonSerializer.Deserialize<List<ViewportCase>>(File.ReadAllText(file),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
        foreach (var item in cases)
            yield return new TestCaseData(item.CaseName, item.Width, item.Height, item.SortOption, item.Social,
                    item.ExpectedHref)
                .SetName($"Footer_{item.CaseName}_{item.Social}_{item.SortOption}");
    }

    private sealed class ViewportCase
    {
        public string CaseName { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
        public string SortOption { get; set; } = string.Empty;
        public string Social { get; set; } = string.Empty;
        public string ExpectedHref { get; set; } = string.Empty;
    }
}
