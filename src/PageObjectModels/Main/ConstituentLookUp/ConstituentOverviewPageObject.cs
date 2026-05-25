using System.Reflection.Emit;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Common;
using UiTests.Common.Utils;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;

namespace UiTests.PageObjectModels.Main.ConstituentLookUp
{
    public class ConstituentOverviewPageObject : PageObjectBase
    {
        public ConstituentOverviewPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement ButtonConstituentEditEdit => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonConstituentEditEdit"));
        private IWebElement SelectConstituentEditPrefix => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:SelectConstituentEditPrefix"));
        private IWebElement InputConstituentEditFirstName => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:InputConstituentEditFirstName"));
        private IWebElement InputConstituentEditLastName => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:InputConstituentEditLastName"));
        private IWebElement SelectConstituentEditSuffix => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:SelectConstituentEditSuffix"));
        private IWebElement InputConstituentEditPhone => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:InputConstituentEditPhone"));
        private IWebElement InputConstituentEditEmail => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:InputConstituentEditEmail"));
        private IWebElement InputConstituentEditStreet => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:InputConstituentEditStreet"));
        private IWebElement InputConstituentEditCity => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:InputConstituentEditCity"));
        private IWebElement SelectConstituentEditState => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:SelectConstituentEditState"));
        private IWebElement InputConstituentEditZipCode => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:InputConstituentEditZipCode"));
        private IWebElement ButtonConstituentEditSave => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonConstituentEditSave"));
        private IWebElement ButtonPurchaseOptions(int purchaseNumber)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonPurchaseOptions").Replace("TOKEN_PURCHASE_NUMBER", purchaseNumber.ToString()));
        public bool ButtonPurchaseOptionsDisplayed(int purchaseNumber)
            => WebDriver.Displayed(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonPurchaseOptions").Replace("TOKEN_PURCHASE_NUMBER", purchaseNumber.ToString()), timeoutMs: 5_000);
        private IWebElement ButtonPurchaseOptionsDeleteTicket => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonPurchaseOptionsDeleteTicket"));
        private IWebElement CheckboxPurchaseOptionsDeleteTicketWhichTicket(string whichTicket)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:CheckboxPurchaseOptionsDeleteTicketWhichTicket").Replace("TOKEN_WHICH_TICKET", whichTicket));
        private IWebElement InputPurchaseOptionsDeleteTicketReason => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:InputPurchaseOptionsDeleteTicketReason"));
        private IWebElement ButtonPurchaseOptionsDeleteTicketDelete => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonPurchaseOptionsDeleteTicketDelete"));
        private IWebElement ButtonAddTask => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonAddTask"));
        private IWebElement SelectTypeOfTask => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:SelectTypeOfTask"));
        private IWebElement TextAreaNewTaskComment => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextAreaNewTaskComment"));
        private IWebElement ButtonTaskCreate => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonTaskCreate"));
        private IWebElement ButtonStartTaskFirst => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonStartTaskFirst"));
        private IWebElement TextAreaExistingTaskComent => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextAreaExistingTaskComent"));
        private IWebElement ButtonTaskCommentSave => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonTaskCommentSave"));
        private IWebElement ButtonCompleteFirstTask => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonCompleteFirstTask"));
        private IWebElement ButtonHistoryExpand => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonHistoryExpand"));
        private IWebElement TextHistoryCreatedBy => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryCreatedBy"));
        private IWebElement TextHistoryCreatedDate => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryCreatedDate"));
        private IWebElement TextHistoryCreatedTime => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryCreatedTime"));
        private IWebElement TextHistoryLastChangedBy => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryLastChangedBy"));
        private IWebElement TextHistoryLastChangedDate => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryLastChangedDate"));
        private IWebElement TextHistoryLastChangedTime => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryLastChangedTime"));
        private IWebElement TextHistoryTypeOfTask => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTypeOfTask"));
        private IWebElement TextHistoryTaskDateCreated => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTaskDateCreated"));
        private IWebElement TextHistoryTaskCreatedBy => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTaskCreatedBy"));
        private IWebElement TextHistoryTaskDescription => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTaskDescription"));
        private IWebElement TextHistoryTaskDateCompleted => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTaskDateCompleted"));
        private IWebElement TextHistoryTaskCompletedBy => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTaskCompletedBy"));
        private IWebElement TextHistoryTaskCommentBy => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTaskCommentBy"));
        private IWebElement TextHistoryTaskCommentDate => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTaskCommentDate"));
        private IWebElement TextHistoryTaskCommentTime => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTaskCommentTime"));
        private IWebElement TextHistoryTaskCommentText => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTaskCommentText"));
        private IWebElement TextTaskOpen => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextTaskOpen"));
        private IWebElement TextHistoryTicketRecordDescription(int ticketNumber, string operation, int recordNumber)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTicketRecordDescription")
                .Replace("TOKEN_TICKET_NUMBER", ticketNumber.ToString())
                .Replace("TOKEN_OPERATION", operation)
                .Replace("TOKEN_RECORD_NUMBER", recordNumber.ToString()));
        private IWebElement TextHistoryTicketRecordCreator(int ticketNumber, string operation, int recordNumber)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTicketRecordCreator")
                .Replace("TOKEN_TICKET_NUMBER", ticketNumber.ToString())
                .Replace("TOKEN_OPERATION", operation)
                .Replace("TOKEN_RECORD_NUMBER", recordNumber.ToString()));
        private IWebElement TextHistoryTicketRecordDate(int ticketNumber, string operation, int recordNumber)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTicketRecordDate")
                .Replace("TOKEN_TICKET_NUMBER", ticketNumber.ToString())
                .Replace("TOKEN_OPERATION", operation)
                .Replace("TOKEN_RECORD_NUMBER", recordNumber.ToString()));
        private IWebElement TextHistoryTicketRecordTime(int ticketNumber, string operation, int recordNumber)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextHistoryTicketRecordTime")
                .Replace("TOKEN_TICKET_NUMBER", ticketNumber.ToString())
                .Replace("TOKEN_OPERATION", operation)
                .Replace("TOKEN_RECORD_NUMBER", recordNumber.ToString()));
        public bool TextareaTaskCommentDisplayed => WebDriver.Displayed(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextAreaExistingTaskComent"), timeoutMs: 3_000);
        private IWebElement PopupButtonSaveComment => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:PopupButtonSaveComment"));
        private IWebElement PopupButtonDiscardComment => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:PopupButtonDiscardComment"));
        private IWebElement TextTaskCommentCreatedBy => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextTaskCommentCreatedBy"));
        private IWebElement TextTaskCommentCreatedDate => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextTaskCommentCreatedDate"));
        private IWebElement TextTaskCommentCreatedTime => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextTaskCommentCreatedTime"));
        private IWebElement TextTaskComment => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:TextTaskComment"));
        private IWebElement ButtonReplaceCard => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ConstituentOverview:ButtonReplaceCard"));

        public void ButtonConstituentEditEditClick()
        {
            ButtonConstituentEditEdit.ClickManaged();
        }

        public void SelectConstituentEditPrefixSelectByText(string text)
        {
            new SelectElement(SelectConstituentEditPrefix).SelectByText(text);
        }

        public void InputConstituentEditFirstNameEnter(string text)
        {
            InputConstituentEditFirstName.SendTextWithClear(text);
        }

        public void InputConstituentEditLastNameEnter(string text)
        {
            InputConstituentEditLastName.SendTextWithClear(text);
        }

        public void SelectConstituentEditSuffixSelectByText(string text)
        {
            new SelectElement(SelectConstituentEditSuffix).SelectByText(text);
        }

        public void InputConstituentEditPhoneEnter(string text)
        {
            InputConstituentEditPhone.SendTextWithClear(text);
        }

        public void InputConstituentEditEmailEnter(string text)
        {
            InputConstituentEditEmail.SendTextWithClear(text);
        }

        public void InputConstituentEditStreetEnter(string text)
        {
            InputConstituentEditStreet.SendTextWithClear(text);
        }

        public void InputConstituentEditCityEnter(string text)
        {
            InputConstituentEditCity.SendTextWithClear(text);
        }

        public void SelectConstituentEditStateSelectByText(string text)
        {
            new SelectElement(SelectConstituentEditState).SelectByText(text);
        }

        public void InputConstituentEditZipCodeEnter(string text)
        {
            InputConstituentEditZipCode.SendTextWithClear(text);
        }

        public void ButtonConstituentEditSaveClick()
        {
            ButtonConstituentEditSave.ClickManaged();
        }

        public void ButtonPurchaseOptionsClick(int purchaseNumber)
        {
            ButtonPurchaseOptions(purchaseNumber).ClickManaged();
        }

        public void ButtonPurchaseOptionsDeleteTicketClick()
        {
            ButtonPurchaseOptionsDeleteTicket.ClickManaged();
        }

        public void CheckboxPurchaseOptionsDeleteTicketWhichTicketSet(string whichTicket, bool check = true)
        {
            CheckboxPurchaseOptionsDeleteTicketWhichTicket(whichTicket).SetCheckDataCheckedAttributeElement(check);
        }

        public void InputPurchaseOptionsDeleteTicketReasonEnter(string text)
        {
            InputPurchaseOptionsDeleteTicketReason.SendTextWithClear(text);
        }

        public void ButtonPurchaseOptionsDeleteTicketDeleteClick()
        {
            ButtonPurchaseOptionsDeleteTicketDelete.ClickManaged();
        }

        public void ButtonAddTaskClick()
        {
            ButtonAddTask.ClickManaged();
        }

        public void SelectTypeOfTaskSelectByText(string text)
        {
            bool taskSelectSuccess = PollingUtils.WaitUntil(
                () =>
                {
                    try
                    {
                        new SelectElement(SelectTypeOfTask).SelectByText(text);
                        return true;
                    }
                    catch
                    {
                        return false;
                    }
                },
                selectedSuccess => selectedSuccess,
                int.Parse(Variables.GetValue("Polling:SelectPopulateDefaultTimeout")),
                int.Parse(Variables.GetValue("Polling:SelectPopulatePollingInterval")));

            if (!taskSelectSuccess)
            {
                throw new Exception($"Failed to select '{text}' in Type of Task dropdown.");
            }
        }

        public void TextAreaNewTaskCommentEnter(string text)
        {
            TextAreaNewTaskComment.SendTextWithClear(text);
        }

        public void ButtonTaskCreateClick()
        {
            ButtonTaskCreate.ClickManaged();
        }

        public void ButtonStartTaskFirstClick()
        {
            Thread.Sleep(500);
            ButtonStartTaskFirst.ClickManaged();
        }

        public void TextAreaExistingTaskComentEnter(string text)
        {
            Thread.Sleep(500);
            TextAreaExistingTaskComent.SendTextWithClear(text);
        }

        public void ButtonTaskCommentSaveClick()
        {
            ButtonTaskCommentSave.ClickManaged();
        }

        public void ButtonCompleteFirstTaskClick()
        {
            ButtonCompleteFirstTask.ClickManaged();
        }

        public void ButtonHistoryExpandClick()
        {
            ButtonHistoryExpand.ClickManaged();
        }

        public string TextHistoryCreatedByGetText()
        {
            return TextHistoryCreatedBy.GetAttribute("innerHTML")!;
        }

        public string TextHistoryCreatedDateGetText()
        {
            return TextHistoryCreatedDate.GetAttribute("innerHTML")!;
        }

        public string TextHistoryCreatedTimeGetText()
        {
            return TextHistoryCreatedTime.GetAttribute("innerHTML")!;
        }

        public string TextHistoryLastChangedByGetText()
        {
            return TextHistoryLastChangedBy.GetAttribute("innerHTML")!;
        }

        public string TextHistoryLastChangedDateGetText()
        {
            return TextHistoryLastChangedDate.GetAttribute("innerHTML")!;
        }

        public string TextHistoryLastChangedTimeGetText()
        {
            return TextHistoryLastChangedTime.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTypeOfTaskGetText()
        {
            return TextHistoryTypeOfTask.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTaskDateCreatedGetText()
        {
            return TextHistoryTaskDateCreated.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTaskCreatedByGetText()
        {
            return TextHistoryTaskCreatedBy.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTaskDescriptionGetText()
        {
            return TextHistoryTaskDescription.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTaskDateCompletedGetText()
        {
            return TextHistoryTaskDateCompleted.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTaskCompletedByGetText()
        {
            return TextHistoryTaskCompletedBy.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTaskCommentByGetText()
        {
            return TextHistoryTaskCommentBy.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTaskCommentDateGetText()
        {
            return TextHistoryTaskCommentDate.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTaskCommentTimeGetText()
        {
            return TextHistoryTaskCommentTime.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTaskCommentTextGetText()
        {
            return TextHistoryTaskCommentText.GetAttribute("innerHTML")!;
        }

        public string TextHistoryTicketRecordDescriptionGetText(int ticketNumber, string operation, int recordNumber)
        {
            return TextHistoryTicketRecordDescription(ticketNumber, operation, recordNumber).GetAttribute("innerHTML")!;
        }

        public string TextHistoryTicketRecordCreatorGetText(int ticketNumber, string operation, int recordNumber)
        {
            return TextHistoryTicketRecordCreator(ticketNumber, operation, recordNumber).GetAttribute("innerHTML")!;
        }

        public string TextHistoryTicketRecordDateGetText(int ticketNumber, string operation, int recordNumber)
        {
            return TextHistoryTicketRecordDate(ticketNumber, operation, recordNumber).GetAttribute("innerHTML")!;
        }

        public string TextHistoryTicketRecordTimeGetText(int ticketNumber, string operation, int recordNumber)
        {
            return TextHistoryTicketRecordTime(ticketNumber, operation, recordNumber).GetAttribute("innerHTML")!;
        }

        public string SelectConstituentEditPrefixGetText()
        {
            var select = new SelectElement(SelectConstituentEditPrefix);
            return select.SelectedOption.Text;
        }

        public string SelectConstituentEditSuffixGetText()
        {
            var select = new SelectElement(SelectConstituentEditSuffix);
            return select.SelectedOption.Text;
        }

        public string TextTaskOpenGetText()
        {
            return TextTaskOpen.Text.Trim();
        }

        public void PopupButtonSaveCommentClick()
        {
            PopupButtonSaveComment.ClickManaged();
        }

        public void PopupButtonDiscardCommentClick()
        {
            PopupButtonDiscardComment.ClickManaged();
        }

        public string TextTaskCommentCreatedByGetText()
        {
            return TextTaskCommentCreatedBy.GetAttribute("innerHTML")!;
        }

        public string TextTaskCommentCreatedDateGetText()
        {
            return TextTaskCommentCreatedDate.GetAttribute("innerHTML")!;
        }

        public string TextTaskCommentCreatedTimeGetText()
        {
            return TextTaskCommentCreatedTime.GetAttribute("innerHTML")!;
        }

        public string TextTaskPrintCommentGetText()
        {
            return TextTaskComment.GetAttribute("innerHTML")!;
        }

        public string TextAreaExistingTaskCommentGetText()
        {
            return TextAreaExistingTaskComent.GetAttribute("innerHTML")!;
        }

        public void ButtonReplaceCardClick()
        {
            Thread.Sleep(500);
            ButtonReplaceCard.ClickManaged();
        }
    }
}
