using OpenQA.Selenium;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;

namespace UiTests.PageObjectModels.Main.Widgets
{
    public class CreditCardPurchaseWidgetPageObject : PageObjectBase
    {
        public CreditCardPurchaseWidgetPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement ButtonPurchaseTicket => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:CreditCardPurchase:ButtonPurchaseTicket"));
        public bool ButtonPurchaseTicketDisplayed => WebDriver.Displayed(XPathConfig.GetValue("Main:Widgets:CreditCardPurchase:ButtonPurchaseTicket"));

        public void ButtonPurchaseTicketClick()
        {
            ButtonPurchaseTicket.ClickManaged();
        }
    }
}
