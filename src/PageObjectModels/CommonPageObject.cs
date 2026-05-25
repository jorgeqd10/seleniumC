using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Shouldly;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;
using Xunit.v3;

namespace UiTests.PageObjectModels
{
    public class CommonPageObject : PageObjectBase
    {
        public CommonPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        public bool TextDisplayedExact(string text) => WebDriver.Displayed($"//*[text()='{text}']");
        private IWebElement PopupStatusButtonClose => WebDriver.FindElement(XPathConfig.GetValue("Common:PopupStatusButtonClose"));
        public void PopupStatusButtonCloseWaitForDisplayed() => WebDriver.WaitForDisplayed(XPathConfig.GetValue("Common:PopupStatusButtonClose"), 5_000);
        public bool PopupStatusButtonCloseDisplayed() => WebDriver.Displayed(XPathConfig.GetValue("Common:PopupStatusButtonClose"), 1_000);
        private IWebElement PopupStatusTextTitle => WebDriver.FindElement(XPathConfig.GetValue("Common:PopupStatusTextTitle"));
        private IWebElement PopupStatusTextMessage => WebDriver.FindElement(XPathConfig.GetValue("Common:PopupStatusTextMessage"));
        private IWebElement ButtonClose => WebDriver.FindElement(XPathConfig.GetValue("Common:ButtonClose"));
        public void PopupStatusTextTitleWaitForDisplayed() => WebDriver.Displayed(XPathConfig.GetValue("Common:PopupStatusTextTitle"), 5_000);
        public bool ErrorMessageDisplayed(string errorMessage) => 
            WebDriver.Displayed(XPathConfig.GetValue("Common:ErrorMessage").Replace("TOKEN_ERROR_MESSAGE", errorMessage), timeoutMs: 5_000);
        private IWebElement PopupWarningMesssageQuestion => WebDriver.FindElement(XPathConfig.GetValue("Common:PopupWarningMesssageQuestion"));
        private IWebElement PopupWarningMessageDescription => WebDriver.FindElement(XPathConfig.GetValue("Common:PopupWarningMessageDescription"));
        public bool PopupSpecificTitleTextDisplayed(string message) =>
            WebDriver.Displayed(XPathConfig.GetValue("Common:PopupSpecificTitleText").Replace("TOKEN_MESSAGE", message), timeoutMs: 5_000);
        private IWebElement PopupButtonCancel => WebDriver.FindElement(XPathConfig.GetValue("Common:PopupButtonCancel"));

        public void PopupStatusButtonCloseClick()
        {
            PopupStatusButtonClose.ClickManaged();
        }

        public string PopupStatusTextTitleGetText()
        {
            return PopupStatusTextTitle.GetAttribute("innerHTML")!;
        }

        public string PopupStatusTextMessageGetText()
        {
            return PopupStatusTextMessage.GetAttribute("innerHTML")!;
        }

        public void ButtonCloseClick()
        {
            ButtonClose.ClickManaged();
        }

        public void PopupButtonCancelClick()
        {
            PopupButtonCancel.ClickManaged();
        }

        public string PopupWarningMesssageQuestionGetText()
        {
            return PopupWarningMesssageQuestion.GetAttribute("innerHTML")!;
        }

        public string PopupWarningMesssageDescriptionGetText()
        {
            return PopupWarningMessageDescription.GetAttribute("innerHTML")!;
        }

        public bool WaitForPopupToDisappear(string message, int timeoutSeconds = 5)
        {
            var xpath = XPathConfig.GetValue("Common:PopupSpecificTitleText").Replace("TOKEN_MESSAGE", message);
            int maxAttempts = timeoutSeconds * 10;
            int attempt = 0;
            while (attempt < maxAttempts)
            {
                var elements = WebDriver.FindElements(By.XPath(xpath));
                if (elements.Count == 0 || !elements[0].Displayed)
                {
                    return true;
                }

                Task.Delay(100).Wait();
                attempt++;
            }

            return false; 
        }
    }
}
