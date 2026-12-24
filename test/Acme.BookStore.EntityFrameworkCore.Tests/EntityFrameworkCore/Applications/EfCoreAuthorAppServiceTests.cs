using Acme.BookStore.Authors;
using Xunit;

namespace Acme.BookStore.EntityFrameworkCore.Applications;

[Collection(BookStoreTestConsts.CollectionDefinitionName)]
public class EfCoreAuthorAppServiceTests : AuthorAppServiceTests<BookStoreEntityFrameworkCoreTestModule>
{
}
