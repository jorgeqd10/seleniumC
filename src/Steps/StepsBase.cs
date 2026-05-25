using OpenQA.Selenium;
using UiTests.PageObjectModels;
using UiTests.Services;
using Xunit;

namespace UiTests.Steps
{
    public abstract class StepsBase
    {
        protected StepsBase(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
        {
            Output = testOutputHelper;
            DriverProvider = driverProvider;

            SharedContext = new Dictionary<string, object>();

            CommonPageObject = new CommonPageObject(DriverProvider, testOutputHelper);
        }

        protected ITestOutputHelper Output { get; init; }
        protected IDriverProvider DriverProvider { get; init; }
        protected IWebDriver WebDriver => DriverProvider.GetActiveDriver().GetDriver();
        protected Dictionary<string, object> SharedContext { get; init; }

        protected CommonPageObject CommonPageObject { get; init; }
    }
}
