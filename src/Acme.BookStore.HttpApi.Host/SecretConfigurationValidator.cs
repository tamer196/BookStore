using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace Acme.BookStore;

/// <summary>
/// Fails closed when a secret is missing or still the <c>.env.example</c> placeholder (PORT-54, SEC-01/SEC-09).
/// Values are never written to messages; only the configuration key and the environment variable name are.
/// </summary>
public static class SecretConfigurationValidator
{
    public const string PlaceholderPrefix = "change-me";

    public const string StringEncryptionKey = "StringEncryption:DefaultPassPhrase";
    public const string CertificatePassPhraseKey = "OpenIddict:CertificatePassPhrase";
    public const string ConnectionStringKey = "ConnectionStrings:Default";

    /// <summary>
    /// Returns one message per invalid setting (empty when the configuration is valid).
    /// Development: nothing is required (ABP's development certificate and built-in string-encryption default are used).
    /// Any other environment: both secrets are required and must not be the placeholder.
    /// </summary>
    public static IReadOnlyList<string> Validate(IConfiguration configuration, bool isDevelopment)
    {
        var errors = new List<string>();
        if (isDevelopment)
        {
            return errors;
        }

        Check(configuration, StringEncryptionKey, errors);
        Check(configuration, CertificatePassPhraseKey, errors);
        CheckConnectionString(configuration, errors);
        return errors;
    }

    /// <summary>Throws <see cref="InvalidOperationException"/> with a clear message listing every invalid setting.</summary>
    public static void ValidateOrThrow(IConfiguration configuration, bool isDevelopment)
    {
        var errors = Validate(configuration, isDevelopment);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                "Invalid secret configuration: " + string.Join("; ", errors) +
                ". Set the environment variables (see .env.example and README > Configuration).");
        }
    }

    /// <summary>The database connection string is deployment configuration (no developer-machine default is committed).</summary>
    private static void CheckConnectionString(IConfiguration configuration, List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(configuration[ConnectionStringKey]))
        {
            errors.Add($"{ConnectionStringKey} is missing (environment variable ConnectionStrings__Default)");
        }
    }

    private static void Check(IConfiguration configuration, string key, List<string> errors)
    {
        var envName = key.Replace(":", "__", StringComparison.Ordinal);
        var value = configuration[key];

        if (string.IsNullOrWhiteSpace(value))
        {
            errors.Add($"{key} is missing (environment variable {envName})");
        }
        else if (value.Trim().StartsWith(PlaceholderPrefix, StringComparison.OrdinalIgnoreCase))
        {
            errors.Add($"{key} is still the .env.example placeholder (environment variable {envName})");
        }
    }
}
