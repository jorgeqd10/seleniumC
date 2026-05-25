using OpenQA.Selenium;
using UiTests.Common.Utils;

namespace UiTests.Infrastructure.Selenium.Extensions
{
    public static class WebDriverExtensions
    {
        private const int FindElementPollingTimeoutMs = 40_000;
        private const int FindElementPollingIntervalMs = 100;
        private const int ElementDisplayedPollingTimeoutMs = 2_000;
        private const int ElementDisplayedPollingIntervalMs = 100;
        private const int WaitForNotDisplayedPreFixedWaitTimeMs = 500;
        private const int WaitForDisplayedPollingTimeoutMs = 20_000;
        private const int WaitForDisplayedPollingIntervalMs = 100;

        public static IWebElement FindElement(this IWebDriver driver, string xpath)
        {
            IWebElement result = null!;

            bool pollingResult = PollingUtils.WaitUntil(
                () =>
                {
                    try
                    {
                        result = driver.FindElement(By.XPath(xpath));
                        result.SetXpath(xpath);
                    }
                    catch
                    {
                        result = null;
                    }

                    return result;
                },
                (result) => result != null,
                FindElementPollingTimeoutMs,
                FindElementPollingIntervalMs);

            if (!pollingResult)
            {
                throw new Exception("Polling failed");
            }

            return result;
        }

        public static bool Displayed(this IWebDriver driver, string xpath, int timeoutMs = ElementDisplayedPollingTimeoutMs)
        {
            bool pollingResult = PollingUtils.WaitUntil(
                () =>
                {
                    try
                    {
                        return driver.FindElement(By.XPath(xpath)).Displayed;
                    }
                    catch
                    {
                        return false;
                    }
                },
                (result) => result == true,
                timeoutMs,
                ElementDisplayedPollingIntervalMs);

            return pollingResult;
        }

        public static void WaitForDisplayed(this IWebDriver driver, string xpath, int timeoutMs = WaitForDisplayedPollingTimeoutMs)
        {
            bool pollingResult = PollingUtils.WaitUntil(
                () =>
                {
                    try
                    {
                        return driver.FindElement(By.XPath(xpath)).Displayed;
                    }
                    catch
                    {
                        return false;
                    }
                },
                (result) => result == true,
                timeoutMs,
                WaitForDisplayedPollingIntervalMs);

            if (!pollingResult)
            {
                throw new Exception($"WaitForDisplayed failed, xpath: {xpath}, timeout (ms): {timeoutMs}");
            }
        }

        public static void WaitForNotDisplayed(this IWebDriver driver, string xpath)
        {
            // Exceptional sleep for "blinking" elements (that may need some take to get displayed first)
            Thread.Sleep(WaitForNotDisplayedPreFixedWaitTimeMs);
            bool pollingResult = PollingUtils.WaitUntil(
                () =>
                {
                    try
                    {
                        return driver.FindElement(By.XPath(xpath)).Displayed;
                    }
                    catch
                    {
                        return false;
                    }
                },
                (result) => result == false,
                WaitForDisplayedPollingTimeoutMs,
                WaitForDisplayedPollingIntervalMs);

            if (!pollingResult)
            {
                throw new Exception($"WaitForNotDisplayed failed, xpath: {xpath}, timeout (ms): {WaitForDisplayedPollingTimeoutMs}");
            }
        }
    }

}
