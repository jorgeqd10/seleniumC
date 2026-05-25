using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Script;
using System.Buffers;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.PageObjectModels;
using UiTests.Services;
using UiTests.Services.Models;
using UiTests.Steps;
using UiTests.Steps.Basic;
using UiTests.Tests.Setup;
using Xunit.v3;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UiTests.Tests.Constituents.SearchAndFiltering
{
    public class CreditCardPurchase : TestBase
    {
        public CreditCardPurchase(
            ITestOutputHelper testOutputHelper,
            IUsersRegister usersRegister,
            IDriverProvider driverProvider)
            : base(testOutputHelper, driverProvider, usersRegister)
        {
        }

        [Fact]
        public void MailInCreditCardPurchaseWithAdditionalDonationAndDelete()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();

            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            TicketSourceCompositeSteps.WhenPauseAndUnpauseTicketSource("Mail", "Ticket Source(s) Updated", "Ticket source \"Mail\" updated");
            CommonPageSteps.WhenClickCloseButton();
            MainPageSteps.WhenReservationsWidgetAddReservation("Mail", "1");
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Success create Allocation");
            CommonPageSteps.WhenClosePopupStatus();
            MainPageSteps.WhenReservationsWidgetEditReservation("Mail", "2");
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Update Reservations.");
            CommonPageSteps.WhenClosePopupStatus();
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Mail",
                zipCode: "38125",
                ticketAmount: "3",
                phoneNumber: constituent.PhoneNumber,
                prefix: constituent.Prefix,
                firstName: constituent.FirstName,
                lastName: constituent.LastName,
                suffix: constituent.Suffix,
                email: constituent.Email);
            CreditCardPurchasePageSteps.WhenEnterStreetAddressAndSelectFirstSuggestion("862 Cooper Street Mem");
            CreditCardPurchasePageSteps.WhenUpdateZipCodeByText("38104");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                zipCode: "38126");
            CreditCardPurchasePageSteps.WhenUpdateZipCodeByText("38126");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                cardNumber: cc.CardNumber,
                expirationMonth: cc.ExpirationMonth,
                expirationYear: cc.ExpirationYear,
                hasAdditionalDonation: true,
                donationAmount: "10");
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Credit Card Purchase");
            CommonPageSteps.ThenPopupStatusMessageShouldBe("Your Purchase Was Successful.");
        }

        [Fact]
        public void PhoneBankCreditCardPurchase()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            var cc = CreditCard.CreateValidDiscover();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Phone Bank",
                zipCode: constituent.ZipCode,
                ticketAmount: "1",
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
                cardNumber: cc.CardNumber,
                expirationMonth: cc.ExpirationMonth,
                expirationYear: cc.ExpirationYear);
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Credit Card Purchase");
            CommonPageSteps.ThenPopupStatusMessageShouldBe("Your Purchase Was Successful.");
        }

        [Fact]
        public void CreditCardPurchaseValidateErrorMessages()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            CreditCardPurchasePageSteps.WhenSelectTicketSource("Phone Bank");
            CreditCardPurchasePageSteps.WhenEnterZipCode("1");
            CommonPageSteps.ThenErrorMessageShouldBeDisplayed("Must be exactly 5 characters");
            CreditCardPurchasePageSteps.WhenEnterZipCode("14254");
            CommonPageSteps.ThenErrorMessageShouldBeDisplayed("Location is not qualified");
            CreditCardPurchasePageSteps.WhenEnterZipCode("38104");
            CreditCardPurchasePageSteps.WhenSelectTicketAmount("1");
            CreditCardPurchasePageSteps.WhenEnterPhoneNumber("1");
            CommonPageSteps.ThenErrorMessageShouldBeDisplayed("Invalid phone number format");
            CreditCardPurchasePageSteps.WhenEnterPhoneNumber("4127894152");
            CreditCardPurchasePageSteps.WhenEnterFirstName("a");
            CommonPageSteps.ThenErrorMessageShouldBeDisplayed("Please enter a valid name");
            CreditCardPurchasePageSteps.WhenEnterFirstName("testing");
            CreditCardPurchasePageSteps.WhenEnterLastName("b");
            CommonPageSteps.ThenErrorMessageShouldBeDisplayed("Please enter a valid last name");
            CreditCardPurchasePageSteps.WhenEnterLastName("testing");
            CreditCardPurchasePageSteps.WhenEnterEmail("hello");
            CommonPageSteps.ThenErrorMessageShouldBeDisplayed("E-mail format: example@gmail.com");
            CreditCardPurchasePageSteps.WhenEnterEmail("hello@world.com");
        }

        [Fact]
        public void OpenHouseCreditCardPurchaseAndDelete()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            TicketSourceCompositeSteps.WhenPauseAndUnpauseTicketSource("Open House", "Ticket Source(s) Updated", "Ticket source \"Open House\" updated");
            CommonPageSteps.WhenClickCloseButton();
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Open House",
                zipCode: "38104",
                ticketAmount: "10",
                phoneNumber: constituent.PhoneNumber,
                prefix: constituent.Prefix,
                firstName: constituent.FirstName,
                lastName: constituent.LastName,
                suffix: constituent.Suffix,
                email: constituent.Email,
                streetAddress: "862 Cooper Street",
                city: "Memphis",
                state: "Tennessee",
                contactZipCode: "38104",
                cardNumber: cc.CardNumber,
                expirationMonth: cc.ExpirationMonth,
                expirationYear: cc.ExpirationYear);
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CommonPageSteps.ThenPopupWarningMessageQuestionShouldBe("Ticket Quantity Verification");
            CommonPageSteps.ThenPopupWarningMessageDescriptionShouldBe("I have you down for 10 tickets. Can you confirm?");
            CreditCardPurchasePageSteps.WhenButtonYesClick();
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Credit Card Purchase");
            CommonPageSteps.ThenPopupStatusMessageShouldBe("Your Purchase Was Successful.");
        }

        [Fact]
        public void PhoneBankCreditCardPurchaseAndDelete()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Phone",
                zipCode: constituent.ZipCode,
                ticketAmount: "10",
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
                cardNumber: cc.CardNumber,
                expirationMonth: cc.ExpirationMonth,
                expirationYear: cc.ExpirationYear);
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CommonPageSteps.ThenPopupWarningMessageQuestionShouldBe("Ticket Quantity Verification");
            CommonPageSteps.ThenPopupWarningMessageDescriptionShouldBe("I have you down for 10 tickets. Can you confirm?");
            CreditCardPurchasePageSteps.WhenButtonYesClick();
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Credit Card Purchase");
            CommonPageSteps.ThenPopupStatusMessageShouldBe("Your Purchase Was Successful.");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.WhenEditConstituent();
            ConstituentOverviewPageSteps.ThenTaskOpenIsEqualTo("1");
        }

        [Fact]
        public void RefundDeletionAuditDashboardDisplaysDeletedTickets()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Phone",
                zipCode: constituent.ZipCode,
                ticketAmount: "1",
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
                cardNumber: cc.CardNumber,
                expirationMonth: cc.ExpirationMonth,
                expirationYear: cc.ExpirationYear);
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Credit Card Purchase");
            CommonPageSteps.ThenPopupStatusMessageShouldBe("Your Purchase Was Successful.");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.ThenPurchaseOptionsMenuDisplayedAfterPolling();
            string deleteReason = RandomService.GenerateRandomString(10);
            ConstituentManagementCompositeSteps.WhenDeleteTicket(1, new List<string> { "1" }, deleteReason);
            CommonPageSteps.WhenCloseAllPopupStatus();
        }

        [Fact]
        public void AreYouSurepopUpEndTransactionValidationOnPurchaseUI()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Phone",
                zipCode: constituent.ZipCode,
                ticketAmount: "1",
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
                cardNumber: cc.CardNumber,
                expirationMonth: cc.ExpirationMonth,
                expirationYear: cc.ExpirationYear);
            CommonPageSteps.WhenClickCloseButton();
            CommonPageSteps.ThenPopupWarningMessageQuestionShouldBe("Are you sure you want to end this transaction?");
            CommonPageSteps.ThenPopupWarningMessageDescriptionShouldBe("The tickets will be released");
            CreditCardPurchasePageSteps.WhenPopUpButtonResumeTransactionClick();
            CommonPageSteps.WhenClickCloseButton();
            CreditCardPurchasePageSteps.WhenPopUpButtonEndTransactionClick();
        }

        [Fact]
        public void HomepageWidgetForCreditCardFlow()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchasePageSteps.ThenCreditCardPurchaseButtonDisplayedAfterPolling();
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            DriverActionsSteps.WhenBrowserBack();
            CreditCardPurchasePageSteps.ThenCreditCardPurchaseButtonDisplayedAfterPolling();
        }

        [Fact]
        public void GooglePredictiveTextValidationOnPurchaseUI()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Phone",
                zipCode: "38104",
                ticketAmount: "1",
                phoneNumber: constituent.PhoneNumber,
                prefix: constituent.Prefix,
                firstName: constituent.FirstName,
                lastName: constituent.LastName,
                suffix: constituent.Suffix,
                email: constituent.Email);
            CreditCardPurchasePageSteps.WhenEnterStreetAddressAndSelectFirstSuggestion("862 Cooper Street Memphis, TN");
            CreditCardPurchasePageSteps.ThenDisplayedValueShouldBe("City", "Memphis");
            CreditCardPurchasePageSteps.ThenDisplayedValueShouldBe("ContactZipCode", "38104");
            CreditCardPurchasePageSteps.ThenDisplayedValueShouldBe("State", "Tennessee");
        }

        [Fact]
        public void CreditCardPurchaseWith10TicketsAndDelete()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Mail",
                zipCode: constituent.ZipCode,
                ticketAmount: "10",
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
                cardNumber: cc.CardNumber,
                expirationMonth: cc.ExpirationMonth,
                expirationYear: cc.ExpirationYear);
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CommonPageSteps.ThenPopupWarningMessageQuestionShouldBe("Ticket Quantity Verification");
            CommonPageSteps.ThenPopupWarningMessageDescriptionShouldBe("I have you down for 10 tickets. Can you confirm?");
            CreditCardPurchasePageSteps.WhenButtonYesClick();
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Credit Card Purchase");
            CommonPageSteps.ThenPopupStatusMessageShouldBe("Your Purchase Was Successful.");
        }

        [Fact]
        public void CreditCardPurchaseWithPrefixSuffixMailer()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            var cc = CreditCard.CreateValidMaster();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Mail",
                zipCode: constituent.ZipCode,
                mailerType: "Initial Mail Letter",
                ticketAmount: "10",
                phoneNumber: constituent.PhoneNumber,
                prefix: "Miss.",
                firstName: constituent.FirstName,
                lastName: constituent.LastName,
                suffix: "Sr.",
                email: constituent.Email,
                streetAddress: constituent.StreetAddress,
                city: constituent.City,
                state: constituent.State,
                contactZipCode: constituent.ZipCode,
                cardNumber: cc.CardNumber,
                expirationMonth: cc.ExpirationMonth,
                expirationYear: cc.ExpirationYear);
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CommonPageSteps.ThenPopupWarningMessageQuestionShouldBe("Ticket Quantity Verification");
            CommonPageSteps.ThenPopupWarningMessageDescriptionShouldBe("I have you down for 10 tickets. Can you confirm?");
            CreditCardPurchasePageSteps.WhenButtonYesClick();
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Credit Card Purchase");
            CommonPageSteps.ThenPopupStatusMessageShouldBe("Your Purchase Was Successful.");
            CommonPageSteps.WhenClickCloseButton();
            CreditCardPurchasePageSteps.WhenPopUpButtonEndTransactionClick();
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.WhenEditConstituent();
            ConstituentOverviewPageSteps.ThenPrefixOptionIsEqualTo("Miss.");
            ConstituentOverviewPageSteps.ThenSuffixOptionIsEqualTo("Sr.");
        }

        [Fact]
        public void WebE2E()
        {
            DriverActionsSteps.WhenNavigateToWeb();
            OklahomaWebPageSteps.WhenEnterValidZipcode("73008");
            OklahomaWebPageSteps.WhenButtonNextClick();
            var constituent = Constituent.Create("Tennessee");
            OklahomaWebPageSteps.WhenPopulateContactInformation(
                firstName: constituent.FirstName,
                lastName: constituent.LastName,
                streetAddress: "WebAddress",
                phoneNumber: "9999999999",
                email: "email@test.com");
            OklahomaWebPageSteps.WhenPopulateCreditCardInformation(
                cardNumber: "4111111111111111",
                cvv: "111");
            OklahomaWebPageSteps.WhenWaitForConfirmationLabel();
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            ConstituentLookUpPageSteps.WhenConstituentSearch("First Name", constituent.FirstName);
        }

        [Fact]
        public void ContactInfoValidationOnPurchaseUI()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetCreditCardPurchasePurchaseTicketClick();
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Phone",
                zipCode: constituent.ZipCode,
                ticketAmount: "1",
                phoneNumber: "111-111-1111",
                firstName: "firstName",
                lastName: "lastName",
                suffix: constituent.Suffix,
                email: "mail@example.com",
                streetAddress: "862 Cooper Street",
                cardNumber: cc.CardNumber);
            CreditCardPurchasePageSteps.ThenDisplayedValueShouldBe("PhoneNumber", "111-111-1111");
            CreditCardPurchasePageSteps.ThenDisplayedValueShouldBe("FirstName", "firstName");
            CreditCardPurchasePageSteps.ThenDisplayedValueShouldBe("LastName", "lastName");
            CreditCardPurchasePageSteps.ThenDisplayedValueShouldBe("Email", "mail@example.com");
            var expectedPrefixes = new List<string>
            {
                "Select Prefix",
                "Mr.",
                "Mrs.",
                "Ms.",
                "Miss.",
                "Dr.",
                "Sr.",
                "Fr."
            };
            CreditCardPurchasePageSteps.ThenSelectOptionsGetShouldBe("Prefix", expectedPrefixes);
            var expectedSuffixes = new List<string>
            {
                "Select Suffix",
                "Sr.",
                "Jr.",
                "III",
                "IV",
                "Esq.",
            };
            CreditCardPurchasePageSteps.ThenSelectOptionsGetShouldBe("Suffix", expectedSuffixes);
            var expectedStates = new List<string>
            {
                "Select state",
                "Alabama",
                "Alaska",
                "American Samoa",
                "Arizona",
                "Arkansas",
                "Armed Forces Americas",
                "Armed Forces Europe",
                "Armed Forces Pacific",
                "California",
                "Colorado",
                "Connecticut",
                "Delaware",
                "Dist. of Columbia",
                "Florida",
                "Georgia",
                "Guam",
                "Hawaii",
                "Idaho",
                "Illinois",
                "Indiana",
                "Iowa",
                "Kansas",
                "Kentucky",
                "Louisiana",
                "Maine",
                "Maryland",
                "Massachusetts",
                "Michigan",
                "Minnesota",
                "Mississippi",
                "Missouri",
                "Montana",
                "Nebraska",
                "Nevada",
                "New Hampshire",
                "New Jersey",
                "New Mexico",
                "New York",
                "North Carolina",
                "North Dakota",
                "Northern Mariana Islands",
                "Ohio",
                "Oklahoma",
                "Oregon",
                "Pennsylvania",
                "Puerto Rico",
                "Rhode Island",
                "South Carolina",
                "South Dakota",
                "Tennessee",
                "Texas",
                "Utah",
                "Vermont",
                "Virgin Islands",
                "Virginia",
                "Washington",
                "West Virginia",
                "Wisconsin",
                "Wyoming",
            };
            CreditCardPurchasePageSteps.ThenSelectOptionsGetShouldBe("State", expectedStates);
        }
    }
}
