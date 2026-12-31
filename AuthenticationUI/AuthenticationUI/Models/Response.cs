using AuthenticationDatabase.Base;

/// <summary>
///     Enthält die Antwort.
/// </summary>
public class Response<T>
where T : ModelBase
{
    /// <summary>
    ///     Ruft die Nachricht zum Ergebnis der Anmeldung ab oder legt sie fest.
    /// </summary>
    public required string Message { get; set; }

    /// <summary>
    ///     Ruft das Payload ab, auf das sich die Antwort bezieht, oder legt es fest.
    /// </summary>
    public required T Payload { get; set; }
}