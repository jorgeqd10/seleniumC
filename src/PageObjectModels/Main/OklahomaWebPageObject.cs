using System.Xml.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace UiTests.PageObjectModels.Main
{
    public class OklahomaWebPageObject : PageObjectBase
    {
        public OklahomaWebPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement InputZipCode => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:InputZipCode"));
        public bool LabelZipAcceptedDisplayed => WebDriver.Displayed(XPathConfig.GetValue("Main:OklahomaPage:LabelZipAccepted"), timeoutMs:20_000);
        private IWebElement ButtonGetYourTickets => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:ButtonGetYourTickets"));
        private IWebElement ButtonNext => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:ButtonNext"));
        private IWebElement InputFirstName => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:InputFirstName"));
        private IWebElement InputLastName => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:InputLastName"));
        private IWebElement InputStreetAddress => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:InputStreetAddress"));
        private IWebElement InputPhone => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:InputPhone"));
        private IWebElement InputEmail => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:InputEmail"));
        private IWebElement ButtonGoToPaymentInformation => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:ButtonGoToPaymentInformation"));
        private IWebElement InputCardNumber => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:InputCardNumber"));
        private IWebElement InputCVV => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:InputCVV"));
        private IWebElement CheckboxTermAgreement => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:CheckboxTermAgreement"));
        private IWebElement ButtonGet1Tickets => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:ButtonGet1Tickets"));
        private IWebElement SelectExpMonth => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:SelectExpMonth"));
        private IWebElement SelectExpYear => WebDriver.FindElement(XPathConfig.GetValue("Main:OklahomaPage:SelectExpYear"));
        public bool LabelConfirmationNumberDisplayed => WebDriver.Displayed(XPathConfig.GetValue("Main:OklahomaPage:LabelConfirmationNumber"), timeoutMs: 20_000);

        public void InputZipCodeEnter(string text)
        {
            var wait = new WebDriverWait(WebDriver, TimeSpan.FromSeconds(20));
            wait.Until(driver =>
            {
                var element = driver.FindElement(
                    By.XPath(XPathConfig.GetValue("Main:OklahomaPage:InputZipCode")));
                return element.Displayed && element.Enabled;
            });

            InputZipCode.SendTextWithClear(text);
        }

        public void ButtonGetYourTicketsClick()
        {
            ButtonGetYourTickets.ClickManaged();
        }

        public void ButtonNextClick()
        {
            ButtonNext.ClickManaged();
        }

        public void InputFirstNameEnter(string text)
        {
            InputFirstName.SendTextWithClear(text);
        }

        public void InputLastNameEnter(string text)
        {
            InputLastName.SendTextWithClear(text);
        }

        public void InputStreetAddressEnter(string text)
        {
            InputStreetAddress.SendTextWithClear(text);
        }

        public void InputPhoneEnter(string text)
        {
            InputPhone.SendTextWithClear(text);
        }

        public void InputEmailEnter(string text)
        {
            InputEmail.SendTextWithClear(text);
        }

        public void ButtonGoToPaymentInformationClick()
        {
            ButtonGoToPaymentInformation.ClickManaged();
        }

        public void InputCardNumberEnter(string text)
        {
            InputCardNumber.SendTextWithClear(text);
        }

        public void InputCVVEnter(string text)
        {
            InputCVV.SendTextWithClear(text);
        }

        public void CheckboxTermAgreementClick()
        {
            CheckboxTermAgreement.ClickManaged();
        }

        public void ButtonGet1TicketsClick()
        {
            ButtonGet1Tickets.ClickManaged();
        }

        public void SelectExpMonthByText(string expMonth)
        {
            new SelectElement(SelectExpMonth).SelectByText(expMonth);
        }

        public void SelectExpYearByText(string expYear)
        {
            new SelectElement(SelectExpYear).SelectByText(expYear);
        }

        public void WaitForConfirmationLabel()
        {
            WebDriver.Displayed(
                XPathConfig.GetValue("Main:OklahomaPage:LabelConfirmationNumber"),
                timeoutMs: 20_000);
        }
    }
}
