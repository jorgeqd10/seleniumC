namespace UiTests.Services
{
    public static class RandomService
    {
        public static string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string GenerateRandomPhoneNumber()
        {
            var random = new Random();
            return string.Format(
                "{0:000}-{1:000}-{2:0000}",
                random.Next(0, 1000),
                random.Next(0, 1000),
                random.Next(0, 10000));
        }
    }
}
