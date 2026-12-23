using Acme.BookStore.Seeding;
using Xunit;

namespace Acme.BookStore.EntityFrameworkCore.Applications;

[Collection(BookStoreTestConsts.CollectionDefinitionName)]
public class EfCoreDemoSeedTests : BookStoreDemoSeedTests<BookStoreEntityFrameworkCoreTestModule>
{
}
