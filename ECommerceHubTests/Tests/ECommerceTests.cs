using System;
using System.IO;
using NUnit.Framework;
using OpenQA.Selenium;                    
using ECommerceHubTests.Pages;
using ECommerceHubTests.Utilities;
using ECommerceHubTests.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceHubTests.Tests
{
    [TestFixture]
    public class ECommerceTests
    {
        private IWebDriver driver = null!;
        private TestDataContext db = null!;

        [SetUp]
        public void Setup()
        {
            driver = DriverFactory.Create();
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");

            var options = new DbContextOptionsBuilder<TestDataContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            db = new TestDataContext(options);
            db.Database.OpenConnection();
            db.Database.EnsureCreated();

            db.UserCredentials.AddRange(
                new UserCredential { Id = 1, Username = "standard_user", Password = "secret_sauce", IsValid = true },
                new UserCredential { Id = 2, Username = "locked_out_user", Password = "secret_sauce", IsValid = false }
            );
            db.SaveChanges();
        }

        [Test]
        public void TC001_Login_Validation_DataDriven()
        {
            var loginPage = new LoginPage(driver);
            var users = db.UserCredentials.ToList();

            foreach (var user in users)
            {
                loginPage.EnterUsername(user.Username)
                         .EnterPassword(user.Password)
                         .ClickLogin();

                if (user.IsValid)
                    Assert.That(driver.Url, Does.Contain("inventory.html"));
                else
                    Assert.That(loginPage.HasError(), Is.True);

                // Ensure we return to the login page for the next iteration.
                // Refresh would keep us on inventory.html after a successful login, causing
                // the next EnterUsername call to fail because the login inputs aren't present.
                driver.Navigate().GoToUrl("https://www.saucedemo.com/");
            }
        }

        [Test]
        public void TC002_OrderFulfillment_Regression()
        {
            var validUser = db.UserCredentials.First(u => u.IsValid);

            new LoginPage(driver)
                .LoginAs(validUser.Username, validUser.Password)
                .AddProductToCart()
                .GoToCart()
                .AssertItemInCart();

            var cart = new CartPage(driver);
            cart.ClickCheckout();
            Assert.That(cart.IsOnCheckoutStepOne(), Is.True);
        }

        [TearDown]
        public void TearDown()
        {
            // If the test failed, capture the page state to help debugging (screenshot + page source)
            try
            {
                var result = NUnit.Framework.TestContext.CurrentContext.Result.Outcome.Status;
                if (result == NUnit.Framework.Interfaces.TestStatus.Failed && driver != null)
                {
                    try
                    {
                        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        var artifactsDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "artifacts");
                        Directory.CreateDirectory(artifactsDir);

                        // Save screenshot if supported
                        if (driver is OpenQA.Selenium.ITakesScreenshot ss)
                        {
                            var screenshot = ss.GetScreenshot();
                            var screenshotPath = Path.Combine(artifactsDir, $"screenshot_{timestamp}.png");
                            File.WriteAllBytes(screenshotPath, screenshot.AsByteArray);
                            TestContext.WriteLine($"Saved screenshot: {screenshotPath}");
                        }

                        // Save page source
                        try
                        {
                            var pageSource = driver.PageSource;
                            var sourcePath = Path.Combine(artifactsDir, $"pagesource_{timestamp}.html");
                            File.WriteAllText(sourcePath, pageSource);
                            TestContext.WriteLine($"Saved page source: {sourcePath}");
                        }
                        catch (Exception ex)
                        {
                            TestContext.WriteLine($"Failed saving page source: {ex.Message}");
                        }

                        // Log current URL and title
                        try
                        {
                            TestContext.WriteLine($"Current URL: {driver.Url}");
                            TestContext.WriteLine($"Title: {driver.Title}");
                        }
                        catch { }
                    }
                    catch (Exception ex)
                    {
                        TestContext.WriteLine($"Error while capturing artifacts: {ex.Message}");
                    }
                }
            }
            catch { }

            driver?.Quit();        // Properly disposes ChromeDriver
            driver?.Dispose();     // Extra safety
            db?.Dispose();
        }
    }
}