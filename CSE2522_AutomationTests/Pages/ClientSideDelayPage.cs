using OpenQA.Selenium;
using CSE2522_Assignment02.Tests.Utilities;

namespace CSE2522_Assignment02.Tests.Pages
{
    public class ClientSideDelayPage
    {
        private readonly IWebDriver _driver;

        public ClientSideDelayPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Elements (UI Testing Playground - Client Side Delay)
        private By TriggerButtonBy => By.Id("ajaxButton");     // common id on this page
        private By ResultAreaBy => By.Id("content");           // result area

        // Actions
        public void Open()
        {
            _driver.FindElement(By.LinkText("Client Side Delay")).Click();
        }

        public bool IsPageDisplayed()
        {
            // simple safe check: button exists & URL contains page name
            return _driver.Url.Contains("clientdelay", StringComparison.OrdinalIgnoreCase)
                   && _driver.FindElement(TriggerButtonBy).Displayed;
        }

        public void ClickTriggerButton()
        {
            _driver.FindElement(TriggerButtonBy).Click();
        }

        public string WaitAndGetResultText(int seconds = 15)
        {
            // Wait until result area has some meaningful text
            WaitHelper.WaitForElementVisible(_driver, ResultAreaBy, seconds);

            // Many pages render text inside content area; get whole content text
            var content = _driver.FindElement(ResultAreaBy).Text;
            return content;
        }

        public bool WaitForResultContains(string textPart, int seconds = 15)
        {
            return WaitHelper.WaitForTextContains(_driver, ResultAreaBy, textPart, seconds);
        }
    }
}
