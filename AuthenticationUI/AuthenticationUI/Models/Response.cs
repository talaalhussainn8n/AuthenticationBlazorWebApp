using AuthenticationDatabase.Base;
using System.Runtime.Serialization;

/// <summary>
///     Enthält die Antwort auf eine Login-Anfrage.
/// </summary>
public class Response<T>
where T : ModelBase
{
    /// <summary>
    ///     Ruft die Nachricht zum Ergebnis der Anmeldung ab oder legt sie fest.
    /// </summary>
    [DataMember]
    public required string Message { get; set; }

    /// <summary>
    ///     Ruft das Payload ab, auf das sich die Antwort bezieht, oder legt es fest.
    /// </summary>
    [DataMember]
    public required T Payload { get; set; }
}