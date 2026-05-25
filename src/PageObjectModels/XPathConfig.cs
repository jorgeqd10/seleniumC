using Microsoft.Extensions.Configuration;

namespace UiTests.PageObjectModels
{
    public class XPathConfig
    {
        private static IConfiguration _xPathConfig = new ConfigurationBuilder().AddJsonFile("xpathconfig.json").Build();

        public static string GetValue(string controlName)
        {
            string result = _xPathConfig.GetValue<string>(controlName)!;

            if (string.IsNullOrEmpty(result))
            {
                throw new Exception($"XPath config file value missing for control: {controlName}. Please fill the XPath value for it and re-run testcases.");
            }

            return result;
        }
    }
}
