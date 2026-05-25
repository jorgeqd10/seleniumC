using UiTests.Services;
using Xunit;

namespace UiTests.Steps
{
    public class DriverManagementSteps : StepsBase
    {
        public DriverManagementSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
        }

        #region Given
        #endregion

        #region When
        public void WhenCreateNewChromeDriverWithId(string driverName, string driverId)
        {
            DriverProvider.AddDriver(driverId, driverName);
        }

        public void WhenThenClickHeaderMenuTime(string driverId)
        {
            DriverProvider.SetActiveDriver(driverId);
        }

        public void WhenThenDisposeDriver(string driverId)
        {
            DriverProvider.DisposeDriver(driverId);
        }
        #endregion

        #region Then
        #endregion
    }
}
