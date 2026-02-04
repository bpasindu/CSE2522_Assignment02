using NUnit.Framework;
using CSE2522_Assignment02.Tests.Core;
using CSE2522_Assignment02.Tests.Pages;

namespace CSE2522_Assignment02.Tests.Tests
{
    [TestFixture]
    public class TextInputTests : BaseTest
    {
        [TestCase(TestName = "TC001_1 - Text Input - Verification of the page")]
        public void TC001_1_TextInput_Verification()
        {
            var textInputPage = new TextInputPage(Driver!);

            textInputPage.Open();

            Assert.That(textInputPage.IsPageDisplayed(), Is.True,
                "Text Input page should display input box and button");

            string inputText = "Hello Passi";
            textInputPage.EnterText(inputText);
            textInputPage.ClickButton();

            Assert.That(textInputPage.GetButtonText(), Is.EqualTo(inputText),
                "Button text should change to entered text");
        }
    }
}
