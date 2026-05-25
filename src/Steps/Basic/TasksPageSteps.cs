using System.Reflection.Emit;
using OpenQA.Selenium;
using Shouldly;
using UiTests.PageObjectModels;
using UiTests.PageObjectModels.Main;
using UiTests.PageObjectModels.Main.ConstituentLookUp;
using UiTests.Services;
using Xunit;
using Xunit.v3;

namespace UiTests.Steps.Basic
{
    public class TasksPageSteps : StepsBase
    {
        private readonly TasksWidgetPageObject _tasksWidgetPageObject;

        public TasksPageSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _tasksWidgetPageObject = new TasksWidgetPageObject(driverProvider, output);
        }

        #region When
        public void WhenButtonCreateTasksClick()
        {
            _tasksWidgetPageObject.ButtonCreateTasksClick();
        }

        public void WhenPopulateTaskContact(
            string? phoneNumber = null,
            string? existingConstituent = null,
            string? prefix = null,
            string? firstName = null,
            string? lastName = null,
            string? suffix = null,
            string? email = null,
            string? address = null,
            string? city = null,
            string? state = null,
            string? zipCode = null,
            string? typeTask = null,
            string? comment = null)
        {
            if (phoneNumber != null)
            {
                _tasksWidgetPageObject.InputPhoneNumberEnter(phoneNumber);
                Thread.Sleep(2000);
                if (existingConstituent != null)
                {
                    var xpath = XPathConfig.GetValue("Main:Widgets:Tasks:ButtonExistingConstituent")
                        .Replace("TOKEN_EXISTING_CONSTITUENT", existingConstituent);
                    System.Diagnostics.Debug.WriteLine($"XPath to search: {xpath}");
                    try
                    {
                        var element = WebDriver.FindElement(By.XPath(xpath));
                        element.Click();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
                else if (_tasksWidgetPageObject.ButtonNewConstituentDisplayed)
                {
                    _tasksWidgetPageObject.ButtonNewConstituentClick();
                }
            }

            if (prefix != null)
            {
                _tasksWidgetPageObject.SelectPrefixByText(prefix);
            }

            if (firstName != null)
            {
                _tasksWidgetPageObject.InputFirstNameEnter(firstName);
            }

            if (lastName != null)
            {
                _tasksWidgetPageObject.InputLastNameEnter(lastName);
            }

            if (suffix != null)
            {
                _tasksWidgetPageObject.SelectSuffixByText(suffix);
            }

            if (email != null)
            {
                _tasksWidgetPageObject.InputEmailEnter(email);
            }

            if (address != null)
            {
                _tasksWidgetPageObject.InputAddressEnter(address);
            }

            if (city != null)
            {
                _tasksWidgetPageObject.InputCityEnter(city);
            }

            if (state != null)
            {
                _tasksWidgetPageObject.SelectStateByText(state);
            }

            if (zipCode != null)
            {
                _tasksWidgetPageObject.InputZipCodeEnter(zipCode);
            }

            if (typeTask != null)
            {
                _tasksWidgetPageObject.SelectTypeofTaskSelectByText(typeTask);
            }

            if (comment != null)
            {
                _tasksWidgetPageObject.TextareaCommentEnter(comment);
            }
        }

        public void WhenButtonCreateTaskClick()
        {
            _tasksWidgetPageObject.ButtonCreateTaskClick();
        }

        public void WhenButtonExpandTasksClick()
        {
            _tasksWidgetPageObject.ButtonExpandTasksClick();
        }

        public void WhenViewTaskClick(string columnName, string columnValue)
        {
            _tasksWidgetPageObject.TableConstituentsViewTaskClick(columnName, columnValue);
        }

        public void WhenTaskSearch(string searchBy, string? searchText)
        {
            _tasksWidgetPageObject.SelectSearchBySelectByText(searchBy);
            _tasksWidgetPageObject.InputSearchEnter(searchText);
            _tasksWidgetPageObject.ButtonSearchClick();
        }

        public void WhenConstituentIsSelectedDataAutoFilled(
            string? expectedTaskPrefixText = null,
            string? expectedFirstNameText = null,
            string? expectedLastNameText = null,
            string? expectedSuffixText = null,
            string? expectedEmailText = null,
            string? expectedAddressText = null,
            string? expectedCityText = null,
            string? expectedStateText = null,
            string? expectedZipCodeText = null)
        {
            if (expectedTaskPrefixText != null)
            {
                _tasksWidgetPageObject.SelectTaskPrefixGetText().ShouldBe(expectedTaskPrefixText);
            }

            if (expectedFirstNameText != null)
            {
                _tasksWidgetPageObject.InputTaskFirstNameGetText().ShouldBe(expectedFirstNameText);
            }

            if (expectedLastNameText != null)
            {
                _tasksWidgetPageObject.InputTaskLastNameGetText().ShouldBe(expectedLastNameText);
            }

            if (expectedSuffixText != null)
            {
                _tasksWidgetPageObject.SelectTaskSuffixGetText().ShouldBe(expectedSuffixText);
            }

            if (expectedEmailText != null)
            {
                _tasksWidgetPageObject.InputTaskEmailGetText().ShouldBe(expectedEmailText);
            }

            if (expectedAddressText != null)
            {
                _tasksWidgetPageObject.InputTaskAddressGetText().ShouldBe(expectedAddressText);
            }

            if (expectedCityText != null)
            {
                _tasksWidgetPageObject.InputTaskCityGetText().ShouldBe(expectedCityText);
            }

            if (expectedStateText != null)
            {
                _tasksWidgetPageObject.SelectTaskStateGetText().ShouldBe(expectedStateText);
            }

            if (expectedZipCodeText != null)
            {
                _tasksWidgetPageObject.InputTaskZipCodeGetText().ShouldBe(expectedZipCodeText);
            }
        }

        #endregion

        #region Then
        public void ThenCallBackDisplayedonTableNew()
        {
            _tasksWidgetPageObject.VerifyNewTableTypeColumnValue();
        }

        public void ThenEnterTaskComment(string comment)
        {
            _tasksWidgetPageObject.TextareaCommentEnter(comment);
        }

        public void ThenButtonCreateATaskClick()
        {
            _tasksWidgetPageObject.ButtonCreateATaskClick();
        }

        public void ThenTasksTableRowsCountIsEqualTo(int count)
        {
            _tasksWidgetPageObject.TableTasksGetRowsCount().ShouldBe(count);
        }
        #endregion
    }
}
