using Acme.BookStore.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Acme.BookStore.Permissions;

public class BookStorePermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(BookStorePermissions.GroupName);

        // Books (PORT-35 needs the view permission for the seeded read-only role; PORT-37 enforces them on the
        // endpoints and adds Authors).
        var books = myGroup.AddPermission(BookStorePermissions.Books.Default, L("Permission:Books"));
        books.AddChild(BookStorePermissions.Books.Create, L("Permission:Books.Create"));
        books.AddChild(BookStorePermissions.Books.Edit, L("Permission:Books.Edit"));
        books.AddChild(BookStorePermissions.Books.Delete, L("Permission:Books.Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<BookStoreResource>(name);
    }
}
