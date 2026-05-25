using System.Reflection;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using UiTests.Common;

namespace UiTests.Infrastructure.Selenium.Drivers
{
    public class ChromeDriver : IDriver
    {
        private readonly IWebDriver _driver;

        public ChromeDriver(bool incognito = false)
        {
            var options = new ChromeOptions();
            options.AddArguments("--start-maximized", "--disable-notifications", "--disable-web-security");
            options.AddUserProfilePreference("autofill.profile_enabled", false);

            if (incognito)
            {
                options.AddArguments("--incognito");
            }

            if (bool.Parse(Variables.GetValue("DriverSetup:Headless")))
            {
                options.AddArguments("--headless");
            }

            if (bool.Parse(Variables.GetValue("DriverSetup:UserUserDataDir")))
            {
                options.AddArguments(Variables.GetValue("DriverSetup:UserDataDir"));
            }

            _driver = new OpenQA.Selenium.Chrome.ChromeDriver(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!, options);
        }

        public void Dispose()
        {
            QuitDriver();
        }

        public IWebDriver GetDriver()
        {
            return _driver;
        }

        public void QuitDriver()
        {
            _driver.Quit();
        }
    }
}
