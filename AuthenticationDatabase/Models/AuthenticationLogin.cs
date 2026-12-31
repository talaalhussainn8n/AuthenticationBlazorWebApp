using AuthenticationData;

namespace AuthenticationDatabase.Models;

public class AuthenticationLogin : Login
{
    public AuthenticationLogin(string name, string emailAdresse, string telephonenummer, string pasword, string benutzer) 
        : base(name, emailAdresse, telephonenummer, pasword, benutzer)
    {
    }
}
