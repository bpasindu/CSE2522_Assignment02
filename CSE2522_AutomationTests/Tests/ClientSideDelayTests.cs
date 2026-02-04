using NUnit.Framework;
using CSE2522_Assignment02.Tests.Core;
using CSE2522_Assignment02.Tests.Pages;

namespace CSE2522_Assignment02.Tests.Tests
{
    [TestFixture]
    public class ClientSideDelayTests : BaseTest
    {
        [TestCase(TestName = "TC003_1 - Client Side Delay - Verification of the page")]
        public void TC003_1_ClientSideDelay_Verification()
        {
            var page = new ClientSideDelayPage(Driver!);

            page.Open();

            Assert.That(page.IsPageDisplayed(), Is.True,
                "Client Side Delay page should load and show the trigger button.");

            page.ClickTriggerButton();

            bool hasExpected = page.WaitForResultContains("Data calculated", seconds: 20);

            if (!hasExpected)
            {
                // fallback: show what we got (useful for debugging)
                var actualText = page.WaitAndGetResultText(seconds: 20);
                Assert.Fail("Expected result text to contain 'Data calculated' but got: " + actualText);
            }

            Assert.Pass();
        }
    }
}
