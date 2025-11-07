using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace ECommerceHubTests.Utilities
{
    public static class DriverFactory
    {
        public static IWebDriver Create()
        {
            new DriverManager().SetUpDriver(new ChromeConfig());
            var options = new ChromeOptions();

            // SUPPRESS PASSWORD POPUP
            options.AddArgument("--disable-features=PasswordManager");
            options.AddArgument("--password-store=basic");

            // Optional: Run headless in CI
            // options.AddArgument("--headless");

            var driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
            return driver;
        }
    }
}