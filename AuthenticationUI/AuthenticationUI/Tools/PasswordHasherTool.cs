using Microsoft.AspNetCore.Identity;

namespace AuthenticationUI.Tools;

/// <summary>
///     Hasht Passwörter sicher und überprüft eingegebene Passwörter anhand des gespeicherten Hashs.
/// </summary>
public static class PasswordHasherTool
{
    private static readonly PasswordHasher<object> _passwordHasher = new();
    private static readonly object _hashingContext = new();

    /// <summary>
    ///     Erstellt einen sicheren Hash für ein Passwort.
    /// </summary>
    /// <param name="password">Das Passwort im Klartext.</param>
    /// <returns>Der Hash, der anstelle des Klartextpassworts gespeichert werden soll.</returns>
    /// <exception cref="ArgumentNullException">Wird ausgelöst, wenn <paramref name="password"/> null ist.</exception>
    public static string HashPassword(string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        return _passwordHasher.HashPassword(_hashingContext, password);
    }

    /// <summary>
    ///     Vergleicht ein eingegebenes Passwort mit einem zuvor gespeicherten Hash.
    /// </summary>
    /// <param name="passwordHash">Der gespeicherte Passwort-Hash.</param>
    /// <param name="password">Das zu überprüfende Passwort im Klartext.</param>
    /// <returns>
    /// <see cref="PasswordVerificationResult.Failed"/>, wenn das Passwort nicht übereinstimmt;
    /// andernfalls <see cref="PasswordVerificationResult.Success"/> oder
    /// <see cref="PasswordVerificationResult.SuccessRehashNeeded"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Wird ausgelöst, wenn <paramref name="passwordHash"/> oder <paramref name="password"/> null ist.
    /// </exception>
    public static PasswordVerificationResult VerifyPassword(string passwordHash, string password)
    {
        ArgumentNullException.ThrowIfNull(passwordHash);
        ArgumentNullException.ThrowIfNull(password);

        return _passwordHasher.VerifyHashedPassword(_hashingContext, passwordHash, password);
    }
}
