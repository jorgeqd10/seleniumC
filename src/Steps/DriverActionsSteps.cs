using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Common;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.PageObjectModels;
using UiTests.Services;
using Xunit;

namespace UiTests.Steps
{
    public class DriverActionsSteps : StepsBase
    {
        private readonly string _raffleBaseUrl = Variables.GetValue("Environment:RaffleBaseUrl");
        private readonly string _oklahomaWebUrl = Variables.GetValue("Environment:OklahomaWeb");

        public DriverActionsSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
        }

        #region Given
        #endregion

        #region When
        public void WhenNavigateToAllEventsOverviewPage()
        {
            WebDriver.Navigate().GoToUrl($"{_raffleBaseUrl}/summary");
        }

        public void WhenNavigateToAllTasksOverviewPage()
        {
            WebDriver.Navigate().GoToUrl($"{_raffleBaseUrl}/allTasks");
        }

        public void WhenNavigateToStateLevelRestrictionsPage()
        {
            WebDriver.Navigate().GoToUrl($"{_raffleBaseUrl}/stateRestrictions");
        }

        public void WhenNavigateToRaffleWithId(Guid eventFeatureId)
        {
            WebDriver.Navigate().GoToUrl($"{_raffleBaseUrl}/{eventFeatureId}");
        }

        public void WhenNavigateToPreCreatedRaffle(string raffleIdKey)
        {
            WebDriver.Navigate().GoToUrl($"{_raffleBaseUrl}/{Variables.GetValue($"Environment:PreCreateRaffleIds:{raffleIdKey}")}");
        }

        public void WhenCacheCurrentUrlWithKey(string key)
        {
            SharedContext[key] = WebDriver.Url;
            Output.WriteLine($"Cached URL, key: {key}, value: {SharedContext[key]}");
        }

        public void WhenGoToCachedUrlCacheKey(string key)
        {
            WebDriver.Navigate().GoToUrl(SharedContext[key].ToString()!);
        }

        public void WhenRefreshPage()
        {
            WebDriver.Navigate().Refresh();
        }

        public void WhenBrowserBack(int timeoutMs = 10000)
        {
            Output.WriteLine("Navigating back using browser Back.");
            WebDriver.Navigate().Back();
            WaitForPageReady(timeoutMs);
        }

        private void WaitForPageReady(int timeoutMs = 10000)
        {
            // Note: Selenium 4 WebDriverWait signature may differ depending on your version.
            // This version uses the (driver, timeout) constructor, polling defaults are fine for most cases.
            var wait = new WebDriverWait(WebDriver, TimeSpan.FromMilliseconds(timeoutMs));

            var ready = wait.Until(d =>
            {
                try
                {
                    var state = ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString();
                    return state == "complete";
                }
                catch
                {
                    return false;
                }
            });

            Output.WriteLine($"Page ready state reached: {ready}");
        }

        public void WhenWaitForDisplayed(string xpathKey)
        {
            var xpath = XPathConfig.GetValue(xpathKey);
            Output.WriteLine($"Waiting for displayed: {xpathKey} => {xpath}");
            WebDriver.WaitForDisplayed(xpath);
        }

        public void WhenNavigateToWeb()
        {
            WebDriver.Navigate().GoToUrl($"{_oklahomaWebUrl}");
        }
        #endregion

        #region Then
        #endregion

    }
}
