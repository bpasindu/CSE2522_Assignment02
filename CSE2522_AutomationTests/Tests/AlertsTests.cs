using NUnit.Framework;
using CSE2522_Assignment02.Tests.Core;
using CSE2522_Assignment02.Tests.Pages;

namespace CSE2522_Assignment02.Tests.Tests
{
    [TestFixture]
    public class AlertsTests : BaseTest
    {
        [TestCase(TestName = "TC004_1 - Alerts - Verification of the page")]
        public void TC004_1_Alerts_Verification()
        {
            var page = new AlertsPage(Driver!);
            page.Open();

            Assert.That(page.IsPageDisplayed(), Is.True,
                "Alerts page should load with Alert, Confirm and Prompt buttons.");
        }

        [TestCase(TestName = "TC004_2 - Alerts - Verify Alert message")]
        public void TC004_2_Alerts_VerifyAlertMessage()
        {
            var page = new AlertsPage(Driver!);
            page.Open();

            page.ClickAlert();

            var alertText = page.WaitAndGetAlertText(5);
            Assert.That(alertText, Is.Not.Empty,
                "Alert popup should appear with text.");

            page.AcceptAlert();

            Assert.That(page.IsAlertPresent(), Is.False,
                "Alert should close after clicking OK.");
        }

        [TestCase(TestName = "TC004_3 - Alerts - Verify Confirm behaviour")]
        public void TC004_3_Alerts_VerifyConfirmBehaviour()
        {
            var page = new AlertsPage(Driver!);
            page.Open();

            // Accept path
            page.ClickConfirm();
            var confirmText = page.WaitAndGetAlertText(5);
            Assert.That(confirmText, Is.Not.Empty,
                "Confirm alert should appear.");
            page.AcceptAlert();

            Assert.That(page.IsAlertPresent(), Is.False,
                "Confirm alert should close after Accept.");

            // Dismiss path
            page.ClickConfirm();
            var confirmText2 = page.WaitAndGetAlertText(5);
            Assert.That(confirmText2, Is.Not.Empty,
                "Confirm alert should appear.");
            page.DismissAlert();

            Assert.That(page.IsAlertPresent(), Is.False,
                "Confirm alert should close after Dismiss.");
        }

        [TestCase(TestName = "TC004_4 - Alerts - Verify Prompt behaviour")]
        public void TC004_4_Alerts_VerifyPromptBehaviour()
        {
            var page = new AlertsPage(Driver!);
            page.Open();

            page.ClickPrompt();

            var promptText = page.WaitAndGetAlertText(5);
            Assert.That(promptText, Is.Not.Empty,
                "Prompt alert should appear.");

            page.TypeIntoPrompt("Passi");
            page.AcceptAlert();

            Assert.That(page.IsAlertPresent(), Is.False,
                "Prompt alert should close after accepting input.");
        }
    }
}
