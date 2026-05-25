using System.ComponentModel;
using UiTests.Services;
using UiTests.Services.Models;
using UiTests.Steps;
using UiTests.Steps.Basic;
using UiTests.Tests.Setup;

namespace UiTests.Tests.Constituents.SearchAndFiltering
{
    public class RejectedCC : TestBase
    {
        public RejectedCC(
            ITestOutputHelper testOutputHelper,
            IUsersRegister usersRegister,
            IDriverProvider driverProvider)
            : base(testOutputHelper, driverProvider, usersRegister)
        {
        }

        [Fact]
        [Description("Task Creation/Replace Card for Rejected CC Purchases")]
        public void VerifyReplaceCardForRejectedCCPurchases()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchasePageSteps.WhenButtonCCPurchaseClick();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Mail",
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
                cardNumber: "4111            ",
                expirationMonth: "12",
                expirationYear: "2026");
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            TasksPageSteps.ThenButtonCreateATaskClick();
            CommonPageSteps.WhenClickCloseButton();
            CommonPageSteps.ThenPopupButtonCancelClick();
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.WhenStartFirstTask();
            ConstituentOverviewPageSteps.WhenButtonReplaceCardClick();
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                cardNumber: "4111111111111112",
                expirationMonth: "12",
                expirationYear: "2026");
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CreditCardPurchasePageSteps.WhenPopUpButtonResumeTransactionClick();
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                cardNumber: "4111111111111112",
                hasAdditionalDonation: true,
                donationAmount: "10425");
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CommonPageSteps.ThenPopupWarningMessageQuestionShouldBe("Credit Card was Declined");
            CommonPageSteps.ThenPopupWarningMessageDescriptionShouldBe("If the constituent has another card; click resume");
            CreditCardPurchasePageSteps.WhenPopUpButtonResumeTransactionClick();
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                cardNumber: "4111111111111111",
                hasAdditionalDonation: false);
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            CommonPageSteps.ThenPopupStatusTitleShouldBe("Credit Card Purchase");
            CommonPageSteps.ThenPopupStatusMessageShouldBe("Your Purchase Was Successful.");
        }

        [Fact]
        [Description("Replace Card for Rejected CC Purchases - Not Accepted CC on second attempt")]
        public void VerifyRejectedCreditCardSecondAttempt()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchasePageSteps.WhenButtonCCPurchaseClick();
            var constituent = Constituent.Create("Tennessee");
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                ticketSource: "Mail",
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
                cardNumber: "4111            ",
                expirationMonth: "12",
                expirationYear: "2026");
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            TasksPageSteps.ThenButtonCreateATaskClick();
            CommonPageSteps.WhenClickCloseButton();
            CommonPageSteps.ThenPopupButtonCancelClick();
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.WhenStartFirstTask();
            ConstituentOverviewPageSteps.WhenButtonReplaceCardClick();
            CreditCardPurchasePageSteps.WhenPopulateCreditCardPurchase(
                cardNumber: "4111111111111112",
                expirationMonth: "12",
                expirationYear: "2026");
            CreditCardPurchasePageSteps.WhenButtonPurchaseClick();
            TasksPageSteps.WhenPopulateTaskContact(
                comment: "credit card rejected");
            CreditCardPurchasePageSteps.WhenPopUpButtonEndTransactionClick();
            MainPageSteps.WhenWidgetConstituentExpand();
            //ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.ThenConstituentsTableAllDisplayedRecordsColumnContains("Purchase Status", "Declined");
        }
    }
}
