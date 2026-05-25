using Shouldly;
using UiTests.Common.Utils;
using UiTests.PageObjectModels;
using UiTests.PageObjectModels.Main;
using UiTests.PageObjectModels.Main.Widgets;
using UiTests.Services;
using Xunit;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UiTests.Steps.Basic
{
    public class CreditCardPurchasePageSteps : StepsBase
    {
        private readonly CreditCardPurchasePageObject _creditCardPurchasePageObject;
        private readonly CreditCardPurchaseWidgetPageObject _creditCardPurchaseWidgetPageObject;
        private readonly CommonPageObject _commonPageObject;
        private readonly DriverActionsSteps _driverActionsSteps;

        public CreditCardPurchasePageSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _creditCardPurchasePageObject = new CreditCardPurchasePageObject(driverProvider, output);
            _creditCardPurchaseWidgetPageObject = new CreditCardPurchaseWidgetPageObject(driverProvider, output);
            _commonPageObject = new CommonPageObject(driverProvider, output);
            _driverActionsSteps = new DriverActionsSteps(driverProvider, output);
        }

        #region When
        public void WhenPopulateCreditCardPurchase(
            string? ticketSource = null,
            string? zipCode = null,
            string? purchaseDate = null,
            string? mailerType = null,
            string? ticketAmount = null,
            string? phoneNumber = null,
            string? prefix = null,
            string? firstName = null,
            string? lastName = null,
            string? suffix = null,
            string? email = null,
            string? streetAddress = null,
            string? city = null,
            string? state = null,
            string? contactZipCode = null,
            string? cardNumber = null,
            string? expirationMonth = null,
            string? expirationYear = null,
            bool? hasAdditionalDonation = null,
            string? donationAmount = null)
        {
            if (ticketSource != null)
            {
                _creditCardPurchasePageObject.SelectTicketSourceSelectByText(ticketSource);
            }

            if (zipCode != null)
            {
                _creditCardPurchasePageObject.InputZipCodeEnter(zipCode);
            }

            if (purchaseDate != null)
            {
                _creditCardPurchasePageObject.InputPurchaseDateEnter(purchaseDate);
            }

            if (mailerType != null)
            {
                _creditCardPurchasePageObject.SelectMailerTypeByText(mailerType);
            }

            if (ticketAmount != null)
            {
                _creditCardPurchasePageObject.SelectTicketAmountSelectByText(ticketAmount);
            }

            if (phoneNumber != null)
            {
                _creditCardPurchasePageObject.InputPhoneNumberEnter(phoneNumber);
                if (_creditCardPurchasePageObject.ButtonNewConstituentDisplayed)
                {
                    _creditCardPurchasePageObject.ButtonNewConstituentClick();
                }
            }

            if (prefix != null)
            {
                _creditCardPurchasePageObject.SelectPrefixByText(prefix);
            }

            if (firstName != null)
            {
                _creditCardPurchasePageObject.InputFirstNameEnter(firstName);
            }

            if (lastName != null)
            {
                _creditCardPurchasePageObject.InputLastNameEnter(lastName);
            }

            if (suffix != null)
            {
                _creditCardPurchasePageObject.SelectSuffixByText(suffix);
            }

            if (email != null)
            {
                _creditCardPurchasePageObject.InputEmailEnter(email);
            }

            if (streetAddress != null)
            {
                _creditCardPurchasePageObject.InputStreetAddressEnter(streetAddress);
            }

            if (city != null)
            {
                _creditCardPurchasePageObject.InputCityEnter(city);
            }

            if (state != null)
            {
                _creditCardPurchasePageObject.SelectStateByText(state);
            }

            if (contactZipCode != null)
            {
                _creditCardPurchasePageObject.InputContactZipCodeEnter(contactZipCode);
            }

            if (cardNumber != null)
            {
                _creditCardPurchasePageObject.InputCardNumberEnter(cardNumber);
            }

            if (expirationMonth != null)
            {
                _creditCardPurchasePageObject.SelectExpirationMonthByText(expirationMonth);
            }

            if (expirationYear != null)
            {
                _creditCardPurchasePageObject.SelectExpirationYearByText(expirationYear);
            }

            if (hasAdditionalDonation != null)
            {
                _creditCardPurchasePageObject.InputCheckboxAdditionalDonationSet((bool)hasAdditionalDonation);
            }

            if (donationAmount != null)
            {
                _creditCardPurchasePageObject.InputDonationAmountEnter(donationAmount);
            }
        }

        public void WhenButtonPurchaseClick()
        {
            _creditCardPurchasePageObject.ButtonPurchaseClick();
        }

        public void WhenPopUpButtonEndTransactionClick()
        {
            _creditCardPurchasePageObject.PopUpButtonEndTransactionClick();
        }

        public void WhenPopUpButtonResumeTransactionClick()
        {
            _creditCardPurchasePageObject.PopUpButtonResumeTransactionClick();
        }

        public void WhenButtonYesClick()
        {
            _creditCardPurchasePageObject.PopUpButtonYesClick();
        }

        public void WhenEnterStreetAddressAndSelectFirstSuggestion(string addressText)
        {
            _creditCardPurchasePageObject.EnterStreetAddressAndSelectFirstSuggestion(addressText);
        }

        public void WhenUpdateZipCodeByText(string text)
        {
            _creditCardPurchasePageObject.SelectRadioButtonByText(text);
            _creditCardPurchasePageObject.ButtonFixZipCodeClick();
        }

        public void WhenSelectTicketSource(string source)
        {
            _creditCardPurchasePageObject.SelectTicketSourceSelectByText(source);
        }

        public void WhenEnterZipCode(string zipCode)
        {
            _creditCardPurchasePageObject.InputZipCodeEnter(zipCode);
        }

        public void WhenSelectTicketAmount(string amount)
        {
            _creditCardPurchasePageObject.SelectTicketAmountSelectByText(amount);
        }

        public void WhenEnterPhoneNumber(string phone)
        {
            _creditCardPurchasePageObject.InputPhoneNumberEnter(phone);
        }

        public void WhenEnterFirstName(string firstName)
        {
            _creditCardPurchasePageObject.InputFirstNameEnter(firstName);
        }

        public void WhenEnterLastName(string lastName)
        {
            _creditCardPurchasePageObject.InputLastNameEnter(lastName);
        }

        public void WhenEnterEmail(string email)
        {
            _creditCardPurchasePageObject.InputEmailEnter(email);
        }

        public void WhenButtonCCPurchaseClick()
        {
            _creditCardPurchasePageObject.ButtonCCPurchaseClick();
        }
        #endregion

        #region Then
        public void ThenCreditCardPurchaseButtonDisplayedAfterPolling(int pollingTimeoutMs = 300_000, int pollingIntervalMs = 10_000)
        {
            bool displaySuccess = PollingUtils.WaitUntil(
                () =>
                {
                    _driverActionsSteps.WhenRefreshPage(); 
                    return _creditCardPurchaseWidgetPageObject.ButtonPurchaseTicketDisplayed;
                },
                (isDisplayed) => isDisplayed,
                pollingTimeoutMs,
                pollingIntervalMs);
            displaySuccess.ShouldBeTrue($"Printing Page button failed to display. pollingTimeoutMs: {pollingTimeoutMs}, pollingIntervalMs: {pollingIntervalMs}");
        }

        public void ThenWebListOptionsShouldBe(string fieldName, List<string> expectedWebListValues)
        {
            var actualWebListValues = _creditCardPurchasePageObject.GetWebListOptions(fieldName);
            actualWebListValues.ShouldBe(expectedWebListValues, ignoreOrder: true);
        }

        public void ThenDisplayedValueShouldBe(string fieldName, string expectedValue)
        {
            string actualEmail = _creditCardPurchasePageObject.WebElementGetValue(fieldName);
            actualEmail.ShouldBe(expectedValue);
        }

        public void ThenSelectOptionsGetShouldBe(string fieldName, List<string> expectedWebListValues)
        {
            var actualWebListValues = _creditCardPurchasePageObject.SelectOptionsGet(fieldName);
            actualWebListValues.ShouldBe(expectedWebListValues, ignoreOrder: true);
        }
        #endregion
    }
}
