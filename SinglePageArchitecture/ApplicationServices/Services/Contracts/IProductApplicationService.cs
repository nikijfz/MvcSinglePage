using SinglePageArchitecture.ApplicationServices.Dtos.ProductDtos;

namespace SinglePageArchitecture.ApplicationServices.Services.Contracts
{
    public interface IProductApplicationService : IApplicationService
        <PostProductDto, PutProductDto, DeleteProductDto, GetAllProductDto, GetProductDto>
    {
    }
}
