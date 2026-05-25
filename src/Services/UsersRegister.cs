using Microsoft.Extensions.Configuration;

namespace UiTests.Services
{
    public class UsersRegister : IUsersRegister
    {
        private static IConfiguration _configuration = new ConfigurationBuilder().AddJsonFile("users.json").Build();

        public UsersRegister()
        {
        }

        public string GetLogin(string user)
        {
            string login = _configuration.GetValue<string>($"{user}:Login")!;
            if (string.IsNullOrEmpty(login))
            {
                throw new Exception($"Users file Login missing for user: {user}. Please fill the value for it and re-run testcases.");
            }

            return login;
        }

        public string GetPassword(string user)
        {
            string passwordEnvVarKey = _configuration.GetValue<string>($"{user}:PasswordEnvVarKey")!;
            if (string.IsNullOrEmpty(passwordEnvVarKey))
            {
                throw new Exception($"Users file PasswordEnvVarKey missing for user: {user}. Please fill the value for it and re-run testcases.");
            }

            string password = Environment.GetEnvironmentVariable(passwordEnvVarKey)!;
            if (string.IsNullOrEmpty(password))
            {
                throw new Exception($"Password env var missing for user: {user}, PasswordEnvVarKey: {passwordEnvVarKey}. Please set the value for it and re-run testcases.");
            }

            return password;
        }
    }
}
