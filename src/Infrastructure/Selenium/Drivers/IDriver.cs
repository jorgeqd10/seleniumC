using OpenQA.Selenium;

namespace UiTests.Infrastructure.Selenium.Drivers
{
    public interface IDriver : IDisposable
    {
        IWebDriver GetDriver();
        void QuitDriver();
    }
}
