using System;
using System.Linq;
using System.Threading.Tasks;
using Acme.BookStore.Authors;
using Acme.BookStore.Books;
using Acme.BookStore.Permissions;
using Acme.BookStore.Seeding;
using Microsoft.Extensions.Options;
using Shouldly;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Xunit;

namespace Acme.BookStore.Seeding;

/* PORT-35: the demo seed (>= 10 authors, >= 30 books of several types, a read-only user on example.com),
 * and ADR-015: nothing is seeded unless Seed__DemoData is on. */
public abstract class BookStoreDemoSeedTests<TStartupModule> : BookStoreApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private const string ReaderPassword = "Reader-Pw-1!x";

    private readonly IRepository<Book, Guid> _books;
    private readonly IAuthorRepository _authors;
    private readonly IdentityUserManager _users;
    private readonly IPermissionManager _permissions;
    private readonly BookStoreDemoDataSeeder _seeder;

    protected BookStoreDemoSeedTests()
    {
        _books = GetRequiredService<IRepository<Book, Guid>>();
        _authors = GetRequiredService<IAuthorRepository>();
        _users = GetRequiredService<IdentityUserManager>();
        _permissions = GetRequiredService<IPermissionManager>();
        _seeder = GetRequiredService<BookStoreDemoDataSeeder>();
    }

    private static SeedOptions DemoOptions() => new()
    {
        AdminPassword = "Admin-Pw-1!xyz",
        DemoData = true,
        ReaderPassword = ReaderPassword
    };

    [Fact]
    public void Books_view_permission_name_matches_the_permission_definition()
    {
        BookStoreDemoDataSeeder.BooksViewPermission.ShouldBe(BookStorePermissions.Books.Default);
    }

    [Fact]
    public void Authors_view_permission_name_matches_the_permission_definition()
    {
        BookStoreDemoDataSeeder.AuthorsViewPermission.ShouldBe(BookStorePermissions.Authors.Default);
    }

    [Fact]
    public async Task Demo_seed_creates_authors_books_of_several_types_and_a_read_only_user()
    {
        await WithUnitOfWorkAsync(() => _seeder.SeedAsync(DemoOptions()));

        await WithUnitOfWorkAsync(async () =>
        {
            (await _authors.GetCountAsync()).ShouldBeGreaterThanOrEqualTo(10);
            var books = await _books.GetListAsync();
            books.Count.ShouldBeGreaterThanOrEqualTo(30);
            books.Select(b => b.Type).Distinct().Count().ShouldBeGreaterThanOrEqualTo(3);

            var reader = await _users.FindByNameAsync("reader");
            reader.ShouldNotBeNull();
            reader.Email.ShouldEndWith("@example.com");
            (await _users.IsInRoleAsync(reader, BookStoreDemoDataSeeder.ReaderRoleName)).ShouldBeTrue();
            (await _users.CheckPasswordAsync(reader, ReaderPassword)).ShouldBeTrue();
        });
    }

    [Fact]
    public async Task Reader_role_may_view_books_but_not_create_edit_or_delete()
    {
        await WithUnitOfWorkAsync(() => _seeder.SeedAsync(DemoOptions()));

        await WithUnitOfWorkAsync(async () =>
        {
            const string role = RolePermissionValueProvider.ProviderName;
            const string name = BookStoreDemoDataSeeder.ReaderRoleName;

            (await _permissions.GetAsync(BookStorePermissions.Books.Default, role, name)).IsGranted.ShouldBeTrue();
            (await _permissions.GetAsync(BookStorePermissions.Books.Create, role, name)).IsGranted.ShouldBeFalse();
            (await _permissions.GetAsync(BookStorePermissions.Books.Edit, role, name)).IsGranted.ShouldBeFalse();
            (await _permissions.GetAsync(BookStorePermissions.Books.Delete, role, name)).IsGranted.ShouldBeFalse();

            (await _permissions.GetAsync(BookStorePermissions.Authors.Default, role, name)).IsGranted.ShouldBeTrue();
            (await _permissions.GetAsync(BookStorePermissions.Authors.Create, role, name)).IsGranted.ShouldBeFalse();
            (await _permissions.GetAsync(BookStorePermissions.Authors.Edit, role, name)).IsGranted.ShouldBeFalse();
            (await _permissions.GetAsync(BookStorePermissions.Authors.Delete, role, name)).IsGranted.ShouldBeFalse();
        });
    }

    [Fact]
    public async Task Demo_seed_is_idempotent()
    {
        await WithUnitOfWorkAsync(() => _seeder.SeedAsync(DemoOptions()));
        var authors = 0L;
        var books = 0L;
        await WithUnitOfWorkAsync(async () => { authors = await _authors.GetCountAsync(); books = await _books.GetCountAsync(); });

        await WithUnitOfWorkAsync(() => _seeder.SeedAsync(DemoOptions()));

        await WithUnitOfWorkAsync(async () =>
        {
            (await _authors.GetCountAsync()).ShouldBe(authors);
            (await _books.GetCountAsync()).ShouldBe(books);
        });
    }

    [Fact]
    public async Task The_contributor_seeds_nothing_by_default()
    {
        var contributor = new BookStoreDataSeederContributor(Options.Create(new SeedOptions()), _seeder);

        await WithUnitOfWorkAsync(() => contributor.SeedAsync(new DataSeedContext()));

        await WithUnitOfWorkAsync(async () =>
        {
            (await _books.GetCountAsync()).ShouldBe(0);
            (await _users.FindByNameAsync("reader")).ShouldBeNull();
        });
    }
}
