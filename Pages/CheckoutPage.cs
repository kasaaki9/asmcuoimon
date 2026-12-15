using OpenQA.Selenium;

namespace SauceDemo.Exam.De12.Pages;

/// <summary>Câu 1 — Page Object nhập thông tin và xác nhận checkout.</summary>
public sealed class CheckoutPage : BasePage
{
    private readonly By _firstName = By.CssSelector("[data-test='firstName']");
    private readonly By _lastName = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCode = By.CssSelector("[data-test='postalCode']");
    private readonly By _continue = By.CssSelector("[data-test='continue']");
    private readonly By _finish = By.CssSelector("[data-test='finish']");
    private readonly By _completeHeader = By.CssSelector("[data-test='complete-header']");

    public CheckoutPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }

    public void EnterInformation(string firstName, string lastName, string postalCode)
    {
        Type(_firstName, firstName);
        Type(_lastName, lastName);
        Type(_postalCode, postalCode);
        Click(_continue);
    }

    public void Finish() => Click(_finish);
    public string CompletionMessage => GetText(_completeHeader);
}
