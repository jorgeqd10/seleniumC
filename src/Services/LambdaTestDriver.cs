using System;
using OpenQA.Selenium;
using UiTests.Infrastructure.Selenium.Drivers;

namespace UiTests.Services
{
    public class LambdaTestDriver : IDriver
    {
        private readonly IWebDriver _webDriver;
        private readonly string _ltUsername;
        private readonly string _ltAccessKey;
        private readonly string _buildName;
        private string _testStatus = "passed";

        public LambdaTestDriver(IWebDriver webDriver, string ltUsername, string ltAccessKey, string buildName)
        {
            _webDriver = webDriver ?? throw new ArgumentNullException(nameof(webDriver));
            _ltUsername = ltUsername;
            _ltAccessKey = ltAccessKey;
            _buildName = buildName;
        }

        public IWebDriver GetDriver()
        {
            return _webDriver;
        }

        public void QuitDriver()
        {
            // Set test status in LambdaTest before quitting
            try
            {
                var executor = (IJavaScriptExecutor)_webDriver;
                executor.ExecuteScript("lambda-status=" + _testStatus);
            }
            catch (Exception)
            {
                // Ignore errors when setting status
            }
            _webDriver.Quit();
            _webDriver.Dispose();
        }

        public void Dispose()
        {
            QuitDriver();
        }

        public void SetTestStatus(string status)
        {
            _testStatus = status;
        }
    }
}