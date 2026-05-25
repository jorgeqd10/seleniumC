namespace UiTests.Services
{
    public interface IUsersRegister
    {
        string GetLogin(string user);
        string GetPassword(string user);
    }
}
