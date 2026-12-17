using Aquality.Selenium.Browsers;

namespace TestYandexApi.YandexDriveTests.Utils
{
    public static class WebAuthnBlocker
    {
        public static void DisableWebAuthn()
        {
            const string script = @"
                if (window.PublicKeyCredential) {
                    PublicKeyCredential.isUserVerifyingPlatformAuthenticatorAvailable = () => Promise.resolve(false);
                    PublicKeyCredential.isConditionalMediationAvailable = () => Promise.resolve(false);
                    navigator.credentials.create = () => Promise.reject(new DOMException('NotAllowedError', 'NotAllowedError'));
                    navigator.credentials.get = () => Promise.reject(new DOMException('NotAllowedError', 'NotAllowedError'));
                }
            ";
            AqualityServices.Browser.ExecuteScript(script);
            AqualityServices.Logger.Info("WebAuthn (Passkey) has been disabled to avoid system dialogs.");
        }
    }
}
