using System.Globalization;
using Shouldly;
using UiTests.Common.Utils;
using UiTests.PageObjectModels.Main.ConstituentLookUp;
using UiTests.Services;
using Xunit;

namespace UiTests.Steps.Basic
{
    public class ConstituentOverviewPageSteps : StepsBase
    {
        private readonly ConstituentOverviewPageObject _constituentOverviewPageObject;
        private readonly DriverActionsSteps _driverActionsSteps;

        public ConstituentOverviewPageSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _constituentOverviewPageObject = new ConstituentOverviewPageObject(driverProvider, output);
            _driverActionsSteps = new DriverActionsSteps(driverProvider, output);
        }

        #region When
        public void WhenEditConstituent()
        {
            _constituentOverviewPageObject.ButtonConstituentEditEditClick();
        }

        public void WhenPopulateConstituentEdit(
            string? prefix = null,
            string? firstName = null,
            string? lastName = null,
            string? suffix = null,
            string? phone = null,
            string? email = null,
            string? street = null,
            string? city = null,
            string? state = null,
            string? zipCode = null)
        {
            if (prefix != null)
            {
                _constituentOverviewPageObject.SelectConstituentEditPrefixSelectByText(prefix);
            }

            if (firstName != null)
            {
                _constituentOverviewPageObject.InputConstituentEditFirstNameEnter(firstName);
            }

            if (lastName != null)
            {
                _constituentOverviewPageObject.InputConstituentEditLastNameEnter(lastName);
            }

            if (suffix != null)
            {
                _constituentOverviewPageObject.SelectConstituentEditSuffixSelectByText(suffix);
            }

            if (phone != null)
            {
                _constituentOverviewPageObject.InputConstituentEditPhoneEnter(phone);
            }

            if (email != null)
            {
                _constituentOverviewPageObject.InputConstituentEditEmailEnter(email);
            }

            if (street != null)
            {
                _constituentOverviewPageObject.InputConstituentEditStreetEnter(street);
            }

            if (city != null)
            {
                _constituentOverviewPageObject.InputConstituentEditCityEnter(city);
            }

            if (state != null)
            {
                _constituentOverviewPageObject.SelectConstituentEditStateSelectByText(state);
            }

            if (zipCode != null)
            {
                _constituentOverviewPageObject.InputConstituentEditZipCodeEnter(zipCode);
            }
        }

        public void WhenSaveConstituentEdit()
        {
            _constituentOverviewPageObject.ButtonConstituentEditSaveClick();
        }

        public void WhenStartFirstTask()
        {
            _constituentOverviewPageObject.ButtonStartTaskFirstClick();
        }

        public void WhenCompleteFirstTask()
        {
            _constituentOverviewPageObject.ButtonCompleteFirstTaskClick();
        }

        public void WhenExpandHistory()
        {
            _constituentOverviewPageObject.ButtonHistoryExpandClick();
        }

        public void WhenEnterTaskComment(string comment)
        {
            if (_constituentOverviewPageObject.TextareaTaskCommentDisplayed)
            {
                _constituentOverviewPageObject.TextAreaExistingTaskComentEnter(comment);
            }
        }

        public void WhenPopupButtonSaveCommentClick()
        {
            _constituentOverviewPageObject.PopupButtonSaveCommentClick();
        }

        public void WhenPopupButtonDiscardCommentClick()
        {
            _constituentOverviewPageObject.PopupButtonDiscardCommentClick();
        }

        public void WhenButtonReplaceCardClick()
        {
            _constituentOverviewPageObject.ButtonReplaceCardClick();
        }
        #endregion

        #region Then
        public void ThenPurchaseOptionsMenuDisplayedAfterPolling(int purchaseNumber = 1, int pollingTimeoutMs = 300_000, int pollingIntervalMs = 10_000)
        {
            bool displaySuccess = PollingUtils.WaitUntil(
                () =>
                {
                    _driverActionsSteps.WhenRefreshPage();
                    return _constituentOverviewPageObject.ButtonPurchaseOptionsDisplayed(purchaseNumber);
                },
                (isDisplayed) => isDisplayed,
                pollingTimeoutMs,
                pollingIntervalMs);

            displaySuccess.ShouldBeTrue($"Purchase option menu failed to display: purchaseNumber: {purchaseNumber}, pollingTimeoutMs: {pollingTimeoutMs}, pollingIntervalMs: {pollingIntervalMs}");
        }

        public void ThenTextHistoryCreatedByIsEqualTo(string textHistoryCreatedBy)
        {
            _constituentOverviewPageObject.TextHistoryCreatedByGetText().ShouldBe(textHistoryCreatedBy);
        }

