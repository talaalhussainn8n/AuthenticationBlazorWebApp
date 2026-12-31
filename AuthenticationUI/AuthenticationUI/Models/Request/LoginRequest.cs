using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace AuthenticationUI.Models.Request;

/// <summary>
///     Enthält die Anmeldedaten, die für eine Login-Anfrage benötigt werden.
/// </summary>
public class LoginRequest
{
    /// <summary>
    ///     Ruft den Benutzernamen für die Anmeldung ab oder legt ihn fest.
    /// </summary>
    [Required]
    [DataMember]
    public required string Username { get; set; }

    /// <summary>
    ///     Ruft das eingegebene Passwort für die Anmeldung ab oder legt es fest.
    /// </summary>
    /// <remarks>Das Passwort darf nicht protokolliert oder im Klartext gespeichert werden.</remarks>
    [Required]
    [DataMember]
    public required string Password { get; set; }
}
