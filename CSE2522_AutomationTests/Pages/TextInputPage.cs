using OpenQA.Selenium;

namespace CSE2522_Assignment02.Tests.Pages
{
    public class TextInputPage
    {
        private readonly IWebDriver _driver;

        public TextInputPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Elements
        private IWebElement InputBox => _driver.FindElement(By.Id("newButtonName"));
        private IWebElement Button => _driver.FindElement(By.Id("updatingButton"));

        // Actions
        public void Open()
        {
            _driver.FindElement(By.LinkText("Text Input")).Click();
        }

        public bool IsPageDisplayed()
        {
            return InputBox.Displayed && Button.Displayed;
        }

        public void EnterText(string text)
        {
            InputBox.Clear();
            InputBox.SendKeys(text);
        }

        public void ClickButton()
        {
            Button.Click();
        }

        public string GetButtonText()
        {
            return Button.Text;
        }
    }
}
