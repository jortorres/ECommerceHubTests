using NUnit.Framework;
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

                driver.Navigate().Refresh();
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
            driver.Quit();
            db.Dispose();
        }
    }
}