using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace TestYandexApi.YandexDriveTests.Pages
{
    public class LoginPage : Form
    {
        private readonly ITextBox UsernameInput = ElementFactory.GetTextBox(By.XPath("//input[contains(@autocomplete,'username')]"), "Username");
        private readonly ITextBox PasswordInput = ElementFactory.GetTextBox(By.XPath("//input[contains(@autocomplete,'password')]"), "Password");
        private readonly IButton DeclineFaceId = ElementFactory.GetButton(By.XPath("//button[contains(@data-testid,'later')]"), "Decline FaceId");
        private readonly IButton NextButton = ElementFactory.GetButton(By.XPath("//button[contains(@data-testid,'next')]"), "Next");

        public LoginPage() : base(By.XPath("//input[contains(@autocomplete,'username')]"), "Login Page") { }

        public void SetUsername(string username) => UsernameInput.ClearAndType(username);

        public void SetPassword(string password) => PasswordInput.ClearAndType(password);

        public void ClickNextButton() => NextButton.Click();

        public void ClickDeclineFaceIdButton() => DeclineFaceId.Click();
    }
}
