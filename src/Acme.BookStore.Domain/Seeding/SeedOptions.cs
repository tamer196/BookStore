using System;
using System.Collections.Generic;

namespace Acme.BookStore.Seeding;

/// <summary>
/// Settings of the data seed (configuration section <c>Seed</c>, environment variables <c>Seed__*</c>).
/// Nothing here has a usable default password: they come from the environment and must not be the
/// <c>.env.example</c> placeholder (PORT-35, NFR-SEC-1). Demo data and users are off unless asked for (ADR-015).
/// </summary>
public class SeedOptions
{
    public const string SectionName = "Seed";
    public const string PlaceholderPrefix = "change-me";

    /// <summary>E-mail of the administrator created by the seed.</summary>
    public string AdminEmail { get; set; } = "admin@example.com";

    /// <summary>Password of the administrator. Required, never defaulted.</summary>
    public string? AdminPassword { get; set; }

    /// <summary>Seeds invented authors and books and a read-only user. Off by default.</summary>
    public bool DemoData { get; set; }

    /// <summary>E-mail of the read-only demo user (only used when <see cref="DemoData"/> is on).</summary>
    public string ReaderEmail { get; set; } = "reader@example.com";

    /// <summary>Password of the read-only demo user. Required when <see cref="DemoData"/> is on.</summary>
    public string? ReaderPassword { get; set; }

    /// <summary>One message per invalid setting (empty when valid). Values are never included.</summary>
    public IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();
        Check(AdminPassword, "Seed:AdminPassword", "Seed__AdminPassword", errors);
        if (DemoData)
        {
            Check(ReaderPassword, "Seed:ReaderPassword", "Seed__ReaderPassword", errors);
        }

        return errors;
    }

    /// <summary>Throws with a clear message when a required seed setting is missing or still a placeholder.</summary>
    public void ValidateOrThrow()
    {
        var errors = Validate();
        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                "Invalid seed configuration: " + string.Join("; ", errors) +
                ". Set the environment variables (see .env.example and README > Configuration).");
        }
    }

    private static void Check(string? value, string key, string envName, List<string> errors)
    {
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
