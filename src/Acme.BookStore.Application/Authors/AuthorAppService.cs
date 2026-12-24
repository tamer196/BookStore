using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Acme.BookStore.Books;
using Acme.BookStore.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Acme.BookStore.Authors
{
    [Authorize(BookStorePermissions.Authors.Default)]
    public class AuthorAppService : BookStoreAppService, IAuthorAppService
    {
        /// <summary>The sortable columns. The sorting string goes into a dynamic LINQ OrderBy, so it is whitelisted.</summary>
        private static readonly Dictionary<string, string> SortableColumns = new(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = nameof(Author.Name),
            ["birthDate"] = nameof(Author.BirthDate)
        };

        /// <summary>How many book titles the "author has books" error names.</summary>
        private const int MaxTitlesInError = 5;

        private readonly IAuthorRepository _authorRepository;
        private readonly IRepository<Book, Guid> _bookRepository;
        private readonly AuthorManager _authorManager;

        public AuthorAppService(
            IAuthorRepository authorRepository,
            IRepository<Book, Guid> bookRepository,
            AuthorManager authorManager)
        {
            _authorRepository = authorRepository;
            _bookRepository = bookRepository;
            _authorManager = authorManager;
        }

        public async Task<AuthorDto> GetAsync(Guid id)
        {
            var author = await _authorRepository.GetAsync(id);
            return ObjectMapper.Map<Author, AuthorDto>(author);
        }

        public async Task<PagedResultDto<AuthorDto>> GetListAsync(GetAuthorListDto input)
        {
            var sorting = NormalizeSorting(input.Sorting);

            var authors = await _authorRepository.GetListAsync(
                input.SkipCount,
                input.MaxResultCount,
                sorting,
                input.Filter
            );

            var totalCount = await _authorRepository.GetFilteredCountAsync(input.Filter);

            return new PagedResultDto<AuthorDto>(
                totalCount,
                ObjectMapper.Map<List<Author>, List<AuthorDto>>(authors)
            );
        }

        [Authorize(BookStorePermissions.Authors.Create)]
        public async Task<AuthorDto> CreateAsync(CreateAuthorDto input)
        {
            var author = await _authorManager.CreateAsync(
                input.Name,
                input.BirthDate,
                NormalizeBio(input.ShortBio)
            );

            await _authorRepository.InsertAsync(author);

            return ObjectMapper.Map<Author, AuthorDto>(author);
        }

        [Authorize(BookStorePermissions.Authors.Edit)]
        public async Task<AuthorDto> UpdateAsync(Guid id, UpdateAuthorDto input)
        {
            var author = await _authorRepository.GetAsync(id);

            if (author.Name != input.Name)
            {
                await _authorManager.ChangeNameAsync(author, input.Name);
            }

            author.BirthDate = input.BirthDate;
            author.ShortBio = NormalizeBio(input.ShortBio);

            await _authorRepository.UpdateAsync(author);

            return ObjectMapper.Map<Author, AuthorDto>(author);
        }

        [Authorize(BookStorePermissions.Authors.Delete)]
        public async Task DeleteAsync(Guid id)
        {
            var author = await _authorRepository.GetAsync(id);

            var bookCount = await _bookRepository.CountAsync(b => b.AuthorId == id);
            if (bookCount > 0)
            {
                var titles = (await _bookRepository.GetQueryableAsync())
                    .Where(b => b.AuthorId == id)
                    .OrderBy(b => b.Name)
                    .Select(b => b.Name)
                    .Take(MaxTitlesInError)
                    .ToList();

                throw new AuthorHasBooksException(author.Name, bookCount, string.Join(", ", titles));
            }

            await _authorRepository.DeleteAsync(id);
        }

        /// <summary>The bio is optional in the UI, but the AppAuthors.ShortBio column is NOT NULL: store "" for "no bio".</summary>
        private static string NormalizeBio(string shortBio) => shortBio?.Trim() ?? string.Empty;

        private static string NormalizeSorting(string sorting)
        {
            if (!sorting.IsNullOrWhiteSpace())
            {
                var parts = sorting.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var descending = parts.Length == 2 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase);
                var ascending = parts.Length == 1 || (parts.Length == 2 && parts[1].Equals("asc", StringComparison.OrdinalIgnoreCase));

                if ((descending || ascending) && SortableColumns.TryGetValue(parts[0], out var column))
                {
                    return descending ? column + " desc" : column;
                }
            }

            return nameof(Author.Name);
        }
    }
}
