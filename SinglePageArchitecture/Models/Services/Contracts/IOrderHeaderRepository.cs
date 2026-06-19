using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.Models.DomainModels.OrderAggregates;

namespace SinglePageArchitecture.Models.Services.Contracts
{
    public interface IOrderHeaderRepository : IRepository<OrderHeader, IEnumerable<OrderHeader>>
    {
        Task<IResponse<IEnumerable<OrderHeader>>> SelectAllWithDetails();
    }
}
