using Microsoft.VisualBasic;
using UiTests.Common;

namespace UiTests.Services.Models
{
    public class CreditCard(
        string cardNumber,
        string expirationMonth,
        string expirationYear)
    {
        public string CardNumber { get; set; } = cardNumber;
        public string ExpirationMonth { get; set; } = expirationMonth;
        public string ExpirationYear { get; set; } = expirationYear;

        private static CreditCard Create(string cardType)
        {
            return new CreditCard(
                cardNumber: Variables.GetValue($"TestData:CreditCard:{cardType}:Number"),
                expirationMonth: "12",
                expirationYear: DateTime.UtcNow.Year.ToString());
        }

        public static CreditCard CreateValidVisa() =>
                    Create("Visa");

        public static CreditCard CreateValidMaster() =>
            Create("Master");

        public static CreditCard CreateValidDiscover() =>
            Create("Discover");

        public static CreditCard CreateValidAmex() =>
            Create("Amex");
    }
}
