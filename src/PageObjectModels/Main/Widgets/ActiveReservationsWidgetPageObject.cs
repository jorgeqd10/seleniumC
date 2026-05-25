using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;

namespace UiTests.PageObjectModels.Main.Widgets
{
    public class ActiveReservationsWidgetPageObject : PageObjectBase
    {
        public ActiveReservationsWidgetPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement ButtonAdd => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ActiveReservation:ButtonAdd"));
        public bool ButtonAddDisplayed => WebDriver.Displayed(XPathConfig.GetValue("Main:Widgets:ActiveReservation:ButtonAdd"), timeoutMs: 20_000);
        private IWebElement SelectTicketSource => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ActiveReservation:SelectTicketSource"));
        private IWebElement InputQuantity => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ActiveReservation:InputQuantity"));
        private IWebElement ButtonSave => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ActiveReservation:ButtonSave"));
        private IWebElement ButtonEditReservation(string sourceReservation) => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ActiveReservation:ButtonEditReservation").Replace("TOKEN_SOURCE_RESERVATION", sourceReservation));
        private IWebElement ButtonDeleteReservation(string sourceReservation) => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ActiveReservation:ButtonDeleteReservation").Replace("TOKEN_SOURCE_RESERVATION", sourceReservation));
        private IWebElement InputReserved => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ActiveReservation:InputReserved"));

        public void ButtonAddClick()
        {
            ButtonAdd.ClickManaged();
        }

        public void SelectTicketSourceSelectByText(string text)
        {
            try
            {
                WebDriverWait wait = new WebDriverWait(WebDriver, TimeSpan.FromSeconds(10));
                wait.Until(driver =>
                {
                    var select = new SelectElement(SelectTicketSource);
                    return select.Options.Count > 0;
                });
                var selectElement = new SelectElement(SelectTicketSource);
                selectElement.SelectByText(text);
                TestOutputHelper.WriteLine($"Successfully selected '{text}' from ticket source dropdown");
            }
            catch (WebDriverTimeoutException)
            {
                throw new Exception($"Dropdown options never loaded. Could not select '{text}'");
            }
            catch (NoSuchElementException)
            {
                throw new Exception($"Option '{text}' not found in ticket source dropdown");
            }
        }

        public void InputQuantityEnter(string text)
        {
            InputQuantity.SendTextWithClear(text);
        }

        public string InputQuantityGetValue()
        {
            return InputQuantity.GetAttribute("value")!;
        }

        public void ButtonSaveClick()
        {
            ButtonSave.ClickManaged();
        }

        public void ButtonEditReservationClick(string sourceReservation)
        {
            ButtonEditReservation(sourceReservation).ClickManaged();
        }

        public void ButtonDeleteReservationClick(string sourceReservation)
        {
            ButtonDeleteReservation(sourceReservation).ClickManaged();
        }

        public void InputReservedEnter(string text)
        {
            InputReserved.SendTextWithClear(text);
        }
    }
}
