using SinglePageArchitecture.Models.DomainModels.OrderAggregates;

namespace SinglePageArchitecture.Models.Services.Contracts
{
    public interface IOrderDetailRepository : IRepository<OrderDetail, IEnumerable<OrderDetail>>
    {
    }
}
