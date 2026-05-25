using OpenQA.Selenium;
using UiTests.Services;
using Xunit;

namespace UiTests.PageObjectModels
{
    public abstract class PageObjectBase
    {
        public PageObjectBase(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
        {
            TestOutputHelper = testOutputHelper;
            DriverProvider = driverProvider;
        }

        protected ITestOutputHelper TestOutputHelper { get; init; }
        protected IDriverProvider DriverProvider { get; init; }

        protected IWebDriver WebDriver => DriverProvider.GetActiveDriver().GetDriver();
    }
}
