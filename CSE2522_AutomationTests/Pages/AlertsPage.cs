using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CSE2522_Assignment02.Tests.Pages
{
    public class AlertsPage
    {
        private readonly IWebDriver _driver;

        public AlertsPage(IWebDriver driver)
        {
            _driver = driver;
        }

        // Button locators
        private By AlertButtonBy => By.Id("alertButton");
        private By ConfirmButtonBy => By.Id("confirmButton");
        private By PromptButtonBy => By.Id("promptButton");

        // ---------------- Page Actions ----------------

        public void Open()
        {
            _driver.FindElement(By.LinkText("Alerts")).Click();
        }

        public bool IsPageDisplayed()
        {
            return _driver.Url.Contains("alerts", StringComparison.OrdinalIgnoreCase)
                   && FindFirst(AlertButtonBy, By.XPath("//button[contains(.,'Alert')]")) != null
                   && FindFirst(ConfirmButtonBy, By.XPath("//button[contains(.,'Confirm')]")) != null
                   && FindFirst(PromptButtonBy, By.XPath("//button[contains(.,'Prompt')]")) != null;
        }

        public void ClickAlert() => ClickFirst(AlertButtonBy, By.XPath("//button[contains(.,'Alert')]"));
        public void ClickConfirm() => ClickFirst(ConfirmButtonBy, By.XPath("//button[contains(.,'Confirm')]"));
        public void ClickPrompt() => ClickFirst(PromptButtonBy, By.XPath("//button[contains(.,'Prompt')]"));

        // ---------------- Alert Handling ----------------

        public string WaitAndGetAlertText(int seconds = 5)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(seconds));
            var alert = wait.Until(d =>
            {
                try { return d.SwitchTo().Alert(); }
                catch (NoAlertPresentException) { return null; }
            });

            return alert!.Text;
        }

        public void AcceptAlert()
        {
            _driver.SwitchTo().Alert().Accept();
        }

        public void DismissAlert()
        {
            _driver.SwitchTo().Alert().Dismiss();
        }

        public void TypeIntoPrompt(string text)
        {
            _driver.SwitchTo().Alert().SendKeys(text);
        }

        // ---------------- Validation Helpers ----------------

        public bool IsAlertPresent()
        {
            try
            {
                _driver.SwitchTo().Alert();
                return true;
            }
            catch (NoAlertPresentException)
            {
                return false;
            }
        }

        // ---------------- Private Helpers ----------------

        private void ClickFirst(params By[] locators)
        {
            var el = FindFirst(locators)
                     ?? throw new NoSuchElementException("Expected button not found.");
            el.Click();
        }

        private IWebElement? FindFirst(params By[] locators)
        {
            foreach (var by in locators)
            {
                try
                {
                    var el = _driver.FindElement(by);
                    if (el.Displayed) return el;
                }
                catch { }
            }
            return null;
        }
    }
}
