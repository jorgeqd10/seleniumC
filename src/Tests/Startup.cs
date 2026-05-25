using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UiTests.Services;
using UiTests.Services.Api.Raffle;

namespace UiTests.Tests
{
    public class Startup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false)
                .Build();

            if (config.GetValue<bool>("UseLocalSettings"))
            {
                LoadLocalEnvVariables(config);
            }

            services.AddSingleton<IUsersRegister, UsersRegister>();
            services.AddScoped<IDriverProvider, DriverProvider>();
            services.AddSingleton<InventoriesApi>();
        }

        private static void LoadLocalEnvVariables(IConfiguration config)
        {
            foreach (var entry in config.GetSection("LocalEnvVariables").GetChildren())
            {
                Environment.SetEnvironmentVariable(entry.Key, entry.Value);
            }
        }
    }
}