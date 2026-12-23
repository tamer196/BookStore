using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace Acme.BookStore;

public class SecretConfigurationValidatorTests
{
    private const string Good1 = "a-real-string-encryption-pass-phrase";
    private const string Good2 = "a-real-certificate-pass-phrase";
    private const string Conn = "Server=db;Database=BookStore;User Id=sa;Password=x;TrustServerCertificate=true";

    private static IConfiguration Config(params (string Key, string? Value)[] values)
    {
        var dict = new Dictionary<string, string?>();
        foreach (var (key, value) in values)
        {
            dict[key] = value;
        }

        return new ConfigurationBuilder().AddInMemoryCollection(dict).Build();
    }

    [Fact]
    public void Production_with_both_values_set_is_valid()
    {
        var config = Config(
            (SecretConfigurationValidator.StringEncryptionKey, Good1),
            (SecretConfigurationValidator.CertificatePassPhraseKey, Good2),
            (SecretConfigurationValidator.ConnectionStringKey, Conn));

        Assert.Empty(SecretConfigurationValidator.Validate(config, isDevelopment: false));
        SecretConfigurationValidator.ValidateOrThrow(config, isDevelopment: false);
    }

    [Fact]
    public void Development_needs_no_values()
    {
        Assert.Empty(SecretConfigurationValidator.Validate(Config(), isDevelopment: true));
        Assert.Empty(SecretConfigurationValidator.Validate(
            Config((SecretConfigurationValidator.StringEncryptionKey, "")), isDevelopment: true));
    }

    [Fact]
    public void Production_missing_both_values_reports_both_with_environment_variable_names()
    {
        var ex = Assert.Throws<InvalidOperationException>(
            () => SecretConfigurationValidator.ValidateOrThrow(Config(), isDevelopment: false));

        Assert.Contains("StringEncryption__DefaultPassPhrase", ex.Message);
        Assert.Contains("OpenIddict__CertificatePassPhrase", ex.Message);
        Assert.Contains("ConnectionStrings__Default", ex.Message);
    }

    [Fact]
    public void Production_missing_connection_string_fails_and_names_the_environment_variable()
    {
        var config = Config(
            (SecretConfigurationValidator.StringEncryptionKey, Good1),
            (SecretConfigurationValidator.CertificatePassPhraseKey, Good2));

        var error = Assert.Single(SecretConfigurationValidator.Validate(config, isDevelopment: false));

        Assert.Contains("ConnectionStrings__Default", error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Production_empty_string_encryption_value_fails(string? value)
    {
        var config = Config(
            (SecretConfigurationValidator.StringEncryptionKey, value),
            (SecretConfigurationValidator.CertificatePassPhraseKey, Good2),
            (SecretConfigurationValidator.ConnectionStringKey, Conn));

        var errors = SecretConfigurationValidator.Validate(config, isDevelopment: false);

        var error = Assert.Single(errors);
        Assert.Contains("StringEncryption__DefaultPassPhrase", error);
    }

    [Theory]
    [InlineData("change-me")]
    [InlineData("change-me-with-a-long-random-value")]
    [InlineData("CHANGE-ME-uppercase")]
    public void Production_placeholder_certificate_value_fails(string placeholder)
    {
        var config = Config(
            (SecretConfigurationValidator.StringEncryptionKey, Good1),
            (SecretConfigurationValidator.CertificatePassPhraseKey, placeholder),
            (SecretConfigurationValidator.ConnectionStringKey, Conn));

        var errors = SecretConfigurationValidator.Validate(config, isDevelopment: false);

        var error = Assert.Single(errors);
        Assert.Contains("OpenIddict__CertificatePassPhrase", error);
        Assert.Contains("placeholder", error);
    }

    [Fact]
    public void Error_messages_never_contain_the_configured_value()
    {
        var config = Config(
            (SecretConfigurationValidator.StringEncryptionKey, "change-me-super-secret-value"),
            (SecretConfigurationValidator.CertificatePassPhraseKey, ""));

        var ex = Assert.Throws<InvalidOperationException>(
            () => SecretConfigurationValidator.ValidateOrThrow(config, isDevelopment: false));

        Assert.DoesNotContain("super-secret-value", ex.Message);
    }
}
