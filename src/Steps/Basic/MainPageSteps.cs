using Shouldly;
using UiTests.PageObjectModels.Main;
using UiTests.PageObjectModels.Main.Widgets;
using UiTests.Services;
using Xunit;

namespace UiTests.Steps.Basic
{
    public class MainPageSteps : StepsBase
    {
        private readonly CreditCardPurchaseWidgetPageObject _creditCardPurchaseWidgetPageObject;
        private readonly PrintingOverviewWidgetPageObject _printingOverviewWidgetPageObject;
        private readonly ConstituentLookUpWidgetPageObject _constituentLookUpWidgetPageObject;
        private readonly ActiveReservationsWidgetPageObject _activeReservationsWidgetPageObject;
        private readonly RaffleHeaderWidgetPageObject _raffleHeaderWidgetPageObject;

        public MainPageSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _creditCardPurchaseWidgetPageObject = new CreditCardPurchaseWidgetPageObject(driverProvider, output);
            _printingOverviewWidgetPageObject = new PrintingOverviewWidgetPageObject(driverProvider, output);
            _constituentLookUpWidgetPageObject = new ConstituentLookUpWidgetPageObject(driverProvider, output);
            _activeReservationsWidgetPageObject = new ActiveReservationsWidgetPageObject(driverProvider, output);
            _raffleHeaderWidgetPageObject = new RaffleHeaderWidgetPageObject(driverProvider, output);
        }

        #region Given
        #endregion

        #region When
        public void WhenWidgetCreditCardPurchasePurchaseTicketClick()
        {
            _creditCardPurchaseWidgetPageObject.ButtonPurchaseTicketClick();
        }

        public void WhenWidgetPrintingOverviewExpand()
        {
            _printingOverviewWidgetPageObject.ButtonPrintingPageClick();
        }

        public void WhenWidgetConstituentSearch(string searchBy, string searchText)
        {
            _constituentLookUpWidgetPageObject.SelectSearchBySelectByText(searchBy);
            _constituentLookUpWidgetPageObject.InputTextSearchEnter(searchText);
            _constituentLookUpWidgetPageObject.ButtonSearchClick();
        }

        public void WhenWidgetConstituentsSetSelectSearchByTo(string searchBy)
        {
            _constituentLookUpWidgetPageObject.SelectSearchBySelectByText(searchBy);
        }

        public void WhenWidgetConstituentsClearAndSendCharactersToSearchInput(string searchText)
        {
            _constituentLookUpWidgetPageObject.InputTextSearchEnter(searchText);
        }

        public void WhenWidgetConstituentExpand()
        {
            _constituentLookUpWidgetPageObject.ButtonExpandClick();
        }

        public void WhenWidgetReservationsAddClickButton()
        {
            _activeReservationsWidgetPageObject.ButtonAddClick();
        }

        public void WhenWidgetReservationsSelectTicketSource(string searchBy)
        {
            _activeReservationsWidgetPageObject.SelectTicketSourceSelectByText(searchBy);
        }

        public void WhenWidgetReservationsEnterQuantity(string quantity)
        {
            _activeReservationsWidgetPageObject.InputQuantityEnter(quantity);
        }

        public void WhenWidgetReservationsSaveClickButton()
        {
            _activeReservationsWidgetPageObject.ButtonSaveClick();
        }

        public void WhenWidgetReservationsEditClickButton(string sourceReservation)
        {
            _activeReservationsWidgetPageObject.ButtonEditReservationClick(sourceReservation);
        }

        public void WhenWidgetReservationsDeleteClickButton(string sourceReservation)
        {
            _activeReservationsWidgetPageObject.ButtonDeleteReservationClick(sourceReservation);
        }

        public void WhenReservationsWidgetAddReservation(string ticketSource, string quantity)
        {
            if (_activeReservationsWidgetPageObject.ButtonAddDisplayed)
            {
                _activeReservationsWidgetPageObject.ButtonAddClick();
            }

            _activeReservationsWidgetPageObject.SelectTicketSourceSelectByText(ticketSource);
            _activeReservationsWidgetPageObject.InputQuantityEnter(quantity);
            _activeReservationsWidgetPageObject.ButtonSaveClick();
        }

        public void WhenReservationsWidgetEditReservation(string sourceReservation, string reserved)
        {
            _activeReservationsWidgetPageObject.ButtonEditReservationClick(sourceReservation);
            _activeReservationsWidgetPageObject.InputReservedEnter(reserved);
            _activeReservationsWidgetPageObject.ButtonSaveClick();
        }

        public void WhenWidgetRaffleHeaderButtonOverviewMenuClick()
        {
            _raffleHeaderWidgetPageObject.ButtonOverviewMenuClick();
        }

        public void WhenWidgetRaffleHeaderButtonPauseTicketSourcesClick()
        {
            _raffleHeaderWidgetPageObject.ButtonPauseTicketSourcesClick();
        }
        #endregion

        #region Then
        public void ThenWidgetConstituentsSearchInputIsEqualTo(string expectedValue)
        {
            _constituentLookUpWidgetPageObject.InputTextSearchGetValue().ShouldBe(expectedValue);
        }
        #endregion
    }
}
