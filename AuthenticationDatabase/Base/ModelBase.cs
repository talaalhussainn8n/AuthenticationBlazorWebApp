using System.ComponentModel.DataAnnotations;

namespace AuthenticationDatabase.Base;

/// <summary>
///     Stellt gemeinsame Eigenschaften für Datenbankmodelle bereit.
/// </summary>
public class ModelBase
{
    /// <summary>
    ///     Ruft die eindeutige ID des Modells ab oder legt sie fest.
    /// </summary>
    [Key]
    public Guid Id { get; set; }

    /// <summary>
    ///     Ruft den Zeitpunkt ab, an dem der Datensatz erstellt wurde, oder legt ihn fest.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    ///     Ruft den Zeitpunkt der letzten Änderung des Datensatzes ab oder legt ihn fest.
    /// </summary>
    public DateTime ModifiedAt { get; set; }

    /// <summary>
    ///     Ruft den Wert zur Erkennung nebenläufiger Änderungen ab oder legt ihn fest.
    /// </summary>
    public byte[] Concurrency { get; set; }
}
