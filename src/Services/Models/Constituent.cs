using UiTests.Common;

namespace UiTests.Services.Models
{
    public class Constituent(
        string zipCode,
        string phoneNumber,
        string firstName,
        string lastName,
        string streetAddress,
        string city,
        string state,
        string? mailerType = null,
        string? email = null,
        string? prefix = null,
        string? suffix = null)
    {
        public string ZipCode { get; set; } = zipCode;
        public string? MailerType { get; set; } = mailerType;
        public string PhoneNumber { get; set; } = phoneNumber;
        public string FirstName { get; set; } = firstName;
        public string LastName { get; set; } = lastName;
        public string StreetAddress { get; set; } = streetAddress;
        public string City { get; set; } = city;
        public string State { get; set; } = state;
        public string? Email { get; set; } = email;
        public string? Prefix { get; set; } = prefix;
        public string? Suffix { get; set; } = suffix;

        public static Constituent Create(string state, string? mailerType = null, string ? email = null, string? prefix = null, string? suffix = null)
        {
            return new Constituent(
                zipCode: Variables.GetValue($"TestData:Constituent:{state}:ZipCode"),
                mailerType: mailerType,
                phoneNumber: RandomService.GenerateRandomPhoneNumber(),
                prefix: prefix,
                firstName: RandomService.GenerateRandomString(10),
                lastName: RandomService.GenerateRandomString(10),
                streetAddress: RandomService.GenerateRandomString(10),
                city: RandomService.GenerateRandomString(10),
                state: state,
                suffix: suffix,
                email: email);
        }
    }
}
