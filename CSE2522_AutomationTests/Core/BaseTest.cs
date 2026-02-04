using NUnit.Framework;
using OpenQA.Selenium;

namespace CSE2522_Assignment02.Tests.Core
{
    public class BaseTest
    {
        protected IWebDriver? Driver;

        protected const string BaseUrl = "https://uitestingplayground.com/";

        [SetUp]
        public void SetUp()
        {
            Driver = DriverFactory.CreateChrome();
            Driver.Navigate().GoToUrl(BaseUrl);

            // confirm navigation worked
            Assert.That(Driver.Url, Does.Contain("uitestingplayground.com"));
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                Driver?.Quit();
                Driver?.Dispose();
            }
            catch { }
            finally
            {
                Driver = null;
            }
        }
    }
}
