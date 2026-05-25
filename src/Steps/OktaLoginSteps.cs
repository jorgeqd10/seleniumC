using UiTests.PageObjectModels;
using UiTests.Services;
using Xunit;

namespace UiTests.Steps
{
    public class OktaLoginSteps : StepsBase
    {
        private readonly OktaLoginPageObject _oktaLoginPageObject;
        private readonly IUsersRegister _usersRegister;

        public OktaLoginSteps(IDriverProvider driverProvider, ITestOutputHelper output, IUsersRegister usersRegister)
            : base(driverProvider, output)
        {
            _usersRegister = usersRegister;
            _oktaLoginPageObject = new OktaLoginPageObject(driverProvider, output);
        }

        #region Given
        #endregion

        #region When
        public void WhenLogin(string user)
        {
            _oktaLoginPageObject.InputTextUserEnter(_usersRegister.GetLogin(user));
            _oktaLoginPageObject.ButtonUserNextClick();
            _oktaLoginPageObject.ButtonPasswordSelectClick();
            _oktaLoginPageObject.InputTextPasswordEnter(_usersRegister.GetPassword(user));
            _oktaLoginPageObject.ButtonPasswordVerifyClick();
        }
        #endregion

        #region Then
        #endregion
    }
}
