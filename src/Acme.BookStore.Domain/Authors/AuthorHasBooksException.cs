using Volo.Abp;

namespace Acme.BookStore.Authors
{
    /// <summary>
    /// An author that still has books cannot be deleted (PORT-36). The data carries what the UI needs to explain it.
    /// </summary>
    public class AuthorHasBooksException : BusinessException
    {
        public AuthorHasBooksException(string name, int bookCount, string titles)
            : base(BookStoreDomainErrorCodes.AuthorHasBooks)
        {
            WithData("name", name);
            WithData("bookCount", bookCount);
            WithData("titles", titles);
        }
    }
}
