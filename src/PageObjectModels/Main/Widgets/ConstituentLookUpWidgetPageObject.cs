using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;

namespace UiTests.PageObjectModels.Main.Widgets
{
    public class ConstituentLookUpWidgetPageObject : PageObjectBase
    {
        public ConstituentLookUpWidgetPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement ButtonExpand => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ConstituentLookUp:ButtonExpand"));
        private IWebElement SelectSearchBy => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ConstituentLookUp:SelectSearchBy"));
        private IWebElement InputTextSearch => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ConstituentLookUp:InputTextSearch"));
        private IWebElement ButtonSearch => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:ConstituentLookUp:ButtonSearch"));

        public void ButtonExpandClick()
        {
            ButtonExpand.ClickManaged();
        }

        public void SelectSearchBySelectByText(string text)
        {
            new SelectElement(SelectSearchBy).SelectByText(text);
        }

        public void InputTextSearchEnter(string text)
        {
            InputTextSearch.SendTextWithClear(text);
        }

        public string InputTextSearchGetValue()
        {
            return InputTextSearch.GetAttribute("value")!;
        }

        public void ButtonSearchClick()
        {
            ButtonSearch.ClickManaged();
        }
    }
}
