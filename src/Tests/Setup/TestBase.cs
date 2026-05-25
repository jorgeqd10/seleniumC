using UiTests.Services;
using UiTests.Services.Api.Raffle;
using UiTests.Steps;
using UiTests.Steps.Basic;
using UiTests.Steps.Composite;

namespace UiTests.Tests.Setup
{
    public abstract class TestBase : IDisposable
    {
        private readonly IDriverProvider _driverProvider;

        public TestBase(ITestOutputHelper output, IDriverProvider driverProvider, IUsersRegister usersRegister)
        {
            _driverProvider = driverProvider;
            _driverProvider.AddDriver("Basic", "ChromeDriver");
            _driverProvider.SetActiveDriver("Basic");

            Output = output;
            UsersRegister = usersRegister;

            DriverActionsSteps = new DriverActionsSteps(driverProvider, output);
            DriverManagementSteps = new DriverManagementSteps(driverProvider, output);
            OktaLoginSteps = new OktaLoginSteps(driverProvider, output, usersRegister);

            CommonPageSteps = new CommonPageSteps(driverProvider, output);
            RaffleCreateSteps = new RaffleCreateSteps(new InventoriesApi(), driverProvider, output);
            MainPageSteps = new MainPageSteps(driverProvider, output);
            ConstituentLookUpPageSteps = new ConstituentLookUpPageSteps(driverProvider, output);
            CreditCardPurchaseCompositeSteps = new CreditCardPurchaseCompositeSteps(driverProvider, output);
            ConstituentManagementCompositeSteps = new ConstituentManagementCompositeSteps(driverProvider, output);
            ConstituentOverviewPageSteps = new ConstituentOverviewPageSteps(driverProvider, output);
            PrintingCompositeSteps = new PrintingCompositeSteps(driverProvider, output);
            CreditCardPurchasePageSteps = new CreditCardPurchasePageSteps(driverProvider, output);
            TicketSourceCompositeSteps = new TicketSourceCompositeSteps(driverProvider, output);
            OklahomaWebPageSteps = new OklahomaWebPageSteps(driverProvider, output);
            TasksPageSteps = new TasksPageSteps(driverProvider, output);
        }

        protected ITestOutputHelper Output { get; init; }
        protected IUsersRegister UsersRegister { get; init; }
        protected DriverActionsSteps DriverActionsSteps { get; init; }
        protected DriverManagementSteps DriverManagementSteps { get; init; }
        protected OktaLoginSteps OktaLoginSteps { get; init; }

        protected CommonPageSteps CommonPageSteps { get; init; }
        protected RaffleCreateSteps RaffleCreateSteps { get; init; }
        protected MainPageSteps MainPageSteps { get; init; }
        protected ConstituentLookUpPageSteps ConstituentLookUpPageSteps { get; init; }
        protected CreditCardPurchaseCompositeSteps CreditCardPurchaseCompositeSteps { get; init; }
        protected ConstituentManagementCompositeSteps ConstituentManagementCompositeSteps { get; init; }
        protected ConstituentOverviewPageSteps ConstituentOverviewPageSteps { get; init; }
        protected PrintingCompositeSteps PrintingCompositeSteps { get; init; }
        protected CreditCardPurchasePageSteps CreditCardPurchasePageSteps { get; init; }
        protected TicketSourceCompositeSteps TicketSourceCompositeSteps { get; init; }
        protected OklahomaWebPageSteps OklahomaWebPageSteps { get; init; }
        protected TasksPageSteps TasksPageSteps { get; init; }

        public void Dispose()
        {
            _driverProvider.Dispose();
        }
    }
}
