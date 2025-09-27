using Db2Api.Core;
using Tb.Database.EntityFramework;

namespace Db2Api.Application;

public interface ISampleRepository : IRepository<Product, Guid>
{
    Task<List<Product>> GetSampleByFilter(string searchTerm);
}