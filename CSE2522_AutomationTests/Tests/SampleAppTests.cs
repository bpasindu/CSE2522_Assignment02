using NUnit.Framework;
using CSE2522_Assignment02.Tests.Core;
using CSE2522_Assignment02.Tests.Pages;

namespace CSE2522_Assignment02.Tests.Tests
{
    [TestFixture]
    public class SampleAppTests : BaseTest
    {
        [TestCase(TestName = "TC002_1 - Sample App - Verification of the page")]
        public void TC002_1_SampleApp_Verification()
        {
            var page = new SampleAppPage(Driver!);

            page.Open();

            Assert.That(page.IsPageDisplayed(), Is.True,
                "Sample App page should display username, password, and login button.");
        }

        // NOTE: According to UI Testing Playground Sample App:
        // Valid username = "SampleUser"
        // Valid password = "pwd"
        [TestCase(TestName = "TC002_2 - Sample App - Successful Login")]
        public void TC002_2_SampleApp_SuccessfulLogin()
        {
            var page = new SampleAppPage(Driver!);
            page.Open();

            page.Login("SampleUser", "pwd");

            Assert.That(page.GetStatusText(), Does.Contain("Welcome"),
                "After successful login, status text should show a welcome message.");

            Assert.That(page.GetLoginButtonText(), Is.EqualTo("Log Out"),
                "After successful login, login button should change to 'Log Out'.");
        }

        [TestCase(TestName = "TC002_3 - Sample App - Unsuccessful Login")]
        public void TC002_3_SampleApp_UnsuccessfulLogin()
        {
            var page = new SampleAppPage(Driver!);
            page.Open();

            page.Login("WrongUser", "WrongPwd");

            Assert.That(page.GetStatusText(), Does.Contain("Invalid"),
                "After unsuccessful login, status should indicate invalid login.");

            Assert.That(page.GetLoginButtonText(), Is.EqualTo("Log In"),
                "After unsuccessful login, button should remain 'Log In'.");
        }
    }
}
