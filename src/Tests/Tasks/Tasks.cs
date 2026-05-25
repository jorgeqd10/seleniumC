using System.ComponentModel;
using UiTests.Services;
using UiTests.Services.Models;
using UiTests.Steps;
using UiTests.Steps.Basic;
using UiTests.Tests.Setup;

namespace UiTests.Tests.Constituents.SearchAndFiltering
{
    public class Tasks : TestBase
    {
        public Tasks(
            ITestOutputHelper testOutputHelper,
            IUsersRegister usersRegister,
            IDriverProvider driverProvider)
            : base(testOutputHelper, driverProvider, usersRegister)
        {
        }

        [Fact]
        [Description("Creating a task from Task widget, Verify option listed for no registered constituent and add an additional task")]
        public void CreateTasksFromHomepageWidgetAndAddTask()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            TasksPageSteps.WhenButtonCreateTasksClick();
            var expectedTaskTypes = new List<string>
            {
                "Select Task Type",
                "Event Info",
                "Call Back",
                "Other",
                "Escalation Needed",
            };
            CreditCardPurchasePageSteps.ThenWebListOptionsShouldBe("TaskType", expectedTaskTypes);
            TasksPageSteps.WhenPopulateTaskContact(
                phoneNumber: constituent.PhoneNumber,
                prefix: constituent.Prefix,
                firstName: constituent.FirstName,
                lastName: constituent.LastName,
                suffix: constituent.Suffix,
                typeTask: "Event Info",
                comment: "This is a test task.");
            TasksPageSteps.WhenButtonCreateTaskClick();
            TasksPageSteps.WhenButtonExpandTasksClick();
            TasksPageSteps.WhenViewTaskClick("Constituent Name", $"{constituent.LastName}, {constituent.FirstName}");
            ConstituentOverviewPageSteps.WhenStartFirstTask();
            ConstituentOverviewPageSteps.WhenEnterTaskComment("Task test");
            CommonPageSteps.WhenClickCloseButton();
            CommonPageSteps.ThenPopupWarningMessageQuestionShouldBe("Would you like to save your comment?");
            CommonPageSteps.ThenPopupWarningMessageDescriptionShouldBe("Your comment will be linked to this task.");
            ConstituentOverviewPageSteps.WhenPopupButtonDiscardCommentClick();
            ConstituentOverviewPageSteps.ThenTaskCommentIsEqualTo("");
            ConstituentOverviewPageSteps.WhenEnterTaskComment("Task test");
            CommonPageSteps.WhenClickCloseButton();
            ConstituentOverviewPageSteps.WhenPopupButtonSaveCommentClick();
            ConstituentOverviewPageSteps.ThenTaskCommentCreatedByIsEqualTo(UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenTaskCommentDateCreatedHasValidDateTimeFormat("MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenTaskCommentTimeHasValidDateTimeFormat("hh:mm:ss tt z");
            ConstituentOverviewPageSteps.ThenTaskPrintCommentIsEqualTo("Task test");
            ConstituentOverviewPageSteps.WhenCompleteFirstTask();
            ConstituentManagementCompositeSteps.WhenAddTask("Other", "Task Comment Automated test");
            ConstituentOverviewPageSteps.WhenStartFirstTask();
            ConstituentManagementCompositeSteps.WhenCommentFirstTask("Task Comment Automated test - Completed");
            ConstituentOverviewPageSteps.WhenCompleteFirstTask();
        }

        [Fact]
        [Description("Create a Task from a Declined Credit Cards Purchase then validate this task is present into Declined Credit Card filter")]
        public void VerifyDeclinedCreditCardOptionRetrievesCallBackType()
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
            TasksPageSteps.ThenEnterTaskComment("this is testing");
            TasksPageSteps.ThenButtonCreateATaskClick();
            CommonPageSteps.WhenClickCloseButton();
            CommonPageSteps.ThenPopupButtonCancelClick();
            TasksPageSteps.WhenButtonExpandTasksClick();
            TasksPageSteps.WhenTaskSearch("Declined Credit Cards", null);
            TasksPageSteps.ThenTasksTableRowsCountIsEqualTo(1);
            TasksPageSteps.ThenCallBackDisplayedonTableNew();
        }

        [Fact]
        [Description("Creating a task with phone number associated")]
        public void CreateTasksWithPhoneAssociated()
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            var cc = CreditCard.CreateValidVisa();
            var constituent = Constituent.Create("Tennessee");
            TasksPageSteps.WhenButtonCreateTasksClick();
            TasksPageSteps.WhenPopulateTaskContact(
                phoneNumber: "123-456-7890",
                prefix: constituent.Prefix,
                firstName: constituent.FirstName,
                lastName: constituent.LastName,
                suffix: constituent.Suffix,
                email: "test@test.com",
                address: constituent.StreetAddress,
                city: constituent.City,
                state: "Tennessee",
                zipCode: "38104",
                typeTask: "Event Info",
                comment: "This is a test task.");
            TasksPageSteps.WhenButtonCreateTaskClick();
            TasksPageSteps.WhenButtonCreateTasksClick();
            TasksPageSteps.WhenPopulateTaskContact(
                phoneNumber: "123-456-7890",
                existingConstituent: " " + constituent.FirstName + " " + constituent.LastName + " ");
            var expectedTaskTypes = new List<string>
            {
                "Select Task Type",
                "Event Info",
                "Call Back",
                "Other",
                "Spelling Correction",
                "Re-Print",
                "Needs Receipt",
                "Escalation Needed",
                "Ticket Inquire",
                "Email Correction",
            };
            CreditCardPurchasePageSteps.ThenWebListOptionsShouldBe("TaskType", expectedTaskTypes);
            TasksPageSteps.WhenConstituentIsSelectedDataAutoFilled(
                expectedFirstNameText: constituent.FirstName,
                expectedLastNameText: constituent.LastName,
                expectedEmailText: "test@test.com",
                expectedAddressText: constituent.StreetAddress,
                expectedCityText: constituent.City,
                expectedStateText: "Tennessee",
                expectedZipCodeText: "38104");
            TasksPageSteps.WhenPopulateTaskContact(
                typeTask: "Event Info",
                comment: "This is another test task.");
            TasksPageSteps.WhenButtonCreateTaskClick();
        }
    }
}
