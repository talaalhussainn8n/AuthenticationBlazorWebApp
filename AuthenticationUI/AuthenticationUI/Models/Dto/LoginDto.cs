using System.Runtime.Serialization;

namespace AuthenticationUI.Models.Dto;

/// <summary>
///     Enthält die Daten, die für eine Anmeldung benötigt werden.
/// </summary>
public class LoginDto
{
    /// <summary>
    ///     Ruft die ID des Benutzers ab oder legt sie fest.
    /// </summary>
    [DataMember]
    public Guid Id { get; set; }

    /// <summary>
    ///     Ruft den Benutzernamen für die Anmeldung ab oder legt ihn fest.
    /// </summary>
    [DataMember]
    public required string Benutzername { get; set; }

    /// <summary>
    ///     Ruft das eingegebene Passwort für die Anmeldung ab oder legt es fest.
    /// </summary>
    [DataMember]
    public required string Passwort { get; set; }
}
