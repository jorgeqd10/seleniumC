using System.Runtime.CompilerServices;
using UiTests.PageObjectModels.Main;
using UiTests.PageObjectModels.Main.Widgets;
using UiTests.Services;
using UiTests.Services.Models;
using UiTests.Steps.Basic;
using Xunit;

namespace UiTests.Steps.Composite
{
    public class CreditCardPurchaseCompositeSteps : StepsBase
    {
        private readonly MainPageSteps _mainPageSteps;
        private readonly CreditCardPurchasePageSteps _creditCardPurchasePageSteps;
        public CreditCardPurchaseCompositeSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _mainPageSteps = new MainPageSteps(driverProvider, output);
            _creditCardPurchasePageSteps = new CreditCardPurchasePageSteps(driverProvider, output);
        }

        #region When
        public void WhenMakePhonePurchase(
            string ticketAmount,
            Constituent constituent,
            CreditCard creditCard,
            bool? hasAdditionalDonation = null,
            string? donationAmount = null)
        {
            _mainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();

            _creditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Phone",
                zipCode: constituent.ZipCode,
                ticketAmount: ticketAmount,
                phoneNumber: constituent.PhoneNumber,
                prefix: constituent.Prefix,
                firstName: constituent.FirstName,
                lastName: constituent.LastName,
                suffix: constituent.Suffix,
                email: constituent.Email,
                streetAddress: constituent.StreetAddress,
                city: constituent.City,
                state: constituent.State,
                contactZipCode: constituent.ZipCode,
                cardNumber: creditCard.CardNumber,
                expirationMonth: creditCard.ExpirationMonth,
                expirationYear: creditCard.ExpirationYear,
                hasAdditionalDonation: hasAdditionalDonation,
                donationAmount: donationAmount);

            _creditCardPurchasePageSteps.WhenButtonPurchaseClick();
        }
        #endregion

        #region Then
        #endregion
    }
}
