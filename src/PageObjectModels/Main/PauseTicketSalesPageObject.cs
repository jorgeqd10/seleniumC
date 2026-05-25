using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Shouldly;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace UiTests.PageObjectModels.Main
{
    public class PauseTicketSalesPageObject : PageObjectBase
    {
        public PauseTicketSalesPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement LabelCheckboxTicketSource(string ticketSource) =>
            WebDriver.FindElement(XPathConfig.GetValue("Main:PauseTicketSales:LabelCheckboxTicketSource").Replace("TOKEN_TICKET_SOURCE", ticketSource));
        private IWebElement ButtonResumeTicketSales(string ticketSource)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:PauseTicketSales:ButtonResumeTicketSales").Replace("TOKEN_TICKET_SOURCE", ticketSource));
        private IWebElement ButtonPause => WebDriver.FindElement(XPathConfig.GetValue("Main:PauseTicketSales:ButtonPause"));

        public void LabelCheckboxTicketSourceSet(string ticketSource, bool check = true)
        {
            LabelCheckboxTicketSource(ticketSource).SetCheckDataCheckedAttributeElement(check);
        }

        public void ButtonResumeTicketSalesClick(string ticketSource)
        {
            ButtonResumeTicketSales(ticketSource).ClickManaged();
        }

        public void ButtonPauseClick()
        {
            ButtonPause.ClickManaged();
        }
    }
}
