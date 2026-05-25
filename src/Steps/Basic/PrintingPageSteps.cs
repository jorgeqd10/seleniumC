using Shouldly;
using UiTests.Common.Utils;
using UiTests.PageObjectModels.Main;
using UiTests.Services;
using Xunit;

namespace UiTests.Steps.Basic
{
    public class PrintingPageSteps : StepsBase
    {
        private readonly PrintingPagePageObject _printingPagePageObject;
        private readonly DriverActionsSteps _driverActionsSteps;

        public PrintingPageSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _printingPagePageObject = new PrintingPagePageObject(driverProvider, output);
            _driverActionsSteps = new DriverActionsSteps(driverProvider, output);
        }

        #region When
        public void WhenNavigateToTab(string tab)
        {
            _printingPagePageObject.ButtonMenuTabClick(tab);
        }

        public void WhenNewTicketsToPrintGeneratePdfClickWithWaitForButtonEnabled(string tab)
        {
            PollingUtils.WaitUntil(
                () => _printingPagePageObject.ButtonNewTicketsToPrintGeneratePdfEnabled(tab),
                (isEnabled) => isEnabled,
                timeoutMs: 5_000,
                intervalMs: 100);
            _printingPagePageObject.ButtonNewTicketsToPrintGeneratePdfClick(tab);
        }

        public void WhenReadyToPrintPdfSet(string tab, int row, bool check = true)
        {
            _printingPagePageObject.CheckboxTableReadyToPrintPdfRowPrintedSet(tab, row, check);
        }

        public void WhenPdfSuccessfullyPrintedClickYes()
        {
            _printingPagePageObject.ButtonDialogWasThisPdfSuccessfullyPrintedClick();
        }
        #endregion

        #region Then
        public void ThenReadyToPrintTableRecordDisplayedAfterPolling(string tab, int row, int pollingTimeoutMs = 120_000, int pollingIntervalMs = 5_000)
        {
            bool displaySuccess = PollingUtils.WaitUntil(
                () =>
                {
                    _driverActionsSteps.WhenRefreshPage();
                    _printingPagePageObject.ButtonMenuTabClick(tab);
                    return _printingPagePageObject.TableReadyToPrintPdfRowDisplayed(tab, row);
                },
                (isDisplayed) => isDisplayed,
                pollingTimeoutMs,
                pollingIntervalMs);

            displaySuccess.ShouldBeTrue($"Ready to print table row failed to display: row: {row}, pollingTimeoutMs: {pollingTimeoutMs}, pollingIntervalMs: {pollingIntervalMs}");
        }
        #endregion
    }
}
