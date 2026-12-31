using AuthenticationDatabase.Models;
using AuthenticationUI.Models;

namespace AuthenticationUI.Tools;

public static class Mapper
{
    public static RegisterLogin CreateRegisterLogin(LoginRequest loginRequest)
    {
        return new RegisterLogin
        {
            Benutzername = loginRequest.Username,
            Passwort = PasswordHasherTool.HashPassword(loginRequest.Password),
        };
    }
}
