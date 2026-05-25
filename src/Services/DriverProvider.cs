using System;
using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Remote;
using UiTests.Infrastructure.Selenium.Drivers;

namespace UiTests.Services
{
    public class DriverProvider : IDriverProvider
    {
        private Dictionary<string, IDriver> _drivers;
        private IDriver? _activeDriver = null;
        // Flag to determine if we should use LambdaTest cloud grid
        private readonly bool _useLambdaTest;
        private readonly string _ltUsername;
        private readonly string _ltAccessKey;
        private readonly string _buildName;

        public DriverProvider()
        {
            _drivers = new Dictionary<string, IDriver>();
            _ltUsername = Environment.GetEnvironmentVariable("LT_USERNAME") ?? "";
            _ltAccessKey = Environment.GetEnvironmentVariable("LT_ACCESS_KEY") ?? "";
            // Priority: LT_BUILD_NAME first, then BUILD_NUMBER, then default
            _buildName = Environment.GetEnvironmentVariable("LT_BUILD_NAME")
                         ?? Environment.GetEnvironmentVariable("BUILD_NUMBER")
                         ?? "Local-Debug";
            _useLambdaTest = !string.IsNullOrEmpty(_ltUsername) && !string.IsNullOrEmpty(_ltAccessKey);
        }

        public void AddDriver(string driverId, string driverName, bool incognito = false)
        {
            if (_drivers.ContainsKey(driverId))
            {
                throw new Exception($"Driver with id {driverId} was already created");
            }

            // Use LambdaTest driver if enabled, otherwise use local driver factory
            if (_useLambdaTest)
            {
                _drivers.Add(driverId, CreateLambdaTestDriver(driverName, incognito));
            }
            else
            {
                _drivers.Add(driverId, DriverFactory.GetDriver(driverName));
            }
        }

        public void Dispose()
        {
            foreach (var driverId in _drivers.Keys)
            {
                DisposeDriver(driverId);
            }
        }

        public void DisposeDriver(string driverId)
        {
            if (!_drivers.ContainsKey(driverId))
            {
                throw new KeyNotFoundException($"Tried to remove driver {driverId} that does not exist");
            }

            _drivers[driverId].QuitDriver();
            _activeDriver = null;
            _drivers.Remove(driverId);
        }

        public bool Exists(string driverId)
        {
            return _drivers.ContainsKey(driverId);
        }

        public IDriver GetActiveDriver()
        {
            if (_activeDriver == null)
            {
                throw new NullReferenceException("There is no active driver set, set driver first");
            }

            return _activeDriver;
        }

        public void SetActiveDriver(string driverId, bool changeFocusToActiveDriver = true)
        {
            if (!_drivers.ContainsKey(driverId))
            {
                throw new KeyNotFoundException($"Tried to set active driver {driverId} that does not exist yet, create driver first");
            }

            _activeDriver = _drivers[driverId];

            if (changeFocusToActiveDriver)
            {
                ChangeFocusToActiveDriver();
            }
        }

        private void ChangeFocusToActiveDriver()
        {
            var window = GetActiveDriver().GetDriver().Manage().Window;
            window.Minimize();
            window.Maximize();
        }

        // Creates a LambdaTest remote driver wrapper
        private IDriver CreateLambdaTestDriver(string driverName, bool incognito = false)
        {
            // Configure ChromeOptions for LambdaTest
            ChromeOptions options = new ChromeOptions();
            options.BrowserVersion = "latest";
            // Add incognito argument if requested
            if (incognito)
            {
                options.AddArgument("--incognito");
            }
            // LambdaTest specific capabilities
            Dictionary<string, object> ltOptions = new Dictionary<string, object>();
            ltOptions.Add("username", _ltUsername);
            ltOptions.Add("accessKey", _ltAccessKey);
            ltOptions.Add("platformName", "Windows 10");
            ltOptions.Add("project", "Raffle UI Tests");
            ltOptions.Add("build", _buildName);
            ltOptions.Add("name", $"Test: {driverName}");
            ltOptions.Add("w3c", true);
            ltOptions.Add("plugin", "c#-c#");
            // Enable debugging features (optional - helps with troubleshooting)
            ltOptions.Add("network", true);
            ltOptions.Add("video", true);
            ltOptions.Add("console", true);
            options.AddAdditionalOption("LT:Options", ltOptions);
            // Create remote WebDriver pointing to LambdaTest hub
            IWebDriver remoteDriver = new RemoteWebDriver(
                new Uri("https://hub.lambdatest.com/wd/hub/"),
                options
            );
            // Wrap the remote driver in your existing IDriver interface
            return new LambdaTestDriver(remoteDriver, _ltUsername, _ltAccessKey, _buildName);
        }
    }
}