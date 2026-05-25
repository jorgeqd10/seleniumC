using System.ComponentModel;
using UiTests.Services;
using UiTests.Services.Models;
using UiTests.Steps.Basic;
using UiTests.Tests.Setup;

namespace UiTests.Tests.Constituents.ConstituentOverview
{
    public class History : TestBase
    {
        public History(
            ITestOutputHelper testOutputHelper,
            IUsersRegister usersRegister,
            IDriverProvider driverProvider)
            : base(testOutputHelper, driverProvider, usersRegister)
        {
        }

        [Fact]
        [Description("Completing a task should be recorded on the Constituent Overview History section")]
        public void CompletingTask()
        {
            Constituent constituent = Constituent.Create("Tennessee");
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchaseCompositeSteps.WhenMakePhonePurchase("1", constituent, CreditCard.CreateValidVisa());
            MainPageSteps.WhenWidgetConstituentSearch("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentManagementCompositeSteps.WhenAddTask("Other", "Task Comment Automated test");
            ConstituentOverviewPageSteps.WhenStartFirstTask();
            ConstituentManagementCompositeSteps.WhenCommentFirstTask("Task Comment Automated test - Completed");
            ConstituentOverviewPageSteps.WhenCompleteFirstTask();
            ConstituentOverviewPageSteps.WhenExpandHistory();
            ConstituentOverviewPageSteps.ThenHistoryTypeOfTaskIsEqualTo("Other");
            ConstituentOverviewPageSteps.ThenHistoryTaskDateCreatedHasValidDateTimeFormat("MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenHistoryTaskCreatedByIsEqualTo(UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenHistoryTaskDescriptionIsEqualTo("Task Comment Automated test");
            ConstituentOverviewPageSteps.ThenHistoryTaskDateCompletedHasValidDateTimeFormat("M/d/yyyy");
            ConstituentOverviewPageSteps.ThenHistoryTaskCompletedByIsEqualTo(UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenHistoryTaskCommentByIsEqualTo(UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenHistoryTaskCommentDateHasValidDateTimeFormat("MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenHistoryTaskCommentTimeHasValidDateTimeFormat("hh:mm:ss tt z");
            ConstituentOverviewPageSteps.ThenHistoryTaskCommentTextIsEqualTo("Task Comment Automated test - Completed");
        }

        [Fact]
        [Description("Constituent Overview History section should show who and when created profile")]
        public void CreateProfileInfomration()
        {
            Constituent constituent = Constituent.Create("Tennessee");
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchaseCompositeSteps.WhenMakePhonePurchase("1", constituent, CreditCard.CreateValidVisa());
            MainPageSteps.WhenWidgetConstituentSearch("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.WhenExpandHistory();
            ConstituentOverviewPageSteps.ThenTextHistoryCreatedByIsEqualTo(UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenTextHistoryCreatedDateHasValidDateTimeFormat("MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenTextHistoryCreatedTimeHasValidDateTimeFormat("hh:mm tt z");
        }

        [Theory]
        [InlineData("Hopper")]
        [InlineData("Mail")]
        [InlineData("File")]
        [Description("Generating the Ticket and marking it as printed will show a record of this action in the Constituent Overview History section")]
        public void Printing(string tab)
        {
            Constituent constituent = Constituent.Create("Tennessee");
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchaseCompositeSteps.WhenMakePhonePurchase("1", constituent, CreditCard.CreateValidVisa());
            MainPageSteps.WhenWidgetConstituentSearch("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.ThenPurchaseOptionsMenuDisplayedAfterPolling();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            PrintingCompositeSteps.WhenGeneratePdfAndPrintFile(tab);
            MainPageSteps.WhenWidgetConstituentSearch("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.WhenExpandHistory();
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDescriptionIsEqualTo(1, "Printed", 1, $"Printed: {tab}");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordCreatorIsEqualTo(1, "Printed", 1, UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDateHasValidDateTimeFormat(1, "Printed", 1, "MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordTimeHasValidDateTimeFormat(1, "Printed", 1, "hh:mm tt z");
        }

        [Fact]
        [Description("Generating the Ticket Hopper, Mail and File and marking them as printed will " +
            "show a record of this actiosn in the Constituent Overview History section, each with the corresponding User, Date and Time")]
        public void PrintingHopperMailAndFileAtDifferentTimesForTheSameTicket()
        {
            Constituent constituent = Constituent.Create("Tennessee");
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchaseCompositeSteps.WhenMakePhonePurchase("1", constituent, CreditCard.CreateValidVisa());
            MainPageSteps.WhenWidgetConstituentSearch("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.ThenPurchaseOptionsMenuDisplayedAfterPolling();

            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);

            PrintingCompositeSteps.WhenGeneratePdfAndPrintFile("Hopper");
            Thread.Sleep(70_000);

            PrintingCompositeSteps.WhenGeneratePdfAndPrintFile("Mail");
            Thread.Sleep(70_000);

            PrintingCompositeSteps.WhenGeneratePdfAndPrintFile("File");

            MainPageSteps.WhenWidgetConstituentSearch("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.WhenExpandHistory();

            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDescriptionIsEqualTo(1, "Printed", 3, $"Printed: Hopper");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordCreatorIsEqualTo(1, "Printed", 3, UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDateHasValidDateTimeFormat(1, "Printed", 3, "MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordTimeHasValidDateTimeFormat(1, "Printed", 3, "hh:mm tt z");

            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDescriptionIsEqualTo(1, "Printed", 2, $"Printed: Mail");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordCreatorIsEqualTo(1, "Printed", 2, UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDateHasValidDateTimeFormat(1, "Printed", 2, "MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordTimeHasValidDateTimeFormat(1, "Printed", 2, "hh:mm tt z");

            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDescriptionIsEqualTo(1, "Printed", 1, $"Printed: File");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordCreatorIsEqualTo(1, "Printed", 1, UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDateHasValidDateTimeFormat(1, "Printed", 1, "MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordTimeHasValidDateTimeFormat(1, "Printed", 1, "hh:mm tt z");

            ConstituentOverviewPageSteps.ThenHistoryTicketRecordsTimesAreDifferentAndInCorrectOrder();
        }

        [Fact]
        [Description("Constituent Overview section should display a record for a ticket purchase")]
        public void TicketPurchase()
        {
            Constituent constituent = Constituent.Create("Tennessee");
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchaseCompositeSteps.WhenMakePhonePurchase("1", constituent, CreditCard.CreateValidVisa());
            MainPageSteps.WhenWidgetConstituentSearch("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.ThenPurchaseOptionsMenuDisplayedAfterPolling();
            ConstituentOverviewPageSteps.WhenExpandHistory();
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordCreatorIsEqualTo(1, "Creation", 1, "Raffle System");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDateHasValidDateTimeFormat(1, "Creation", 1, "MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordTimeHasValidDateTimeFormat(1, "Creation", 1, "hh:mm tt z");
        }

        [Fact]
        [Description("Constituent Overview History section should show a record when a ticket is deleted")]
        public void TicketDelete()
        {
            Constituent constituent = Constituent.Create("Tennessee");
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchaseCompositeSteps.WhenMakePhonePurchase("1", constituent, CreditCard.CreateValidVisa());
            MainPageSteps.WhenWidgetConstituentSearch("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            ConstituentOverviewPageSteps.ThenPurchaseOptionsMenuDisplayedAfterPolling();

            string deleteReason = RandomService.GenerateRandomString(10);
            ConstituentManagementCompositeSteps.WhenDeleteTicket(1, new List<string> { "1" }, deleteReason);
            CommonPageSteps.WhenCloseAllPopupStatus();

            ConstituentOverviewPageSteps.WhenExpandHistory();
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDescriptionIsEqualTo(1, "Deleted", 1, deleteReason);
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordCreatorIsEqualTo(1, "Deleted", 1, UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordDateHasValidDateTimeFormat(1, "Deleted", 1, "MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenHistoryTicketRecordTimeHasValidDateTimeFormat(1, "Deleted", 1, "hh:mm tt z");
        }

        [Fact]
        [Description("Constituent Overview History section should show who and when updated profile")]
        public void UpdateProfileInformation()
        {
            Constituent constituent = Constituent.Create("Tennessee");
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            CreditCardPurchaseCompositeSteps.WhenMakePhonePurchase("1", constituent, CreditCard.CreateValidVisa());
            MainPageSteps.WhenWidgetConstituentSearch("First Name", constituent.FirstName);
            ConstituentLookUpPageSteps.WhenViewConstituent("First Name", constituent.FirstName);
            string newFirstName = RandomService.GenerateRandomString(10);
            ConstituentManagementCompositeSteps.WhenEditConstituent(firstName: newFirstName);

            ConstituentOverviewPageSteps.WhenExpandHistory();
            ConstituentOverviewPageSteps.ThenTextHistoryLastChangedByIsEqualTo(UsersRegister.GetLogin("RaffleEngineer"));
            ConstituentOverviewPageSteps.ThenTextHistoryLastChangedDateHasValidDateTimeFormat("MMMM d, yyyy");
            ConstituentOverviewPageSteps.ThenTextHistoryLastChangedTimeHasValidDateTimeFormat("hh:mm tt z");
        }
    }
}
