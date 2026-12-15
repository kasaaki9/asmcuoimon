using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace SauceDemo.Exam.De12.Config;

/// <summary>Câu 3 — Đọc BaseUrl, Browser, Headless, TimeoutSeconds và WindowSize từ appsettings.json.</summary>
public class TestSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; } = false;
    public int TimeoutSeconds { get; set; } = 10;
    public string WindowSize { get; set; } = "1920,1080";
    public string Username { get; set; } = "standard_user";
    public string Password { get; set; } = "secret_sauce";

    public static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = new TestSettings();
        config.Bind(settings);

        // Hỗ trợ override trên CI (GitHub Actions) bằng biến môi trường HEADLESS=true
        var envHeadless = Environment.GetEnvironmentVariable("HEADLESS");
        if (bool.TryParse(envHeadless, out var isHeadless))
        {
            settings.Headless = isHeadless;
        }

        return settings;
    }

    public static TestSettings Load(string? windowSizeOverride)
    {
        var settings = Load();
        if (!string.IsNullOrWhiteSpace(windowSizeOverride))
            settings.WindowSize = windowSizeOverride;
        return settings;
    }
}
