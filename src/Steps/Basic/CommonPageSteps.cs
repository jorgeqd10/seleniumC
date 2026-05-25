using OpenQA.Selenium;
using Shouldly;
using UiTests.Infrastructure.Selenium.Extensions;
using UiTests.PageObjectModels;
using UiTests.PageObjectModels.Main.ConstituentLookUp;
using UiTests.Services;
using Xunit;
using Xunit.v3;

namespace UiTests.Steps.Basic
{
    public class CommonPageSteps : StepsBase
    {
        private readonly CommonPageObject _commonPageObject;
        public CommonPageSteps(IDriverProvider driverProvider, ITestOutputHelper output)
            : base(driverProvider, output)
        {
            _commonPageObject = new CommonPageObject(driverProvider, output);
        }

        #region When
        public void WhenCloseAllPopupStatus()
        {
            CommonPageObject.PopupStatusButtonCloseWaitForDisplayed();

            while (CommonPageObject.PopupStatusButtonCloseDisplayed())
            {
                CommonPageObject.PopupStatusButtonCloseClick();

                // Had to insert this sleep here because popup status is slowly moving down after click, so another close trigger would be triggered
                // on moving popup and that was causing an error to be thrown
                Thread.Sleep(500);
            }
        }

        public void WhenClickCloseButton()
        {
            CommonPageObject.ButtonCloseClick();
        }

        public void WhenClosePopupStatus()
        {
            _commonPageObject.PopupStatusButtonCloseClick();
        }
        #endregion

        #region Then
        public void ThenPopupStatusMessageShouldBe(string expectedMessage)
        {
            var actualMessage = _commonPageObject.PopupStatusTextMessageGetText();
            actualMessage.ShouldBe(expectedMessage);
        }

        public void ThenPopupStatusTitleShouldBe(string expectedTitle)
        {
            _commonPageObject.PopupStatusTextTitleWaitForDisplayed();
            _commonPageObject.PopupStatusTextTitleGetText().ShouldBe(expectedTitle);
        }

        #endregion
        public void ThenPopupWarningMessageQuestionShouldBe(string expectedWrnQuestion)
        {
            _commonPageObject.PopupWarningMesssageQuestionGetText().ShouldBe(expectedWrnQuestion);
        }

        public void ThenPopupWarningMessageDescriptionShouldBe(string expectedWrnDescription)
        {
            _commonPageObject.PopupWarningMesssageDescriptionGetText().ShouldBe(expectedWrnDescription);
        }

        public void ThenErrorMessageShouldBeDisplayed(string expectedErrorMessage, bool isDisplayed = true)
        {
            _commonPageObject.ErrorMessageDisplayed(expectedErrorMessage)
                .ShouldBe(isDisplayed, $"Expected error message '{expectedErrorMessage}' display state was {isDisplayed}, but was expected to be {isDisplayed}");
        }

        public void ThenPopupSpecificTitleTextShouldBeDisplayed(string expectedMessage, bool isDisplayed = true)
        {
            _commonPageObject.PopupSpecificTitleTextDisplayed(expectedMessage)
                .ShouldBe(isDisplayed, $"Expected error message '{expectedMessage}' display state was {isDisplayed}, but was expected to be {isDisplayed}");
        }

        public void ThenPopupShouldDisappear(string expectedMessage)
        {
            bool disappeared = _commonPageObject.WaitForPopupToDisappear(expectedMessage, 3);
            disappeared.ShouldBe(true, $"Popup with message '{expectedMessage}' did not disappear within 3 seconds");
        }

        public void ThenPopupButtonCancelClick()
        {
            _commonPageObject.PopupButtonCancelClick();
        }
    }
}
