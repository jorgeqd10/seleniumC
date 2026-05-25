using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Shouldly;
using System.Reflection.Metadata;
using System.Xml.Linq;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.Services;
using Xunit;
using static System.Net.Mime.MediaTypeNames;

namespace UiTests.PageObjectModels.Main
{
    public class TasksWidgetPageObject : PageObjectBase
    {
        public TasksWidgetPageObject(IDriverProvider driverProvider, ITestOutputHelper testOutputHelper)
            : base(driverProvider, testOutputHelper)
        {
        }

        private IWebElement InputTaskPhoneNumber => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:InputTaskPhoneNumber"));
        private IWebElement SelectTaskPrefix => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:SelectTaskPrefix"));
        private IWebElement InputTaskFirstName => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:InputTaskFirstName"));
        private IWebElement InputTaskLastName => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:InputTaskLastName"));
        private IWebElement SelectTaskSuffix => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:SelectTaskSuffix"));
        private IWebElement InputTaskEmail => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:InputTaskEmail"));
        private IWebElement InputTaskAddress => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:InputTaskAddress"));
        private IWebElement InputTaskCity => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:InputTaskCity"));
        private IWebElement SelectTaskState => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:SelectTaskState"));
        private IWebElement InputTaskZipCode => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:InputTaskZipCode"));
        private IWebElement SelectTypeofTask => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:SelectTypeofTask"));
        private IWebElement TextareaComment => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:TextareaComment"));
        private IWebElement ButtonCreateTask => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:ButtonCreateTask"));
        private IWebElement ButtonCreateATask => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:ButtonCreateATask"));
        private IWebElement ButtonCreateTasks => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:ButtonCreateTasks"));
        private IWebElement ButtonExpandTasks => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:ButtonExpandTasks"));
        private IWebElement TableTasksConstituents => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:TableConstituents"));
        private IWebElement SelectSearchBy => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:SelectSearchBy"));
        private IWebElement InputSearch => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:InputSearch"));
        private IWebElement ButtonSearch => WebDriver.FindElement(XPathConfig.GetValue("Main:ConstituentLookUp:ButtonSearch"));
        private IReadOnlyList<IWebElement> NewTableTypeColumnValues => WebDriver.FindElements(By.XPath(XPathConfig.GetValue("Main:Widgets:Tasks:NewTableTypeColumnValues")));
        private IWebElement ButtonExistingConstituent => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:ButtonExistingConstituent"));
        public bool ButtonExistingConstituentDisplayed => WebDriver.Displayed(XPathConfig.GetValue("Main:Widgets:Tasks:ButtonExistingConstituent"), timeoutMs: 3_000);
        private IWebElement ButtonNewConstituent => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:ButtonNewConstituent"));
        public bool ButtonNewConstituentDisplayed => WebDriver.Displayed(XPathConfig.GetValue("Main:Widgets:Tasks:ButtonNewConstituent"), timeoutMs: 3_000);
        private IWebElement TableTasks => WebDriver.FindElement(XPathConfig.GetValue("Main:Widgets:Tasks:TableTasks"));

        public void ButtonCreateTasksClick()
        {
            ButtonCreateTasks.ClickManaged();
        }

        public void ButtonExpandTasksClick()
        {
            ButtonExpandTasks.ClickManaged();
        }

        public void ButtonCreateTaskClick()
        {
            ButtonCreateTask.ClickManaged();
        }

        public void ButtonCreateATaskClick()
        {
            ButtonCreateATask.ClickManaged();
        }

        public void InputAddressEnter(string address)
        {
            InputTaskAddress.SendTextWithClear(address);
        }

        public void InputPhoneNumberEnter(string phoneNumber)
        {
            InputTaskPhoneNumber.SendTextWithClear(phoneNumber);
        }

        public void SelectPrefixByText(string prefix)
        {
            new SelectElement(SelectTaskPrefix).SelectByText(prefix);
        }

        public void InputFirstNameEnter(string firstName)
        {
            InputTaskFirstName.SendTextWithClear(firstName);
        }

        public void InputLastNameEnter(string lastName)
        {
            InputTaskLastName.SendTextWithClear(lastName);
        }

        public void SelectSuffixByText(string suffix)
        {
            new SelectElement(SelectTaskSuffix).SelectByText(suffix);
        }

