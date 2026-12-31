using System.Runtime.Serialization;

namespace AuthenticationUI.Models;

/// <summary>
///     Enthält die Anmeldedaten, die für eine Login-Anfrage benötigt werden.
/// </summary>
public class LoginRequest
{
    /// <summary>
    ///     Ruft den Benutzernamen für die Anmeldung ab oder legt ihn fest.
    /// </summary>
    [DataMember]
    public required string Username { get; set; }

    /// <summary>
    ///     Ruft das eingegebene Passwort für die Anmeldung ab oder legt es fest.
    /// </summary>
    /// <remarks>Das Passwort darf nicht protokolliert oder im Klartext gespeichert werden.</remarks>
    [DataMember]
    public required string Password { get; set; }
}
