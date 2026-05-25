using UiTests.Services;
using UiTests.Steps.Basic;
using Xunit;

namespace UiTests.Steps
{
    public class TicketSourceCompositeSteps : StepsBase
    {
        private readonly CommonPageSteps _commonPageSteps;
        private readonly MainPageSteps _mainPageSteps;
        private readonly PauseTicketSalesPageSteps _pauseTicketSalesPageSteps;

        public TicketSourceCompositeSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _commonPageSteps = new CommonPageSteps(driverProvider, output);
            _pauseTicketSalesPageSteps = new PauseTicketSalesPageSteps(driverProvider, output);
            _mainPageSteps = new MainPageSteps(driverProvider, output);
        }

        public void WhenPauseAndUnpauseTicketSource(string ticketSource, string message, string message2)
        {
            _mainPageSteps.WhenWidgetRaffleHeaderButtonOverviewMenuClick();
            _mainPageSteps.WhenWidgetRaffleHeaderButtonPauseTicketSourcesClick();
            _pauseTicketSalesPageSteps.WhenLabelCheckboxTicketSourceSet(ticketSource);
            _pauseTicketSalesPageSteps.WhenButtonPauseClick();
            _commonPageSteps.ThenPopupSpecificTitleTextShouldBeDisplayed(message, true);
            _commonPageSteps.WhenClosePopupStatus();
            _commonPageSteps.ThenPopupShouldDisappear(message);
            _pauseTicketSalesPageSteps.WhenButtonResumeTicketSalesClick(ticketSource);
            _commonPageSteps.ThenPopupSpecificTitleTextShouldBeDisplayed(message2, true);
            _commonPageSteps.WhenClosePopupStatus();
            _commonPageSteps.ThenPopupShouldDisappear(message2);
        }
    }
}