using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace TestYandexApi.YandexDriveTests.Pages
{
    public class DriverMainPage : Form
    {
        private readonly ILink LoginButton = ElementFactory.GetLink(By.XPath("//a[@id='header-login-button']"), "Login");

        public DriverMainPage() : base(By.XPath("//h1[contains(text(),'Диск')]"), "Driver Main Page") { }

        public void GoToLoginPage() => LoginButton.Click();
    }
}
