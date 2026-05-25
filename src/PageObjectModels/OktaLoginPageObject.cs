using OpenQA.Selenium;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;

namespace UiTests.PageObjectModels
{
    public class OktaLoginPageObject : PageObjectBase
    {
        public OktaLoginPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement InputTextUser => WebDriver.FindElement(XPathConfig.GetValue("OktaLogin:InputTextUser"));
        private IWebElement ButtonUserNext => WebDriver.FindElement(XPathConfig.GetValue("OktaLogin:ButtonUserNext"));
        private IWebElement ButtonPasswordSelect => WebDriver.FindElement(XPathConfig.GetValue("OktaLogin:ButtonPasswordSelect"));
        private IWebElement InputTextPassword => WebDriver.FindElement(XPathConfig.GetValue("OktaLogin:InputTextPassword"));
        private IWebElement ButtonPasswordVerify => WebDriver.FindElement(XPathConfig.GetValue("OktaLogin:ButtonPasswordVerify"));

        public void InputTextUserEnter(string login)
        {
            InputTextUser.SendTextWithClear(login);
        }

        public void ButtonUserNextClick()
        {
            ButtonUserNext.ClickManaged();
        }

        public void ButtonPasswordSelectClick()
        {
            ButtonPasswordSelect.ClickManaged();
        }

        public void InputTextPasswordEnter(string password)
        {
            InputTextPassword.SendTextWithClear(password);
        }

        public void ButtonPasswordVerifyClick()
        {
            ButtonPasswordVerify.ClickManaged();
        }
    }
}
