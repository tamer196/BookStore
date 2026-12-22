using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Acme.BookStore.Authors;
using Acme.BookStore.Books;
using Shouldly;
using Volo.Abp.Modularity;
using Volo.Abp.ObjectMapping;
using Xunit;

namespace Acme.BookStore.Mapping;

/* Guards the AutoMapper -> Mapperly migration (ABP 10): every mapping the app services rely on. */
public abstract class BookStoreMappingTests<TStartupModule> : BookStoreApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IObjectMapper _mapper;
    private readonly AuthorManager _authorManager;

    protected BookStoreMappingTests()
    {
        _mapper = GetRequiredService<IObjectMapper>();
        _authorManager = GetRequiredService<AuthorManager>();
    }

    [Fact]
    public void Book_Maps_To_BookDto_And_Leaves_AuthorName_For_The_App_Service()
    {
        var book = new Book
        {
            AuthorId = Guid.NewGuid(),
            Name = "The Pragmatic Example",
            Type = BookType.ScienceFiction,
            PublishDate = new DateTime(2020, 5, 17),
            Price = 19.5f
        };

        var dto = _mapper.Map<Book, BookDto>(book);

        dto.AuthorId.ShouldBe(book.AuthorId);
        dto.Name.ShouldBe("The Pragmatic Example");
        dto.Type.ShouldBe(BookType.ScienceFiction);
        dto.PublishDate.ShouldBe(book.PublishDate);
        dto.Price.ShouldBe(19.5f);
        dto.AuthorName.ShouldBeNull();
    }

    [Fact]
    public void CreateUpdateBookDto_Maps_Onto_An_Existing_Book_Without_Touching_Its_Id()
    {
        var id = Guid.NewGuid();
        var book = new Book { Name = "Old", Price = 1 };
        typeof(Book).GetProperty(nameof(Book.Id))!.SetValue(book, id);
        var input = new CreateUpdateBookDto
        {
            AuthorId = Guid.NewGuid(),
            Name = "New",
            Type = BookType.Poetry,
            PublishDate = new DateTime(2021, 1, 2),
            Price = 7
        };

        _mapper.Map(input, book);

        book.Id.ShouldBe(id);
        book.Name.ShouldBe("New");
        book.AuthorId.ShouldBe(input.AuthorId);
        book.Type.ShouldBe(BookType.Poetry);
        book.Price.ShouldBe(7);
    }

    [Fact]
    public async Task Author_Maps_To_AuthorDto_AuthorLookupDto_And_Lists()
    {
        var author = await _authorManager.CreateAsync("Ada Example", new DateTime(1980, 3, 4), "Invented author.");

        var dto = _mapper.Map<Author, AuthorDto>(author);
        var lookups = _mapper.Map<List<Author>, List<AuthorLookupDto>>(new List<Author> { author });
        var dtos = _mapper.Map<List<Author>, List<AuthorDto>>(new List<Author> { author });

        dto.Name.ShouldBe("Ada Example");
        dto.ShortBio.ShouldBe("Invented author.");
        dto.BirthDate.ShouldBe(new DateTime(1980, 3, 4));
        lookups.Count.ShouldBe(1);
        lookups[0].Name.ShouldBe("Ada Example");
        dtos.Count.ShouldBe(1);
    }
}
