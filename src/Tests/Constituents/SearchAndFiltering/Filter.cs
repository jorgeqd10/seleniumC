using UiTests.Services;
using UiTests.Tests.Setup;

namespace UiTests.Tests.Constituents.SearchAndFiltering
{
    [Trait("Category", "FilterTests")]
    public class Filter : TestBase
    {
        public Filter(
            ITestOutputHelper testOutputHelper,
            IUsersRegister usersRegister,
            IDriverProvider driverProvider)
            : base(testOutputHelper, driverProvider, usersRegister)
        {
        }

        [Trait("ExistingDataDependency", "true")]
        [Fact]
        public void Status()
        {
            DriverActionsSteps.WhenNavigateToPreCreatedRaffle("Filter");
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenButtonFiltersClick();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("16", "16");

            ConstituentLookUpPageSteps.WhenFilterStatusSet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("Processed", false),
            });
            ConstituentLookUpPageSteps.WhenApplyFilters();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("2", "16");
            ConstituentLookUpPageSteps.ThenConstituentsTableDisplayed(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableContainsRecords(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableRecordColumnIsEqualTo(1, "Purchase Status", "Declined");
            ConstituentLookUpPageSteps.ThenConstituentsTableRecordColumnIsEqualTo(2, "Purchase Status", "Deleted");

            ConstituentLookUpPageSteps.WhenFilterStatusSet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("Declined", false),
            });
            ConstituentLookUpPageSteps.WhenApplyFilters();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("1", "16");
            ConstituentLookUpPageSteps.ThenConstituentsTableDisplayed(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableContainsRecords(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableRecordColumnIsEqualTo(1, "Purchase Status", "Deleted");
        }

        [Trait("ExistingDataDependency", "true")]
        [Fact]
        public void TicketSource()
        {
            DriverActionsSteps.WhenNavigateToPreCreatedRaffle("Filter");
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenButtonFiltersClick();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("16", "16");

            ConstituentLookUpPageSteps.WhenFilterTicketSourceSet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("Phone", false),
            });
            ConstituentLookUpPageSteps.WhenApplyFilters();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("11", "16");
            ConstituentLookUpPageSteps.ThenConstituentsTableDisplayed(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableContainsRecords(true);

            for (int i = 1; i <= 11; i++)
            {
                ConstituentLookUpPageSteps.ThenConstituentsTableRecordColumnIsEqualToOneOf(i, "Ticket Source", new List<string>()
                {
                    "Mail",
                    "Open House",
                });
            }

            ConstituentLookUpPageSteps.WhenFilterTicketSourceSet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("Open House", false),
            });
            ConstituentLookUpPageSteps.WhenApplyFilters();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("9", "16");
            ConstituentLookUpPageSteps.ThenConstituentsTableDisplayed(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableContainsRecords(true);

            for (int i = 1; i <= 9; i++)
            {
                ConstituentLookUpPageSteps.ThenConstituentsTableRecordColumnIsEqualTo(i, "Ticket Source", "Mail");
            }
        }

        [Trait("ExistingDataDependency", "true")]
        [Fact]
        public void PaymentMethod()
        {
            DriverActionsSteps.WhenNavigateToPreCreatedRaffle("Filter");
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenButtonFiltersClick();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("16", "16");

            ConstituentLookUpPageSteps.WhenFilterPaymentMethodSet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("Cash", false),
            });
            ConstituentLookUpPageSteps.WhenApplyFilters();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("15", "16");
            ConstituentLookUpPageSteps.ThenConstituentsTableDisplayed(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableContainsRecords(true);

            for (int i = 1; i <= 15; i++)
            {
                ConstituentLookUpPageSteps.ThenConstituentsTableRecordColumnIsEqualTo(i, "Payment Method", "Credit Card");
            }
        }

        [Trait("ExistingDataDependency", "true")]
        [Fact]
        public void PrizeEligibility()
        {
            DriverActionsSteps.WhenNavigateToPreCreatedRaffle("Filter");
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenButtonFiltersClick();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("16", "16");

            ConstituentLookUpPageSteps.WhenFilterPrizeEligibilitySet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("Dream Home", false),
            });

            ConstituentLookUpPageSteps.WhenApplyFilters();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("3", "16");
            ConstituentLookUpPageSteps.ThenConstituentsTableDisplayed(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableContainsRecords(true);

            for (int i = 1; i <= 3; i++)
            {
                // Checking last name because eligible prize is not displayed in the table
                ConstituentLookUpPageSteps.ThenConstituentsTableRecordColumnIsEqualTo(i, "Last Name", "Testologo");
            }
        }

        [Trait("ExistingDataDependency", "true")]
        [Fact]
        public void PurchaseDate()
        {
            DriverActionsSteps.WhenNavigateToPreCreatedRaffle("Filter");
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenButtonFiltersClick();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("16", "16");

            ConstituentLookUpPageSteps.WhenFilterPurchaseDateSet("10/06/2025");
            ConstituentLookUpPageSteps.WhenApplyFilters();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("1", "16");
            ConstituentLookUpPageSteps.ThenConstituentsTableDisplayed(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableContainsRecords(true);
            ConstituentLookUpPageSteps.ThenConstituentsTableRecordColumnIsEqualTo(1, "Purchase Date", "10/06/2025");
        }

        [Trait("ExistingDataDependency", "true")]
        [Fact]
        public void MultipleFiltersAndClearFilter()
        {
            DriverActionsSteps.WhenNavigateToPreCreatedRaffle("Filter");
            OktaLoginSteps.WhenLogin("RaffleEngineer");
            MainPageSteps.WhenWidgetConstituentExpand();
            ConstituentLookUpPageSteps.WhenButtonFiltersClick();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("16", "16");


            ConstituentLookUpPageSteps.WhenFilterStatusSet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("All", false),
                new Tuple<string, bool>("Processed", true),
            });

            ConstituentLookUpPageSteps.WhenFilterTicketSourceSet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("All", false),
                new Tuple<string, bool>("Mail", true),
            });

            ConstituentLookUpPageSteps.WhenFilterPaymentMethodSet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("All", false),
                new Tuple<string, bool>("Credit Card", true),
            });

            ConstituentLookUpPageSteps.WhenFilterPrizeEligibilitySet(new List<Tuple<string, bool>>()
            {
                new Tuple<string, bool>("All", false),
                new Tuple<string, bool>("Tickets on Sale", true),
            });

            ConstituentLookUpPageSteps.WhenApplyFilters();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("2", "16");
            ConstituentLookUpPageSteps.WhenClearFilters();
            ConstituentLookUpPageSteps.ThenTextDisplayedExists("16", "16");
        }
    }
}
