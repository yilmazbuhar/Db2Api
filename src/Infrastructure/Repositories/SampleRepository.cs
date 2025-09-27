using Db2Api.Application;
using Db2Api.Core;
using Microsoft.EntityFrameworkCore;
using Tb.Database.EntityFramework;

namespace Db2Api.Infrastructure;

public class SampleRepository : Repository<Product, Guid>, ISampleRepository
{
    public SampleRepository(IContext dbContext) : base(dbContext)
    {
    }

    public Task<List<Product>> GetSampleByFilter(string searchterm)
    {
        return Table()
            .Where(x => x.ProductName.Contains(searchterm))
            .ToListAsync();
    }
}