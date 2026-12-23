using System;
using System.Linq;
using Acme.BookStore.Seeding;
using Xunit;

namespace Acme.BookStore;

public class SeedOptionsTests
{
    [Fact]
    public void Passwords_have_no_default_and_demo_data_is_off()
    {
        var options = new SeedOptions();

        Assert.Null(options.AdminPassword);
        Assert.Null(options.ReaderPassword);
        Assert.False(options.DemoData);
    }

    [Fact]
    public void Missing_admin_password_is_invalid_and_names_the_environment_variable()
    {
        var errors = new SeedOptions().Validate();

        var error = Assert.Single(errors);
        Assert.Contains("Seed__AdminPassword", error);
    }

    [Fact]
    public void Placeholder_admin_password_is_invalid_and_the_value_is_not_leaked()
    {
        var options = new SeedOptions { AdminPassword = "change-me-not-a-secret-marker" };

        var error = Assert.Single(options.Validate());

        Assert.Contains("placeholder", error);
        Assert.DoesNotContain("not-a-secret-marker", error);
        var thrown = Assert.Throws<InvalidOperationException>(options.ValidateOrThrow);
        Assert.DoesNotContain("not-a-secret-marker", thrown.Message);
    }

    [Fact]
    public void Reader_password_is_only_required_when_demo_data_is_on()
    {
        Assert.Empty(new SeedOptions { AdminPassword = "Real-Admin-Pw-1!" }.Validate());

        var errors = new SeedOptions { AdminPassword = "Real-Admin-Pw-1!", DemoData = true }.Validate();

        Assert.Contains("Seed__ReaderPassword", Assert.Single(errors));
    }

    [Fact]
    public void Valid_options_pass()
    {
        var options = new SeedOptions { AdminPassword = "Real-Admin-Pw-1!", DemoData = true, ReaderPassword = "Real-Reader-Pw-1!" };

        Assert.Empty(options.Validate());
        options.ValidateOrThrow();
    }
}
