using OpenQA.Selenium;

namespace CSE2522_Assignment02.Tests.Pages
{
    public class SampleAppPage
    {
        private readonly IWebDriver _driver;

        public SampleAppPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Elements (UI Testing Playground - Sample App)
        private IWebElement UserNameInput => _driver.FindElement(By.Name("UserName"));
        private IWebElement PasswordInput => _driver.FindElement(By.Name("Password"));
        private IWebElement LoginButton => _driver.FindElement(By.Id("login"));
        private IWebElement StatusLabel => _driver.FindElement(By.Id("loginstatus"));

        // Actions
        public void Open()
        {
            _driver.FindElement(By.LinkText("Sample App")).Click();
        }

        public bool IsPageDisplayed()
        {
            return LoginButton.Displayed && UserNameInput.Displayed && PasswordInput.Displayed;
        }

        public void Login(string username, string password)
        {
            UserNameInput.Clear();
            UserNameInput.SendKeys(username);

            PasswordInput.Clear();
            PasswordInput.SendKeys(password);

            LoginButton.Click();
        }

        public string GetStatusText()
        {
            return StatusLabel.Text;
        }

        public string GetLoginButtonText()
        {
            return LoginButton.Text;
        }
    }
}
