using OpenQA.Selenium;

namespace ECommerceHubTests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;

        // HARDCODED BY.ID - NO ESCAPING POSSIBLE
        private readonly By Username = By.Id("user-name");
        private readonly By Password = By.Id("password");
        private readonly By LoginBtn = By.Id("login-button");
        private readonly By Error = By.CssSelector("[data-test='error']");

        public LoginPage(IWebDriver driver) => this.driver = driver;

        public LoginPage EnterUsername(string username)
        {
            driver.FindElement(Username).SendKeys(username);
            return this;
        }

        public LoginPage EnterPassword(string password)
        {
            driver.FindElement(Password).SendKeys(password);
            return this;
        }

        public void ClickLogin() => driver.FindElement(LoginBtn).Click();

        public bool HasError() => driver.FindElements(Error).Count > 0;

        public InventoryPage LoginAs(string username, string password)
        {
            EnterUsername(username).EnterPassword(password).ClickLogin();
            return new InventoryPage(driver);
        }
    }
}