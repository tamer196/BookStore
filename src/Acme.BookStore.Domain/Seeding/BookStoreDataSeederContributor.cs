using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;

namespace Acme.BookStore.Seeding;

/// <summary>Runs the demo seed for the host database only, and only when <c>Seed__DemoData</c> is on (ADR-015).</summary>
public class BookStoreDataSeederContributor : IDataSeedContributor, ITransientDependency
{
    private readonly SeedOptions _options;
    private readonly BookStoreDemoDataSeeder _seeder;

    public BookStoreDataSeederContributor(IOptions<SeedOptions> options, BookStoreDemoDataSeeder seeder)
    {
        _options = options.Value;
        _seeder = seeder;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        if (!_options.DemoData || context.TenantId != null)
        {
            return;
        }

        _options.ValidateOrThrow();
        await _seeder.SeedAsync(_options);
    }
}
