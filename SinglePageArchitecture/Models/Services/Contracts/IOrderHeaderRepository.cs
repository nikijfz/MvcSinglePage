using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.Models.DomainModels.OrderAggregates;

namespace SinglePageArchitecture.Models.Services.Contracts
{
    public interface IOrderHeaderRepository 
    {
        Task<IResponse<OrderHeader>> Insert(OrderHeader obj);
        Task<IResponse<OrderHeader>> DeleteAsync(OrderHeader obj);
        Task<IResponse<IEnumerable<OrderHeader>>> SelectAll();
        Task<IResponse<OrderHeader>> SelectById(OrderHeader obj);
        Task<IResponse<IEnumerable<OrderHeader>>> SelectAllWithDetails();
    }
}
