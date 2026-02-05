using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace CSE2522_Assignment02.Tests.Core
{
    public static class DriverFactory
    {
        public static IWebDriver CreateChrome()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--allow-insecure-localhost");
            options.AddArgument("--disable-web-security");

            return new ChromeDriver(options);
        }
    }
}
