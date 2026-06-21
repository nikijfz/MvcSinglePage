using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos;

namespace SinglePageArchitecture.ApplicationServices.Services.Contracts
{
    public interface IOrderApplicationService
    {
        Task<IResponse<PostOrderHeaderDto>> PostAsync(PostOrderHeaderDto obj);
        Task<IResponse<DeleteOrderDto>> DeleteAsync(DeleteOrderDto obj);
        Task<IResponse<List<GetAllOrderHeaderDto>>> GetAllAsync();
        Task<IResponse<GetOrderDto>> GetByIdAsync(GetOrderDto obj);
    }
}
