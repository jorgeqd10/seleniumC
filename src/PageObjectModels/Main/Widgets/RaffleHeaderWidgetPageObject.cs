using System.Xml.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace UiTests.PageObjectModels.Main.Widgets
{
    public class RaffleHeaderWidgetPageObject : PageObjectBase
    {
        public RaffleHeaderWidgetPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement ButtonOverviewMenu => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:RaffleHeader:ButtonOverviewMenu"));
        private IWebElement ButtonPauseTicketSources => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:RaffleHeader:ButtonPauseTicketSources"));

        public void ButtonOverviewMenuClick()
        {
            ButtonOverviewMenu.ClickManaged();
        }

        public void ButtonPauseTicketSourcesClick()
        {
            ButtonPauseTicketSources.ClickManaged();
        }
    }
}
