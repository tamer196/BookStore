using Acme.BookStore.Mapping;
using Xunit;

namespace Acme.BookStore.EntityFrameworkCore.Applications;

[Collection(BookStoreTestConsts.CollectionDefinitionName)]
public class EfCoreMappingTests : BookStoreMappingTests<BookStoreEntityFrameworkCoreTestModule>
{
}
