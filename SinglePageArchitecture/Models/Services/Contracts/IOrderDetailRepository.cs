using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.Models.DomainModels.OrderAggregates;

namespace SinglePageArchitecture.Models.Services.Contracts
{
    public interface IOrderDetailRepository
    {
        Task<IResponse<OrderDetail>> Insert(OrderDetail obj);
        Task<IResponse<OrderDetail>> DeleteAsync(OrderDetail obj);
        Task<IResponse<IEnumerable<OrderDetail>>> SelectAll();
        Task<IResponse<OrderDetail>> SelectById(OrderDetail obj);

    }
}
