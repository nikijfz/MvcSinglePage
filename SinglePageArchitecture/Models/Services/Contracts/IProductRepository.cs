using SinglePageArchitecture.Models.DomainModels.ProductAggregates;

namespace SinglePageArchitecture.Models.Services.Contracts
{
    public interface IProductRepository : IRepository<Product, IEnumerable<Product>>
    {
    }
}
