using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;

namespace UiTests.PageObjectModels.Main.ConstituentLookUp
{
    public class ConstituentLookUpPageObject : PageObjectBase
    {
        public ConstituentLookUpPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement ButtonClose => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonClose"));
        private IWebElement SelectSearchBy => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:SelectSearchBy"));
        private IWebElement InputTextSearch => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:InputTextSearch"));
        private IWebElement ButtonSearch => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonSearch"));
        private IWebElement ButtonFilters => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonFilters"));
        private IWebElement ButtonFilterStatus => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonFilterStatus"));
        private IWebElement LabelCheckboxFilterStatus(string label)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:LabelCheckboxFilterStatus").Replace("TOKEN_LABEL", label));
        private IWebElement ButtonFilterTicketSource => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonFilterTicketSource"));
        private IWebElement LabelCheckboxFilterTicketSource(string label)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:LabelCheckboxFilterTicketSource").Replace("TOKEN_LABEL", label));
        private IWebElement ButtonFilterPaymentMethod => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonFilterPaymentMethod"));
        private IWebElement LabelCheckboxFilterPaymentMethod(string label)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:LabelCheckboxFilterPaymentMethod").Replace("TOKEN_LABEL", label));
        private IWebElement ButtonFilterPrizeEligibility => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonFilterPrizeEligibility"));
        private IWebElement LabelCheckboxFilterPrizeEligibility(string label)
            => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:LabelCheckboxFilterPrizeEligibility").Replace("TOKEN_LABEL", label));
        private IWebElement InputFilterPurchaseDate => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:InputFilterPurchaseDate"));
        private IWebElement ButtonApplyFilters => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonApplyFilters"));
        private IWebElement ButtonClearFilters => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonClearFilters"));
        private IWebElement TableConstituents => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:TableConstituents"));
        public bool TableConstituentsDisplayed => WebDriver.Displayed(XPathConfig.GetValue("Main:ConstituentLookUp:TableConstituents"), timeoutMs: 10_000);

        public void ButtonCloseClick()
        {
            ButtonClose.ClickManaged();
        }

        public void SelectSearchBySelectByText(string text)
        {
            new SelectElement(SelectSearchBy).SelectByText(text);
        }

        public void InputTextSearchEnter(string text)
        {
            InputTextSearch.SendTextWithClear(text);
        }

        public string InputTextSearchGetValue()
        {
            return InputTextSearch.GetAttribute("value")!;
        }

        public void ButtonSearchClick()
        {
            ButtonSearch.ClickManaged();
        }

        public void ButtonFiltersClick()
        {
            ButtonFilters.ClickManaged();
        }

        public void ButtonFilterStatusClick()
        {
            ButtonFilterStatus.ClickManaged();
        }

        public void LabelCheckboxFilterStatusSet(string label, bool check = true)
        {
            LabelCheckboxFilterStatus(label).SetCheckDataCheckedAttributeElement(check);
        }

        public void ButtonFilterTicketSourceClick()
        {
            ButtonFilterTicketSource.ClickManaged();
        }

        public void LabelCheckboxFilterTicketSourceSet(string label, bool check = true)
        {
            LabelCheckboxFilterTicketSource(label).SetCheckDataCheckedAttributeElement(check);
        }

        public void ButtonFilterPaymentMethodClick()
        {
            ButtonFilterPaymentMethod.ClickManaged();
        }

        public void LabelCheckboxFilterPaymentMethodSet(string label, bool check = true)
        {
            LabelCheckboxFilterPaymentMethod(label).SetCheckDataCheckedAttributeElement(check);
        }

        public void ButtonFilterPrizeEligibilityClick()
        {
            ButtonFilterPrizeEligibility.ClickManaged();
        }

        public void LabelCheckboxFilterPrizeEligibilitySet(string label, bool check = true)
        {
            LabelCheckboxFilterPrizeEligibility(label).SetCheckDataCheckedAttributeElement(check);
        }

        public void InputPurchaseDateFilterEnter(string date)
        {
            InputFilterPurchaseDate.SendDate(DateTime.Parse(date));
        }

        public void ButtonApplyFiltersClick()
        {
            ButtonApplyFilters.ClickManaged();
        }

        public void ButtonClearFiltersClick()
        {
            ButtonClearFilters.ClickManaged();
        }

        public int TableConstituentsGetRowsCount()
        {
            return TableConstituents.FindElements(By.XPath("./tbody/tr")).Count;
        }

        public string TableConstituentsGetRowColumnValue(int row, int column)
        {
            string xpath = GetColumnValueXpathForColumnIndex(row, column);
            return TableConstituents.FindElement(By.XPath(xpath)).GetAttribute("innerHTML")!;
        }

        public string TableConstituentsGetRowColumnValue(int row, string columnName)
        {
            int columnIndex = ConvertColumnNameToColumnIndex(columnName);
            string xpath = GetColumnValueXpathForColumnIndex(row, columnIndex);

            return TableConstituents.FindElement(By.XPath(xpath)).GetAttribute("innerHTML")!;
        }

        public void TableConstituentsViewConstituentClick(string columnName, string columnValue)
        {
            int columnIndex = ConvertColumnNameToColumnIndex(columnName);

            string xpath = columnIndex switch
            {
                1 or 2 or 5 or 8 => $"./tbody/tr/td[{columnIndex}]//p[text()='{columnValue}']/../../td[10]/a",
                3 or 4 or 6 or 7 => $"./tbody/tr/td[{columnIndex}][text()='{columnValue}']/../td[10]/a",
                9 => $"./tbody/tr/td[{columnIndex}]//span[text()='{columnValue}']/../../td[10]/a",
                _ => throw new ArgumentOutOfRangeException(nameof(columnIndex), $"Column index {columnIndex} is out of range")
            };

            TableConstituents.FindElement(By.XPath(xpath)).ClickManaged();
        }

        private int ConvertColumnNameToColumnIndex(string columnName)
        {
            return columnName switch
            {
                "First Name" => 1,
                "Last Name" => 2,
                "Suffix" => 3,
                "Tickets" => 4,
                "Phone Number" => 5,
                "Payment Method" => 6,
                "Ticket Source" => 7,
                "Purchase Date" => 8,
                "Purchase Status" => 9,
                _ => throw new ArgumentOutOfRangeException(nameof(columnName), $"Column name {columnName} not handled")
            };
        }

        private string GetColumnValueXpathForColumnIndex(int row, int columnIndex)
        {
            return columnIndex switch
            {
                1 or 2 or 5 or 8 => $"./tbody/tr[{row}]/td[{columnIndex}]//p",
                3 or 4 or 6 or 7 => $"./tbody/tr[{row}]/td[{columnIndex}]",
                9 => $"./tbody/tr[{row}]/td[{columnIndex}]//span",
                _ => throw new ArgumentOutOfRangeException(nameof(columnIndex), $"Column index {columnIndex} is out of range")
            };
        }
    }
}
