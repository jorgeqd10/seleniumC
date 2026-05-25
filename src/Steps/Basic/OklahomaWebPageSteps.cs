using Shouldly;
using UiTests.PageObjectModels;
using UiTests.PageObjectModels.Main;
using UiTests.Services;
using Xunit;
using Xunit.v3;

namespace UiTests.Steps.Basic
{
    public class OklahomaWebPageSteps : StepsBase
    {
        private readonly OklahomaWebPageObject _oklahomaWebPageObject;

        public OklahomaWebPageSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _oklahomaWebPageObject = new OklahomaWebPageObject(driverProvider, output);
        }

        #region When
        public void WhenEnterValidZipcode(string zipCode)
        {
            _oklahomaWebPageObject.InputZipCodeEnter(zipCode);
            if (_oklahomaWebPageObject.LabelZipAcceptedDisplayed)
            {
                _oklahomaWebPageObject.ButtonGetYourTicketsClick();
            }
        }

        public void WhenButtonNextClick()
        {
            _oklahomaWebPageObject.ButtonNextClick();
        }

        public void WhenPopulateContactInformation(
            string? firstName = null,
            string? lastName = null,
            string? streetAddress = null,
            string? phoneNumber = null,
            string? email = null)
            {
            if (firstName != null)
            {
                _oklahomaWebPageObject.InputFirstNameEnter(firstName);
            }

            if (lastName != null)
            {
                _oklahomaWebPageObject.InputLastNameEnter(lastName);
            }

            if (streetAddress != null)
            {
                _oklahomaWebPageObject.InputStreetAddressEnter(streetAddress);
            }

            if (phoneNumber != null)
            {
                _oklahomaWebPageObject.InputPhoneEnter(phoneNumber);
            }

            if (email != null)
            {
                _oklahomaWebPageObject.InputEmailEnter(email);
            }

            _oklahomaWebPageObject.ButtonGoToPaymentInformationClick();
        }

        public void WhenPopulateCreditCardInformation(
            string? cardNumber = null,
            string? cvv = null,
            string? expMonth = null,
            string? expYear = null)
            {
            if (cardNumber != null)
            {
                _oklahomaWebPageObject.InputCardNumberEnter(cardNumber);
            }

            if (cvv != null)
            {
                _oklahomaWebPageObject.InputCVVEnter(cvv);
            }

            if (expMonth != null)
            {
                _oklahomaWebPageObject.SelectExpMonthByText(expMonth);
            }

            if (expYear != null)
            {
                _oklahomaWebPageObject.SelectExpYearByText(expYear);
            }

            _oklahomaWebPageObject.CheckboxTermAgreementClick();
            _oklahomaWebPageObject.ButtonGet1TicketsClick();
        }

        public void WhenWaitForConfirmationLabel()
        {
            _oklahomaWebPageObject.WaitForConfirmationLabel();
        }
        #endregion

        #region Then
        #endregion
    }
}
