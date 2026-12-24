using System;
using System.Linq;
using System.Threading.Tasks;
using Acme.BookStore.Books;
using Shouldly;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Modularity;
using Xunit;

namespace Acme.BookStore.Authors;

/* PORT-36: author CRUD, paging and sorting, the duplicate-name error and the refused delete. */
public abstract class AuthorAppServiceTests<TStartupModule> : BookStoreApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IAuthorAppService _authors;
    private readonly IRepository<Book, Guid> _books;

    protected AuthorAppServiceTests()
    {
        _authors = GetRequiredService<IAuthorAppService>();
        _books = GetRequiredService<IRepository<Book, Guid>>();
    }

    private static CreateAuthorDto NewAuthor(string name, int year = 1980, string? bio = null) =>
        new() { Name = name, BirthDate = new DateTime(year, 3, 14), ShortBio = bio };

    [Fact]
    public async Task Create_returns_the_author_and_it_can_be_read_back()
    {
        var created = await _authors.CreateAsync(NewAuthor("Mara Ellison", 1975, "Writes about rivers."));

        var read = await _authors.GetAsync(created.Id);
        read.Name.ShouldBe("Mara Ellison");
        read.BirthDate.ShouldBe(new DateTime(1975, 3, 14));
        read.ShortBio.ShouldBe("Writes about rivers.");
    }

    [Fact]
    public async Task The_short_bio_is_optional()
    {
        var created = await _authors.CreateAsync(NewAuthor("No Bio Person", 1971, null));

        (await _authors.GetAsync(created.Id)).ShortBio.ShouldBe(string.Empty);
    }

    [Fact]
    public async Task Create_with_a_name_that_exists_throws_the_domain_error()
    {
        await _authors.CreateAsync(NewAuthor("Samir Okoye"));

        var error = await Should.ThrowAsync<AuthorAlreadyExistsException>(
            () => _authors.CreateAsync(NewAuthor("Samir Okoye", 1990)));

        error.Code.ShouldBe(BookStoreDomainErrorCodes.AuthorAlreadyExists);
        error.Data["name"].ShouldBe("Samir Okoye");
    }

    [Fact]
    public async Task Update_changes_the_fields_and_may_keep_the_same_name()
    {
        var created = await _authors.CreateAsync(NewAuthor("Ines Varga"));

        var updated = await _authors.UpdateAsync(created.Id, new UpdateAuthorDto
        {
            Name = "Ines Varga",
            BirthDate = new DateTime(1969, 1, 2),
            ShortBio = "New bio"
        });

        updated.BirthDate.ShouldBe(new DateTime(1969, 1, 2));
        updated.ShortBio.ShouldBe("New bio");
    }

    [Fact]
    public async Task Update_to_the_name_of_another_author_throws_the_domain_error()
    {
        await _authors.CreateAsync(NewAuthor("Lena Moreau"));
        var other = await _authors.CreateAsync(NewAuthor("Tomas Berg"));

        await Should.ThrowAsync<AuthorAlreadyExistsException>(() => _authors.UpdateAsync(other.Id,
            new UpdateAuthorDto { Name = "Lena Moreau", BirthDate = other.BirthDate }));
    }

    [Fact]
    public async Task List_pages_sorts_and_reports_the_total_count()
    {
        foreach (var (name, year) in new[] { ("Cora Lind", 1990), ("Anil Rao", 1960), ("Bea Quist", 1975) })
        {
            await _authors.CreateAsync(NewAuthor(name, year));
        }

        var firstPage = await _authors.GetListAsync(new GetAuthorListDto { MaxResultCount = 2, SkipCount = 0 });
        firstPage.TotalCount.ShouldBe(3);
        firstPage.Items.Select(a => a.Name).ToArray().ShouldBe(new[] { "Anil Rao", "Bea Quist" });

        var byBirthDesc = await _authors.GetListAsync(new GetAuthorListDto
        {
            MaxResultCount = 10,
            Sorting = "birthDate desc"
        });
        byBirthDesc.Items.Select(a => a.Name).ToArray().ShouldBe(new[] { "Cora Lind", "Bea Quist", "Anil Rao" });

        var filtered = await _authors.GetListAsync(new GetAuthorListDto { MaxResultCount = 10, Filter = "Lind" });
        filtered.TotalCount.ShouldBe(1);
        filtered.Items.Single().Name.ShouldBe("Cora Lind");
    }

    [Fact]
    public async Task List_ignores_a_sorting_that_is_not_a_sortable_column()
    {
        await _authors.CreateAsync(NewAuthor("Dara Finch"));

        var result = await _authors.GetListAsync(new GetAuthorListDto
        {
            MaxResultCount = 10,
            Sorting = "Name; DROP TABLE AppAuthors"
        });

        result.TotalCount.ShouldBe(1);
    }

    [Fact]
    public async Task Delete_removes_an_author_without_books()
    {
        var created = await _authors.CreateAsync(NewAuthor("Eli Strand"));

        await _authors.DeleteAsync(created.Id);

        (await _authors.GetListAsync(new GetAuthorListDto { MaxResultCount = 10 })).TotalCount.ShouldBe(0);
    }

    [Fact]
    public async Task Delete_is_refused_when_the_author_still_has_books()
    {
        var author = await _authors.CreateAsync(NewAuthor("Mara Ellison"));
        await _books.InsertAsync(
            new Book { AuthorId = author.Id, Name = "Salt and Signal", Type = BookType.Fantastic, PublishDate = DateTime.Today, Price = 12f },
            autoSave: true);
        await _books.InsertAsync(
            new Book { AuthorId = author.Id, Name = "Low Tide Atlas", Type = BookType.Science, PublishDate = DateTime.Today, Price = 9f },
            autoSave: true);

        var error = await Should.ThrowAsync<AuthorHasBooksException>(() => _authors.DeleteAsync(author.Id));

        error.Code.ShouldBe(BookStoreDomainErrorCodes.AuthorHasBooks);
        error.Data["name"].ShouldBe("Mara Ellison");
        error.Data["bookCount"].ShouldBe(2);
        error.Data["titles"].ShouldBe("Low Tide Atlas, Salt and Signal");
        (await _authors.GetAsync(author.Id)).Name.ShouldBe("Mara Ellison");
    }
}
