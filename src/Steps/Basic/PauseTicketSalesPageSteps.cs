using Shouldly;
using UiTests.PageObjectModels;
using UiTests.PageObjectModels.Main;
using UiTests.Services;
using Xunit;
using Xunit.v3;

namespace UiTests.Steps.Basic
{
    public class PauseTicketSalesPageSteps : StepsBase
    {
        private readonly PauseTicketSalesPageObject _pauseTicketSalesPageObject;

        public PauseTicketSalesPageSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _pauseTicketSalesPageObject = new PauseTicketSalesPageObject(driverProvider, output);
        }

        #region When
        public void WhenLabelCheckboxTicketSourceSet(string ticketSource, bool check = true)
        {
            _pauseTicketSalesPageObject.LabelCheckboxTicketSourceSet(ticketSource, check);
        }

        public void WhenButtonPauseClick()
        {
            _pauseTicketSalesPageObject.ButtonPauseClick();
        }

        public void WhenButtonResumeTicketSalesClick(string ticketSource)
        {
            _pauseTicketSalesPageObject.ButtonResumeTicketSalesClick(ticketSource);
        }
        #endregion

        #region Then
        #endregion
    }
}
