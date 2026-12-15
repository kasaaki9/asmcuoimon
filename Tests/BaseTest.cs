using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De12.Pages;
using SauceDemo.Exam.De12.Config;

namespace SauceDemo.Exam.De12.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Y5 & Y6).
/// Nhiệm vụ nhóm:
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Headless, WindowSize).
/// - Ghi log bắt đầu/kết thúc từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        var args = TestContext.CurrentContext.Test.Arguments;
        var viewport = args.Length >= 3 && int.TryParse(args[1]?.ToString(), out var width) &&
                       int.TryParse(args[2]?.ToString(), out var height)
            ? $"{width},{height}"
            : null;
        Settings = TestSettings.Load(viewport);
        var options = new ChromeOptions();

        if (!Settings.Browser.Equals("Chrome", StringComparison.OrdinalIgnoreCase))
            throw new NotSupportedException($"Unsupported browser: {Settings.Browser}");

        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        Driver = new ChromeDriver(options);
        Driver.Manage().Window.Size = ParseWindowSize(Settings.WindowSize);
        TestContext.Progress.WriteLine($"[START] {TestContext.CurrentContext.Test.Name} | Headless={Settings.Headless}");
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        TestContext.Progress.WriteLine($"[END]   {TestContext.CurrentContext.Test.Name} | Status={outcome}");

        if (outcome == TestStatus.Failed)
        {
            CaptureScreenshot($"failure_{TestContext.CurrentContext.Test.Name}", "Failure screenshot");
        }

        Driver?.Quit();
        Driver?.Dispose();
    }

    protected void CaptureScreenshot(string name, string description)
    {
        if (Driver is not ITakesScreenshot screenshotDriver)
            return;

        var projectDirectory = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "..", "..", ".."));
        var screenshotsDirectory = Path.Combine(projectDirectory, "screenshots");
        Directory.CreateDirectory(screenshotsDirectory);
        var safeName = string.Concat(name.Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '_' : ch));
        var path = Path.Combine(screenshotsDirectory, $"{safeName}_{DateTime.Now:yyyyMMdd_HHmmssfff}.png");
        screenshotDriver.GetScreenshot().SaveAsFile(path);
        TestContext.AddTestAttachment(path, description);
        TestContext.Progress.WriteLine($"[SCREENSHOT] {path}");
    }

    private static System.Drawing.Size ParseWindowSize(string value)
    {
        var parts = value.Split(',');
        if (parts.Length != 2 || !int.TryParse(parts[0], out var width) || !int.TryParse(parts[1], out var height))
            throw new FormatException($"WindowSize must have the form width,height; got '{value}'.");
        return new System.Drawing.Size(width, height);
    }
}
