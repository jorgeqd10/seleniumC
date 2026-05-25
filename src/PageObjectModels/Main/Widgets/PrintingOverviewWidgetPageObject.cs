using OpenQA.Selenium;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;

namespace UiTests.PageObjectModels.Main.Widgets
{
    public class PrintingOverviewWidgetPageObject : PageObjectBase
    {
        public PrintingOverviewWidgetPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement ButtonPrintingPage => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:PrintingOverview:ButtonPrintingPage"));

        public void ButtonPrintingPageClick()
        {
            ButtonPrintingPage.ClickManaged();
        }
    }
}
