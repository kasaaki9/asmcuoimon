using OpenQA.Selenium;

namespace SauceDemo.Exam.De12.Pages;

/// <summary>Câu 1 — Page Object đăng nhập; locator được giữ private trong lớp.</summary>
public sealed class LoginPage : BasePage
{
    private readonly By _usernameInput = By.CssSelector("[data-test='username']");
    private readonly By _passwordInput = By.CssSelector("[data-test='password']");
    private readonly By _loginButton = By.CssSelector("[data-test='login-button']");

    public LoginPage(IWebDriver driver, int timeoutSeconds) : base(driver, timeoutSeconds) { }
    public void Open(string baseUrl) => Driver.Navigate().GoToUrl(baseUrl);

    public void Login(string username, string password)
    {
        Type(_usernameInput, username);
        Type(_passwordInput, password);
        Click(_loginButton);
    }
}