        public void ThenTextHistoryCreatedDateHasValidDateTimeFormat(string format)
        {
            string historyCreatedDate = _constituentOverviewPageObject.TextHistoryCreatedDateGetText();
            DateTime.TryParseExact(historyCreatedDate, format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid date (format {format}) : {historyCreatedDate}");
        }

        public void ThenTextHistoryCreatedTimeHasValidDateTimeFormat(string format)
        {
            string historyCreatedTime = _constituentOverviewPageObject.TextHistoryCreatedTimeGetText();
            DateTime.TryParseExact(historyCreatedTime.Replace("CST", "-6").Replace("CDT", "-5"), format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid time (format {format}) : {historyCreatedTime}");
        }

        public void ThenTextHistoryLastChangedByIsEqualTo(string textHistoryLastChangedBy)
        {
            _constituentOverviewPageObject.TextHistoryLastChangedByGetText().ShouldBe(textHistoryLastChangedBy);
        }

        public void ThenTextHistoryLastChangedDateHasValidDateTimeFormat(string format)
        {
            string historyLastChangedDate = _constituentOverviewPageObject.TextHistoryLastChangedDateGetText();
            DateTime.TryParseExact(historyLastChangedDate, format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid date (format {format}) : {historyLastChangedDate}");
        }

        public void ThenTextHistoryLastChangedTimeHasValidDateTimeFormat(string format)
        {
            string historyLastChangedTime = _constituentOverviewPageObject.TextHistoryLastChangedTimeGetText();
            DateTime.TryParseExact(historyLastChangedTime.Replace("CST", "-6").Replace("CDT", "-5"), format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid time (format {format}) : {historyLastChangedTime}");
        }

        public void ThenHistoryTypeOfTaskIsEqualTo(string historyTypeOfTask)
        {
            _constituentOverviewPageObject.TextHistoryTypeOfTaskGetText().ShouldBe(historyTypeOfTask);
        }

        public void ThenHistoryTaskDateCreatedHasValidDateTimeFormat(string format)
        {
            string taskDateCreated = _constituentOverviewPageObject.TextHistoryTaskDateCreatedGetText();
            DateTime.TryParseExact(taskDateCreated, format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid format (format {format}) : {taskDateCreated}");
        }

        public void ThenHistoryTaskCreatedByIsEqualTo(string historyTaskCreatedBy)
        {
            _constituentOverviewPageObject.TextHistoryTaskCreatedByGetText().ShouldBe(historyTaskCreatedBy);
        }

        public void ThenHistoryTaskDescriptionIsEqualTo(string historyTaskDescription)
        {
            _constituentOverviewPageObject.TextHistoryTaskDescriptionGetText().ShouldBe(historyTaskDescription);
        }

        public void ThenHistoryTaskDateCompletedHasValidDateTimeFormat(string format)
        {
            string taskDateCompleted = _constituentOverviewPageObject.TextHistoryTaskDateCompletedGetText();
            DateTime.TryParseExact(taskDateCompleted, format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid date (format {format}) : {taskDateCompleted}");
        }

        public void ThenHistoryTaskCompletedByIsEqualTo(string historyTaskCompletedBy)
        {
            _constituentOverviewPageObject.TextHistoryTaskCompletedByGetText().ShouldBe(historyTaskCompletedBy);
        }

        public void ThenHistoryTaskCommentByIsEqualTo(string historyTaskCommentBy)
        {
            _constituentOverviewPageObject.TextHistoryTaskCommentByGetText().ShouldBe(historyTaskCommentBy);
        }

        public void ThenHistoryTaskCommentDateHasValidDateTimeFormat(string format)
        {
            string taskCommentDate = _constituentOverviewPageObject.TextHistoryTaskCommentDateGetText();
            DateTime.TryParseExact(taskCommentDate, format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid date (format {format}) : {taskCommentDate}");
        }

        public void ThenHistoryTaskCommentTimeHasValidDateTimeFormat(string format)
        {
            string taskCommentTime = _constituentOverviewPageObject.TextHistoryTaskCommentTimeGetText();
            DateTime.TryParseExact(taskCommentTime.Replace("CST", "-6").Replace("CDT", "-5"), format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid time (format {format}) : {taskCommentTime}");
        }

        public void ThenHistoryTaskCommentTextIsEqualTo(string historyTaskCommentText)
        {
            _constituentOverviewPageObject.TextHistoryTaskCommentTextGetText().ShouldBe(historyTaskCommentText);
        }

        public void ThenHistoryTicketRecordDescriptionIsEqualTo(int ticketNumber, string operation, int recordNumber, string historyTicketRecordPrinted)
        {
            _constituentOverviewPageObject.TextHistoryTicketRecordDescriptionGetText(ticketNumber, operation, recordNumber).ShouldBe(historyTicketRecordPrinted);
        }

        public void ThenHistoryTicketRecordCreatorIsEqualTo(int ticketNumber, string operation, int recordNumber, string historyTicketRecordCreator)
        {
            _constituentOverviewPageObject.TextHistoryTicketRecordCreatorGetText(ticketNumber, operation, recordNumber).ShouldBe(historyTicketRecordCreator);
        }

        public void ThenHistoryTicketRecordDateHasValidDateTimeFormat(int ticketNumber, string operation, int recordNumber, string format)
        {
            string ticketRecordDate = _constituentOverviewPageObject.TextHistoryTicketRecordDateGetText(ticketNumber, operation, recordNumber);
            DateTime.TryParseExact(ticketRecordDate, format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid date (format {format}) : {ticketRecordDate}");
        }

        public void ThenHistoryTicketRecordTimeHasValidDateTimeFormat(int ticketNumber, string operation, int recordNumber, string format)
        {
            string ticketRecordTime = _constituentOverviewPageObject.TextHistoryTicketRecordTimeGetText(ticketNumber, operation, recordNumber);
            DateTime.TryParseExact(ticketRecordTime.Replace("CST", "-6").Replace("CDT", "-5"), format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid time (format {format}) : {ticketRecordTime}");
        }

        public void ThenHistoryTicketRecordsTimesAreDifferentAndInCorrectOrder()
        {
            string hopperTime = _constituentOverviewPageObject.TextHistoryTicketRecordTimeGetText(1, "Printed", 3);
            string mailTime = _constituentOverviewPageObject.TextHistoryTicketRecordTimeGetText(1, "Printed", 2);
            string fileTime = _constituentOverviewPageObject.TextHistoryTicketRecordTimeGetText(1, "Printed", 1);

            var hopperDateTime = DateTime.Parse(hopperTime.Substring(0, hopperTime.LastIndexOf(' ')));
            var mailDateTime = DateTime.Parse(mailTime.Substring(0, mailTime.LastIndexOf(' ')));
            var fileDateTime = DateTime.Parse(fileTime.Substring(0, fileTime.LastIndexOf(' ')));

            (hopperDateTime < mailDateTime).ShouldBeTrue($"hopperDateTime ({hopperDateTime}) should be less than mailDateTime ({mailDateTime})");
            (mailDateTime < fileDateTime).ShouldBeTrue($"mailDateTime ({mailDateTime}) should be less than fileDateTime ({fileDateTime})");
        }

        public void ThenPrefixOptionIsEqualTo(string expectedPrefix)
        {
            string actualPrefix = _constituentOverviewPageObject.SelectConstituentEditPrefixGetText();
            actualPrefix.ShouldBe(expectedPrefix);
        }

        public void ThenSuffixOptionIsEqualTo(string expectedSuffix)
        {
            string actualSuffix = _constituentOverviewPageObject.SelectConstituentEditSuffixGetText();
            actualSuffix.ShouldBe(expectedSuffix);
        }

        public void ThenTaskOpenIsEqualTo(string expectedOpenTask)
        {
            _constituentOverviewPageObject.TextTaskOpenGetText().ShouldBe(expectedOpenTask);
        }

        public void ThenTaskCommentCreatedByIsEqualTo(string commentTaskCreatedBy)
        {
            _constituentOverviewPageObject.TextTaskCommentCreatedByGetText().ShouldBe(commentTaskCreatedBy);
        }

        public void ThenTaskCommentIsEqualTo(string comment)
        {
            _constituentOverviewPageObject.TextAreaExistingTaskCommentGetText().ShouldBe(comment);
        }

        public void ThenTaskCommentDateCreatedHasValidDateTimeFormat(string format)
        {
            string taskDateCreated = _constituentOverviewPageObject.TextTaskCommentCreatedDateGetText();
            DateTime.TryParseExact(taskDateCreated, format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid format (format {format}) : {taskDateCreated}");
        }

        public void ThenTaskCommentTimeHasValidDateTimeFormat(string format)
        {
            string taskCommentTime = _constituentOverviewPageObject.TextTaskCommentCreatedTimeGetText();
            DateTime.TryParseExact(taskCommentTime.Replace("CST", "-6").Replace("CDT", "-5"), format, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _)
                .ShouldBeTrue($"should be valid time (format {format}) : {taskCommentTime}");
        }

        public void ThenTaskPrintCommentIsEqualTo(string comment)
        {
            _constituentOverviewPageObject.TextTaskPrintCommentGetText().ShouldBe(comment);
        }
        #endregion
    }
}
