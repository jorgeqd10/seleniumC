using UiTests.PageObjectModels.Main.ConstituentLookUp;
using UiTests.Services;
using UiTests.Steps.Basic;
using Xunit;

namespace UiTests.Steps.Composite
{
    public class ConstituentManagementCompositeSteps : StepsBase
    {
        private readonly ConstituentOverviewPageObject _constituentOverviewPageObject;
        private readonly ConstituentOverviewPageSteps _constituentOverviewPageSteps;

        public ConstituentManagementCompositeSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _constituentOverviewPageObject = new ConstituentOverviewPageObject(driverProvider, output);
            _constituentOverviewPageSteps = new ConstituentOverviewPageSteps(driverProvider, output);
        }

        #region When
        public void WhenEditConstituent(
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
            _constituentOverviewPageSteps.WhenEditConstituent();
            _constituentOverviewPageSteps.WhenPopulateConstituentEdit(prefix, firstName, lastName, suffix, phone, email, street, city, state, zipCode);
            _constituentOverviewPageSteps.WhenSaveConstituentEdit();
        }

        public void WhenAddTask(string type, string comment)
        {
            _constituentOverviewPageObject.ButtonAddTaskClick();
            _constituentOverviewPageObject.SelectTypeOfTaskSelectByText(type);
            _constituentOverviewPageObject.TextAreaNewTaskCommentEnter(comment);
            _constituentOverviewPageObject.ButtonTaskCreateClick();
        }

        public void WhenCommentFirstTask(string comment)
        {
            _constituentOverviewPageObject.TextAreaExistingTaskComentEnter(comment);
            _constituentOverviewPageObject.ButtonTaskCommentSaveClick();
        }

        public void WhenDeleteTicket(int purchaseNumber, List<string> whichTickets, string reason)
        {
            _constituentOverviewPageObject.ButtonPurchaseOptionsClick(purchaseNumber);
            _constituentOverviewPageObject.ButtonPurchaseOptionsDeleteTicketClick();

            foreach (string ticket in whichTickets)
            {
                _constituentOverviewPageObject.CheckboxPurchaseOptionsDeleteTicketWhichTicketSet(ticket);
            }

            _constituentOverviewPageObject.InputPurchaseOptionsDeleteTicketReasonEnter(reason);
            _constituentOverviewPageObject.ButtonPurchaseOptionsDeleteTicketDeleteClick();
        }
        #endregion

        #region Then
        #endregion
    }
}
