using Aquality.Selenium.Elements.Interfaces;
using Aquality.Selenium.Forms;
using OpenQA.Selenium;

namespace TestYandexApi.YandexDriveTests.Pages
{
    public class TextFilePage : Form
    {
        private readonly ILabel Page = ElementFactory.GetLabel(By.XPath("//*[contains(@class,'__page')]"), "Page text");

        public TextFilePage() : base(By.XPath("//*[contains(@class,'__page')]"), "Text file page") { }

        public string GetPageText() => Page.GetText();
    }
}
