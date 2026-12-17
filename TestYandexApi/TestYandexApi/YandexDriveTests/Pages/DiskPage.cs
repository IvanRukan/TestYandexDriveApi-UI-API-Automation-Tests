using Aquality.Selenium.Browsers;
using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace TestYandexApi.YandexDriveTests.Pages
{
    public class DiskPage : Form
    {
        private By GetFileLocator(string filename) => By.XPath($"//*[contains(@class,'listing__items')]//*[contains(@aria-label,'{filename}')]");
        private By GetImgLocator(string filename) => By.XPath($"//img[contains(@src,'name={filename}')]");
        private readonly IButton CloseImageButton = ElementFactory.GetButton(By.XPath("//button[contains(@class,'button_close')]"), "Close image");
        private readonly IButton ConfirmDeleteButton = ElementFactory.GetButton(By.XPath("//*[contains(@class,'dialog')]//button[contains(@class,'submit')]"), "Delete image");
        private readonly ILabel TrashBin = ElementFactory.GetLabel(By.XPath("//*[@id='/trash']"), "Trash bin");
        private const string FileNameAttr = "aria-label";

        public DiskPage() : base(By.XPath("//*[contains(@class,'InfoSpace')]"), "Disk Interactive Page") { }

        public bool IsFileDisplayed(string fileName)
        {
            var fileElement = ElementFactory.GetLabel(GetFileLocator(fileName), $"File '{fileName}'");
            return fileElement.State.WaitForDisplayed();
        }

        public string GetFileName(string fileName)
        {
            var fileElement = ElementFactory.GetLabel(GetFileLocator(fileName), $"File '{fileName}'");
            return fileElement.GetAttribute(FileNameAttr);
        }

        public void OpenFile(string fileName)
        {
            var fileElement = ElementFactory.GetButton(GetFileLocator(fileName), $"File '{fileName}'");
            fileElement.MouseActions.DoubleClick();
        }

        public void ClickCloseImageButton() => CloseImageButton.Click();

        public void DragFileToTrash(string fileName)
        {
            var fileElement = ElementFactory.GetButton(GetImgLocator(fileName), $"Image '{fileName}'");
            var actions = new Actions(AqualityServices.Browser.Driver);
            actions.DragAndDrop(fileElement.GetElement(), TrashBin.GetElement()).Perform();
        }

        public void ClickConfirmDeleteButton() => ConfirmDeleteButton.Click();
    }
}
