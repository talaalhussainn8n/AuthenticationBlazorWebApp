using AuthenticationDatabase.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace AuthenticationDatabase.Models;

/// <summary>
///     Beschreibt die Datenstruktur für die Registrierung eines Benutzers, einschließlich Benutzername und Passwort.
/// </summary>
[Table(nameof(RegisterLogin))]
public class RegisterLogin : ModelBase
{
    /// <summary>
    ///     Ruft den Benutzernamen ab oder legt ihn fest.
    /// </summary>
    /// <remarks>Der Benutzername ist erforderlich und darf höchstens 255 Zeichen lang sein.</remarks>
    [Required]
    [DataMember]
    [DataType("nvarchar(255)")]
    [MaxLength(255, ErrorMessage = "Der Benutzername darf nicht länger als 255 Zeichen sein.")]
    public string Benutzername { get; set; }

    /// <summary>
    ///     Ruft das Passwort ab oder legt es fest.
    /// </summary>
    /// <remarks>Vor dem Speichern muss das Passwort gehasht werden; Klartext darf nicht persistiert werden.</remarks>
    [Required]
    [DataMember]
    [DataType("nvarchar(255)")]
    [MaxLength(255, ErrorMessage = "Das Passwort darf nicht länger als 255 Zeichen sein.")]
    public string Passwort { get; set; }
}
