using SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos;
using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;

namespace SinglePageArchitecture.ApplicationServices.Services.Contracts
{
    public interface IOrderApplicationService :
    IApplicationService<PostOrderHeaderDto, PutOrderHeaderDto, DeleteOrderDto, GetAllOrderHeaderDto, GetOrderDto>
    {
    }
}
