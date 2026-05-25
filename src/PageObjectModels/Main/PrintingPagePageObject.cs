using OpenQA.Selenium;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;

namespace UiTests.PageObjectModels.Main
{
    public class PrintingPagePageObject : PageObjectBase
    {
        public PrintingPagePageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement ButtonMenuTab(string tabName)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:PrintingPage:ButtonMenuTab").Replace("TOKEN_TAB_NAME", tabName));
        private IWebElement ButtonNewTicketsToPrintGeneratePdf(string tab)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:PrintingPage:ButtonNewTicketsToPrintGeneratePdf").Replace("TOKEN_TAB", tab.ToLower()));
        private IWebElement TableReadyToPrintPdf(string tab)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:PrintingPage:TableReadyToPrintPdf").Replace("TOKEN_TAB", tab.ToLower()));
        public bool TableReadyToPrintPdfRowDisplayed(string tab, int row)
            => WebDriver.Displayed($"{XPathConfig.GetValue("Main:PrintingPage:TableReadyToPrintPdf").Replace("TOKEN_TAB", tab.ToLower())}/tbody/tr[{row}]", timeoutMs: 1_000);
        private IWebElement ButtonDialogWasThisPdfSuccessfullyPrinted => WebDriver.FindElement(XPathConfig.GetValue("Main:PrintingPage:ButtonDialogWasThisPdfSuccessfullyPrinted"));

        public void ButtonMenuTabClick(string tabName)
        {
            ButtonMenuTab(tabName).ClickManaged();
        }

        public void ButtonNewTicketsToPrintGeneratePdfClick(string tab)
        {
            ButtonNewTicketsToPrintGeneratePdf(tab).ClickManaged();
        }

        public bool ButtonNewTicketsToPrintGeneratePdfEnabled(string tab)
        {
            return ButtonNewTicketsToPrintGeneratePdf(tab).Enabled;
        }

        public void CheckboxTableReadyToPrintPdfRowPrintedSet(string tab, int row, bool check = true)
        {
            TableReadyToPrintPdf(tab).FindElement($"tbody/tr[{row}]/td[1]//span").SetCheckDataCheckedAttributeElement(check);
        }

        public void ButtonDialogWasThisPdfSuccessfullyPrintedClick()
        {
            ButtonDialogWasThisPdfSuccessfullyPrinted.ClickManaged();
        }
    }
}
