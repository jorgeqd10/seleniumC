namespace UiTests.Infrastructure.Selenium.Drivers
{
    public class DriverFactory
    {
        public static IDriver GetDriver(string driverName)
        {
            switch (driverName)
            {
                case "ChromeDriver":
                    return new ChromeDriver();
                default:
                    throw new NotImplementedException($"Implementation of driver with name {driverName} does not exist. Provide valid driver.");
            }
        }
    }
}
