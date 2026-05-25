using Shouldly;
using UiTests.PageObjectModels.Main.ConstituentLookUp;
using UiTests.Services;
using Xunit;

namespace UiTests.Steps.Basic
{
    public class ConstituentLookUpPageSteps : StepsBase
    {
        private ConstituentLookUpPageObject _constituentLookUpPageObject;

        public ConstituentLookUpPageSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _constituentLookUpPageObject = new ConstituentLookUpPageObject(driverProvider, output);
        }

        #region Given
        #endregion

        #region When
        public void WhenConstituentSearch(string searchBy, string searchText)
        {
            _constituentLookUpPageObject.SelectSearchBySelectByText(searchBy);
            _constituentLookUpPageObject.InputTextSearchEnter(searchText);
            _constituentLookUpPageObject.ButtonSearchClick();
        }

        public void WhenSetSelectSearchByTo(string searchBy)
        {
            _constituentLookUpPageObject.SelectSearchBySelectByText(searchBy);
        }

        public void WhenClearAndSendCharactersToSearchInput(string searchText)
        {
            _constituentLookUpPageObject.InputTextSearchEnter(searchText);
        }

        public void WhenButtonFiltersClick()
        {
            _constituentLookUpPageObject.ButtonFiltersClick();
        }

        public void WhenFilterStatusSet(List<Tuple<string, bool>> labelsSetup)
        {
            _constituentLookUpPageObject.ButtonFilterStatusClick();
            foreach (var labelSetup in labelsSetup)
            {
                _constituentLookUpPageObject.LabelCheckboxFilterStatusSet(labelSetup.Item1, labelSetup.Item2);
            }

            _constituentLookUpPageObject.ButtonFilterStatusClick();
        }

        public void WhenFilterTicketSourceSet(List<Tuple<string, bool>> labelsSetup)
        {
            _constituentLookUpPageObject.ButtonFilterTicketSourceClick();
            foreach (var labelSetup in labelsSetup)
            {
                _constituentLookUpPageObject.LabelCheckboxFilterTicketSourceSet(labelSetup.Item1, labelSetup.Item2);
            }

            _constituentLookUpPageObject.ButtonFilterTicketSourceClick();
        }

        public void WhenFilterPaymentMethodSet(List<Tuple<string, bool>> labelsSetup)
        {
            _constituentLookUpPageObject.ButtonFilterPaymentMethodClick();
            foreach (var labelSetup in labelsSetup)
            {
                _constituentLookUpPageObject.LabelCheckboxFilterPaymentMethodSet(labelSetup.Item1, labelSetup.Item2);
            }

            _constituentLookUpPageObject.ButtonFilterPaymentMethodClick();
        }

        public void WhenFilterPrizeEligibilitySet(List<Tuple<string, bool>> labelsSetup)
        {
            _constituentLookUpPageObject.ButtonFilterPrizeEligibilityClick();
            foreach (var labelSetup in labelsSetup)
            {
                _constituentLookUpPageObject.LabelCheckboxFilterPrizeEligibilitySet(labelSetup.Item1, labelSetup.Item2);
            }

            _constituentLookUpPageObject.ButtonFilterPrizeEligibilityClick();
        }

        public void WhenFilterPurchaseDateSet(string purchaseDate)
        {
            _constituentLookUpPageObject.InputPurchaseDateFilterEnter(purchaseDate);
        }

        public void WhenApplyFilters()
        {
            _constituentLookUpPageObject.ButtonApplyFiltersClick();
        }

        public void WhenClearFilters()
        {
            _constituentLookUpPageObject.ButtonClearFiltersClick();
        }

        public void WhenViewConstituent(string columnName, string columnValue)
        {
            _constituentLookUpPageObject.TableConstituentsViewConstituentClick(columnName, columnValue);
        }
        #endregion

        #region Then
        public void ThenSearchInputIsEqualTo(string expectedValue)
        {
            _constituentLookUpPageObject.InputTextSearchGetValue().ShouldBe(expectedValue);
        }

        public void ThenConstituentsTableRowsCountIsEqualTo(int count)
        {
            _constituentLookUpPageObject.TableConstituentsGetRowsCount().ShouldBe(count);
        }

        public void ThenConstituentsTableRowDataIsEqualTo(int row, List<string> rowData)
        {
            for (int i = 0; i < rowData.Count; i++)
            {
                _constituentLookUpPageObject.TableConstituentsGetRowColumnValue(row, i + 1).ShouldBe(rowData[i]);
            }
        }

        public void ThenConstituentsTableRecordColumnIsEqualTo(int row, string columnName, string expectedValue)
        {
            _constituentLookUpPageObject.TableConstituentsGetRowColumnValue(row, columnName).ShouldBe(expectedValue);
        }

        public void ThenConstituentsTableRecordColumnIsEqualToOneOf(int row, string columnName, List<string> expectedValues)
        {
            string actualValue = _constituentLookUpPageObject.TableConstituentsGetRowColumnValue(row, columnName);
            actualValue.ShouldBeOneOf(expectedValues.ToArray());
        }

        public void ThenConstituentsTableRecordColumnContains(int row, string columnName, string expectedValue)
        {
            _constituentLookUpPageObject.TableConstituentsGetRowColumnValue(row, columnName).ShouldContain(expectedValue);
        }

        public void ThenConstituentsTableAllDisplayedRecordsColumnContains(string columnName, string expectedValue)
        {
            int rowsCount = _constituentLookUpPageObject.TableConstituentsGetRowsCount();
            for (int i = 1; i <= rowsCount; i++)
            {
                _constituentLookUpPageObject.TableConstituentsGetRowColumnValue(i, columnName).ShouldContain(expectedValue);
            }
        }

        public void ThenConstituentsTableContainsRecords(bool expected)
        {
            int rowsCount = _constituentLookUpPageObject.TableConstituentsGetRowsCount();

            if (expected)
            {
                rowsCount.ShouldBeGreaterThanOrEqualTo(1);
            }
            else
            {
                rowsCount.ShouldBe(0);
            }
        }

        public void ThenConstituentsTableDisplayed(bool expected)
        {
            _constituentLookUpPageObject.TableConstituentsDisplayed.ShouldBe(expected);
        }

        public void ThenConstituentsTableContainsRecordWithColumnValue(string columnName, string expectedValue)
        {
            int rowsCount = _constituentLookUpPageObject.TableConstituentsGetRowsCount();
            bool recordFound = false;
            for (int i = 1; i <= rowsCount; i++)
            {
                if (_constituentLookUpPageObject.TableConstituentsGetRowColumnValue(i, columnName) == expectedValue)
                {
                    recordFound = true;
                    break;
                }
            }

            recordFound.ShouldBeTrue();
        }

        public void ThenTextDisplayedExists(string displayed, string total, bool expected = true)
        {
            CommonPageObject.TextDisplayedExact($"Displayed {displayed}/{total}").ShouldBe(expected);
        }
        #endregion
    }
}
