using UiTests.Services;
using UiTests.Tests.Setup;

namespace UiTests.Tests.Constituents.SearchAndFiltering
{
    public class ConstituentLookUppageSearch : TestBase
    {
        public ConstituentLookUppageSearch(
            ITestOutputHelper testOutputHelper,
            IUsersRegister usersRegister,
            IDriverProvider driverProvider)
            : base(testOutputHelper, driverProvider, usersRegister)
        {
        }

        [Trait("ExistingDataDependency", "true")]
        [Theory]
        [InlineData("First Name", "Fnametoprowtest", new string[] { "Fnametoprowtest", "Lnametoprowtest", "", "1", "111-111-9001", "Credit Card", "Phone", "01/26/2026", "Processed" })]
        [InlineData("First Name", "Fnametoprow", new string[] { "Fnametoprowtest", "Lnametoprowtest", "", "1", "111-111-9001", "Credit Card", "Phone", "01/26/2026", "Processed" })]
        [InlineData("Last Name", "Lnametoprowtest", new string[] { "Fnametoprowtest", "Lnametoprowtest", "", "1", "111-111-9001", "Credit Card", "Phone", "01/26/2026", "Processed" })]
        [InlineData("Last Name", "Lnametoprow", new string[] { "Fnametoprowtest", "Lnametoprowtest", "", "1", "111-111-9001", "Credit Card", "Phone", "01/26/2026", "Processed" })]
        [InlineData("All", "Fnametoprowtest Lnametoprowtest", new string[] { "Fnametoprowtest", "Lnametoprowtest", "", "1", "111-111-9001", "Credit Card", "Phone", "01/26/2026", "Processed" })]
        [InlineData("All", "Fnametoprow", new string[] { "Fnametoprowtest", "Lnametoprowtest", "", "1", "111-111-9001", "Credit Card", "Phone", "01/26/2026", "Processed" })]
        [InlineData("All", "111-111-9001", new string[] { "Fnametoprowtest", "Lnametoprowtest", "", "1", "111-111-9001", "Credit Card", "Phone", "01/26/2026", "Processed" })]
        [InlineData("All", "111-9001", new string[] { "Fnametoprowtest", "Lnametoprowtest", "", "1", "111-111-9001", "Credit Card", "Phone", "01/26/2026", "Processed" })]
        public void TableVisibleSingleResult(string searchBy, string searchValue, string[] constituentRowData)
        {
            DriverActionsSteps.WhenNavigateToPreCreatedRaffle("Search");
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenConstituentSearch(searchBy, searchValue);
            ConstituentLookUpPageSteps.ThenConstituentsTableRowsCountIsEqualTo(1);
            ConstituentLookUpPageSteps.ThenConstituentsTableRowDataIsEqualTo(1, constituentRowData.ToList());
        }

        [Trait("ExistingDataDependency", "true")]
        [Theory]
        [InlineData("Payment Method", "Cash", "Payment Method", "Cash", true)]
        [InlineData("Payment Method", "Credit", "Payment Method", "", false)]
        [InlineData("Ticket Source", "Ticket Outlet", "Ticket Source", "Ticket Outlet", true)]
        [InlineData("Ticket Source", "Ticket", "Ticket Source", "", false)]
        [InlineData("Phone Number", "111-111-9111", "Phone Number", "111-111-9111", true)]
        [InlineData("Phone Number", "111-111-9", "Phone Number", "111-111-9", true)]
        [InlineData("Purchase Date", "09/08/2025", "Purchase Date", "09/08/2025", true)]
        [InlineData("Purchase Date", "09/08/2", "Purchase Date", "", false)]
        [InlineData("Status", "Declined", "Purchase Status", "Declined", true)]
        [InlineData("Status", "Decl", "Purchase Status", "", false)]
        public void TableVisibleMultipleResults(string searchBy, string searchValue, string columnName, string expectedColumnValue, bool recordsReturned)
        {
            DriverActionsSteps.WhenNavigateToPreCreatedRaffle("Search");
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenConstituentSearch(searchBy, searchValue);
            ConstituentLookUpPageSteps.ThenConstituentsTableDisplayed(recordsReturned);

            if (recordsReturned)
            {
                ConstituentLookUpPageSteps.ThenConstituentsTableContainsRecords(recordsReturned);
                ConstituentLookUpPageSteps.ThenConstituentsTableAllDisplayedRecordsColumnContains(columnName, expectedColumnValue);
            }
        }

        [Trait("ExistingDataDependency", "true")]
        [Theory]
        [InlineData("Donation Amount", "1", "Last Name", "lastnametry")]
        [InlineData("Ticket Number", "4065", "Last Name", "Lnametoprowtest")]
        [InlineData("Receipt Number", "NCQ6FC", "Last Name", "Lnametoprowtest")]
        [InlineData("Email", "test.email@test.com", "Last Name", "Lnametoprowtest")]
        public void NotVisibleInTable(string searchBy, string searchValue, string columnName, string columnValue)
        {
            DriverActionsSteps.WhenNavigateToPreCreatedRaffle("Search");
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenConstituentSearch(searchBy, searchValue);
            ConstituentLookUpPageSteps.ThenConstituentsTableDisplayed(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableContainsRecordWithColumnValue(columnName, columnValue);
        }

        [Theory]
        [InlineData("First Name")]
        [InlineData("Last Name")]
        public void SearchByConstraintNoNumericalCharactersAllowed(string searchBy)
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenSetSelectSearchByTo(searchBy);
            ConstituentLookUpPageSteps.WhenClearAndSendCharactersToSearchInput("test");
            ConstituentLookUpPageSteps.ThenSearchInputIsEqualTo("test");
            ConstituentLookUpPageSteps.WhenClearAndSendCharactersToSearchInput("1234567890");
            ConstituentLookUpPageSteps.ThenSearchInputIsEqualTo("");
        }

        [Theory]
        [InlineData("First Name")]
        [InlineData("Last Name")]
        public void SearchByConstraintMaxInputLength(string searchBy)
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenSetSelectSearchByTo(searchBy);
            ConstituentLookUpPageSteps.WhenClearAndSendCharactersToSearchInput("test");
            ConstituentLookUpPageSteps.ThenSearchInputIsEqualTo("test");
            ConstituentLookUpPageSteps.WhenClearAndSendCharactersToSearchInput("aaaaaaaaaaaaaaaaaaaaaaaaaa");
            ConstituentLookUpPageSteps.ThenSearchInputIsEqualTo("aaaaaaaaaaaaaaaaaaaaaaaaaa");
            ConstituentLookUpPageSteps.WhenClearAndSendCharactersToSearchInput("aaaaaaaaaaaaaaaaaaaaaaaaaab");
            ConstituentLookUpPageSteps.ThenSearchInputIsEqualTo("aaaaaaaaaaaaaaaaaaaaaaaaaa");
        }

        [Theory]
        [InlineData("Donation Amount")]
        public void SearchByConstraintNoLettersAllowed(string searchBy)
        {
            Guid eventFeatureId = RaffleCreateSteps.WhenCreateActiveRaffle();
            DriverActionsSteps.WhenNavigateToRaffleWithId(eventFeatureId);
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenSetSelectSearchByTo(searchBy);
            ConstituentLookUpPageSteps.WhenClearAndSendCharactersToSearchInput("1234567890");
            ConstituentLookUpPageSteps.ThenSearchInputIsEqualTo("1234567890");
            ConstituentLookUpPageSteps.WhenClearAndSendCharactersToSearchInput("test");
            ConstituentLookUpPageSteps.ThenSearchInputIsEqualTo("");
        }
    }
}
