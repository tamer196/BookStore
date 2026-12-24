using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Acme.BookStore.Authors;
using Acme.BookStore.Books;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.PermissionManagement;

namespace Acme.BookStore.Seeding;

/// <summary>
/// Seeds the invented demo catalogue and a read-only user (ADR-015: only when <c>Seed__DemoData=true</c>).
/// Idempotent: does nothing when books already exist, and never overwrites an existing user.
/// </summary>
public class BookStoreDemoDataSeeder : ITransientDependency
{
    public const string ReaderRoleName = "reader";

    /// <summary>Must equal <c>BookStorePermissions.Books.Default</c> (guarded by a test in Application.Tests).</summary>
    public const string BooksViewPermission = "BookStore.Books";

    /// <summary>Must equal <c>BookStorePermissions.Authors.Default</c> (guarded by a test in Application.Tests).</summary>
    public const string AuthorsViewPermission = "BookStore.Authors";

    private readonly IRepository<Book, Guid> _bookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly AuthorManager _authorManager;
    private readonly IdentityUserManager _userManager;
    private readonly IdentityRoleManager _roleManager;
    private readonly IPermissionManager _permissionManager;
    private readonly ILogger<BookStoreDemoDataSeeder> _logger;

    public BookStoreDemoDataSeeder(
        IRepository<Book, Guid> bookRepository,
        IAuthorRepository authorRepository,
        AuthorManager authorManager,
        IdentityUserManager userManager,
        IdentityRoleManager roleManager,
        IPermissionManager permissionManager,
        ILogger<BookStoreDemoDataSeeder> logger)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
        _authorManager = authorManager;
        _userManager = userManager;
        _roleManager = roleManager;
        _permissionManager = permissionManager;
        _logger = logger;
    }

    public async Task SeedAsync(SeedOptions options)
    {
        await SeedCatalogueAsync();
        await SeedReaderAsync(options);
    }

    private async Task SeedCatalogueAsync()
    {
        if (await _bookRepository.GetCountAsync() > 0)
        {
            return;
        }

        var authorIds = new Dictionary<string, Guid>();
        foreach (var demo in DemoCatalogue.Authors)
        {
            var author = await _authorRepository.InsertAsync(
                await _authorManager.CreateAsync(demo.Name, demo.BirthDate, demo.ShortBio), autoSave: true);
            authorIds[demo.Name] = author.Id;
        }

        foreach (var demo in DemoCatalogue.Books)
        {
            await _bookRepository.InsertAsync(
                new Book
                {
                    AuthorId = authorIds[demo.Author],
                    Name = demo.Name,
                    Type = demo.Type,
                    PublishDate = demo.PublishDate,
                    Price = demo.Price
                },
                autoSave: true);
        }

        _logger.LogInformation("Seeded {Authors} demo authors and {Books} demo books.",
            DemoCatalogue.Authors.Count, DemoCatalogue.Books.Count);
    }

    private async Task SeedReaderAsync(SeedOptions options)
    {
        if (await _roleManager.FindByNameAsync(ReaderRoleName) == null)
        {
            CheckErrors(await _roleManager.CreateAsync(new IdentityRole(Guid.NewGuid(), ReaderRoleName)));
        }

        // View only: the role is granted the Books and Authors view permissions and nothing else.
        await _permissionManager.SetForRoleAsync(ReaderRoleName, BooksViewPermission, true);
        await _permissionManager.SetForRoleAsync(ReaderRoleName, AuthorsViewPermission, true);

        if (await _userManager.FindByNameAsync("reader") != null)
        {
            return;
        }

        var user = new IdentityUser(Guid.NewGuid(), "reader", options.ReaderEmail);
        CheckErrors(await _userManager.CreateAsync(user, options.ReaderPassword!, validatePassword: true));
        CheckErrors(await _userManager.AddToRoleAsync(user, ReaderRoleName));
        _logger.LogWarning("Demo read-only user '{User}' was seeded. Never expose a stack seeded with demo data.", options.ReaderEmail);
    }

    private static void CheckErrors(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException("Seeding failed: " + string.Join("; ", result.Errors.Select(e => e.Code)));
        }
    }
}