        public void InputEmailEnter(string email)
        {
            InputTaskEmail.SendTextWithClear(email);
        }

        public void InputCityEnter(string city)
        {
            InputTaskCity.SendTextWithClear(city);
        }

        public void SelectStateByText(string state)
        {
            new SelectElement(SelectTaskState).SelectByText(state);
        }

        public void InputZipCodeEnter(string contactZipCode)
        {
            InputTaskZipCode.SendTextWithClear(contactZipCode);
        }

        public void SelectTypeofTaskSelectByText(string text)
        {
            new SelectElement(SelectTypeofTask).SelectByText(text);
        }

        public void TextareaCommentEnter(string text)
        {
            TextareaComment.SendTextWithClear(text);
        }

        public void TableConstituentsViewTaskClick(string columnName, string columnValue)
        {
            int columnIndex = ConvertTasksTableColumnNameToColumnIndex(columnName);

            string xpath = columnIndex switch
            {
                1 or 2 or 3 or 4 => $"./tbody/tr/td[{columnIndex} and '{columnValue}']/following::td[2]/a",
                _ => throw new ArgumentOutOfRangeException(nameof(columnIndex), $"Column index {columnIndex} is out of range")
            };
            TableTasksConstituents.FindElement(By.XPath(xpath)).ClickManaged();
        }

        private int ConvertTasksTableColumnNameToColumnIndex(string columnName)
        {
            return columnName switch
            {
                "Inquiry Date" => 1,
                "Created By" => 2,
                "Constituent Name" => 3,
                "Type" => 4,
                _ => throw new ArgumentOutOfRangeException(nameof(columnName), $"Column name {columnName} not handled")
            };
        }

        public void SelectSearchBySelectByText(string text)
        {
            new SelectElement(SelectSearchBy).SelectByText(text);
        }

        public void InputSearchEnter(string? text)
        {
            if (text != null)
            {
                InputSearch.SendTextWithClear(text);
            }
        }

        public void ButtonSearchClick()
        {
            ButtonSearch.ClickManaged();
        }

        public void VerifyNewTableTypeColumnValue()
        {
            var typeCells = NewTableTypeColumnValues;
            if (typeCells.Count == 0)
            {
                throw new ShouldAssertException("No rows found in the table");
            }
            Console.WriteLine($"Found {typeCells.Count} rows to validate");
            for (int i = 0; i < typeCells.Count; i++)
            {
                string actualType = typeCells[i].Text.Trim();
                actualType.ShouldBe("Call Back", $"Row {i + 1}: Expected 'Call Back' but got '{actualType}'");
            }
            Console.WriteLine($"✓ Successfully validated all {typeCells.Count} rows");
        }

        public void ButtonExistingConstituentClick()
        {
            ButtonExistingConstituent.ClickManaged();
        }

        public void ButtonNewConstituentClick()
        {
            ButtonNewConstituent.ClickManaged();
        }

        public string SelectTaskPrefixGetText()
        {
            return SelectTaskPrefix.GetAttribute("innerHTML")!;
        }

        public string InputTaskFirstNameGetText()
        {
            return InputTaskFirstName.GetAttribute("value") ?? string.Empty;
        }

        public string InputTaskLastNameGetText()
        {
            return InputTaskLastName.GetAttribute("value") ?? string.Empty;
        }

        public string SelectTaskSuffixGetText()
        {
            return SelectTaskSuffix.GetAttribute("innerHTML")!;
        }

        public string InputTaskEmailGetText()
        {
            return InputTaskEmail.GetAttribute("value") ?? string.Empty;
        }

        public string InputTaskAddressGetText()
        {
            return InputTaskAddress.GetAttribute("value") ?? string.Empty;
        }

        public string InputTaskCityGetText()
        {
            return InputTaskCity.GetAttribute("value") ?? string.Empty;
        }

        public string SelectTaskStateGetText()
        {
            var selectElement = new SelectElement(SelectTaskState);
            return selectElement.SelectedOption.Text ?? string.Empty;
        }

        public string InputTaskZipCodeGetText()
        {
            return InputTaskZipCode.GetAttribute("value") ?? string.Empty;
        }

        public int TableTasksGetRowsCount()
        {
            return TableTasks.FindElements(By.XPath("./tbody/tr")).Count;
        }
    }
}
