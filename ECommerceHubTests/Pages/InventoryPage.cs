using OpenQA.Selenium;

namespace ECommerceHubTests.Pages
{
    public class InventoryPage
    {
        private readonly IWebDriver driver;
        private By AddProductBtn => By.Id("add-to-cart-sauce-labs-backpack");
        private By Cart => By.ClassName("shopping_cart_link");

        public InventoryPage(IWebDriver driver) => this.driver = driver;

        public InventoryPage AddProductToCart()
        {
            driver.FindElement(AddProductBtn).Click();
            return this;
        }

        public CartPage GoToCart()
        {
            driver.FindElement(Cart).Click();
            return new CartPage(driver);
        }
    }
}