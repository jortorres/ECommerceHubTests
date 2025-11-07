using OpenQA.Selenium;
using NUnit.Framework;
using ECommerceHubTests.Utilities;

namespace ECommerceHubTests.Pages
{
    public class CartPage
    {
        private readonly IWebDriver driver;
        private By CheckoutBtn => By.Id("checkout");
        private By ItemName => By.CssSelector(".inventory_item_name");

        public CartPage(IWebDriver driver) => this.driver = driver;

        public void ClickCheckout() => driver.FindElement(CheckoutBtn).Click();

        public void AssertItemInCart()
        {
            var expected = ProductCatalog.UiToBusiness["inventory_item_name"];
            var actual = driver.FindElement(ItemName).Text;
            Assert.That(actual, Is.EqualTo(expected));
        }

        public bool IsOnCheckoutStepOne() => driver.Url.Contains("checkout-step-one.html");
    }
}