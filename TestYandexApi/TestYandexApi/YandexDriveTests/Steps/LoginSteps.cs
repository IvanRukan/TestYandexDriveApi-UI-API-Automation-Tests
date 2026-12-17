using TestYandexApi.YandexDriveTests.Models.EnvModels;
using TestYandexApi.YandexDriveTests.Pages;
using TestYandexApi.YandexDriveTests.Utils;

namespace TestYandexApi.YandexDriveTests.Steps
{
    public class LoginSteps
    {
        private readonly LoginPage loginPage;

        public LoginSteps()
        {
            loginPage = new LoginPage();
        }

        public void LoginUserForm(UserProfile user)
        {
            WebAuthnBlocker.DisableWebAuthn();
            loginPage.SetUsername(user.Username);
            loginPage.ClickNextButton();
            loginPage.SetPassword(user.Password);
            loginPage.ClickNextButton();
            loginPage.ClickDeclineFaceIdButton();
        }
    }
}
