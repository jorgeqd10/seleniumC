using UiTests.Services;
using UiTests.Steps.Basic;
using Xunit;

namespace UiTests.Steps.Composite
{
    public class PrintingCompositeSteps : StepsBase
    {
        private readonly MainPageSteps _mainPageSteps;
        private readonly CommonPageSteps _commonPageSteps;
        private readonly PrintingPageSteps _printingPageSteps;

        public PrintingCompositeSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _mainPageSteps = new MainPageSteps(driverProvider, output);
            _commonPageSteps = new CommonPageSteps(driverProvider, output);
            _printingPageSteps = new PrintingPageSteps(driverProvider, output);
        }

        #region When
        public void WhenGeneratePdfAndPrintFile(string tab)
        {
            _mainPageSteps.WhenWidgetPrintingOverviewExpand();
            _printingPageSteps.WhenNavigateToTab(tab);
            _printingPageSteps.WhenNewTicketsToPrintGeneratePdfClickWithWaitForButtonEnabled(tab);
            _commonPageSteps.WhenCloseAllPopupStatus();
            _printingPageSteps.ThenReadyToPrintTableRecordDisplayedAfterPolling(tab, row: 1);
            _printingPageSteps.WhenReadyToPrintPdfSet(tab, row: 1);

            if (tab == "Hopper")
            {
                _printingPageSteps.WhenPdfSuccessfullyPrintedClickYes();
            }

            _commonPageSteps.WhenClickCloseButton();
        }
        #endregion

        #region Then
        #endregion
    }
}
