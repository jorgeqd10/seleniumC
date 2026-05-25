using UiTests.Infrastructure.Selenium.Drivers;

namespace UiTests.Services
{
    public interface IDriverProvider : IDisposable
    {
        void AddDriver(string driverId, string driverName, bool incognito = false);
        void DisposeDriver(string driverId);
        void SetActiveDriver(string driverId, bool changeFocusToActiveDriver = true);
        IDriver GetActiveDriver();
        bool Exists(string driverId);
    }
}
