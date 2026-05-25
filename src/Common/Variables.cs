using Microsoft.Extensions.Configuration;

namespace UiTests.Common
{
    public static class Variables
    {
        private static IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("variables.json").Build();

        public static string GetValue(string path)
        {
            string result = _configuration.GetValue<string>(path)!;
            if (string.IsNullOrEmpty(result))
            {
                throw new Exception($"Variables file value missing for key path: {path}. Please fill the value for it and re-run testcases.");
            }

            return result;
        }

        public static List<string> GetAllSectionValues(string path)
        {
            return _configuration.GetSection(path).Get<List<string>>()!;
        }
    }
}
