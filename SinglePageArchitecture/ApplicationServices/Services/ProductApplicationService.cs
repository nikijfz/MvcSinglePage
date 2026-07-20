using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.ApplicationServices.Services.Contracts;
using SinglePageArchitecture.Models.DomainModels.ProductAggregates;
using SinglePageArchitecture.ApplicationServices.Dtos.ProductDtos;
using SinglePageArchitecture.Frameworks.ResponseFrameworks;
using SinglePageArchitecture.Models.Services.Contracts;
using SinglePageArchitecture.Frameworks;
using System.Net;

namespace SinglePageArchitecture.ApplicationServices.Services
{
    public class ProductApplicationService : IProductApplicationService
    {
        #region [- Private Fields() -]
        private readonly IProductRepository _productRepository;
        #endregion

        #region [- Ctor() -]
        public ProductApplicationService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        #endregion

        #region [- PostAsync() -]
        public async Task<IResponse<PostProductDto>> PostAsync(PostProductDto postProductDto)
        {
            if (postProductDto is null)
            {
                return new Response<PostProductDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.Error,
                       null
                    );
            }
            else
            {
                var product = new Product()
                {
                    GuidKey = postProductDto.GuidKey,
                    Title = postProductDto.Title,
                    RecordDescription = postProductDto.RecordDescription,
                    UnitPrice = postProductDto.UnitPrice
                };
                var response = await _productRepository.Insert(product);

                if (!response.IsSuccessful)
                {
                    return new Response<PostProductDto>
                        (
                           false,
                           HttpStatusCode.NotFound,
                           ResponseMessages.NullInput,
                           null
                        );
                }
                else
                {
                    return new Response<PostProductDto>
                   (
                      true,
                      HttpStatusCode.Created,
                      ResponseMessages.SuccessfullOperation,
                      postProductDto
                   );
                }
            }
        }
        #endregion

        #region [- PutAsync() -]
        public async Task<IResponse<PutProductDto>> PutAsync(PutProductDto putProductDto)
        {
            if (putProductDto is null)
            {
                return new Response<PutProductDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.NullInput,
                       null
                    );
            }
            else
            {
                var product = new Product()
                {
                    Id = putProductDto.Id,
                    Title = putProductDto.Title,
                    RecordDescription = putProductDto.RecordDescription,
                    UnitPrice = putProductDto.UnitPrice
                };
                var response = await _productRepository.UpdateAsync(product);

                if (!response.IsSuccessful)
                {
                    return new Response<PutProductDto>
                        (
                           false,
                           HttpStatusCode.NotFound,
                           ResponseMessages.NullInput,
                           null
                        );
                }
                else
                {
                    return new Response<PutProductDto>
                   (
                      true,
                      HttpStatusCode.OK,
                      ResponseMessages.SuccessfullOperation,
                      putProductDto
                   );
                }
            }
        }
        #endregion

        #region [- DeleteAsync() -]
        public async Task<IResponse<DeleteProductDto>> DeleteAsync(DeleteProductDto deleteProductDto)
        {
            if (deleteProductDto is null)
            {
                return new Response<DeleteProductDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.NullInput,
                       null
                    );
            }
            else
            {
                var product = new Product()
                {
                    Id = deleteProductDto.Id
                };
                var response = await _productRepository.DeleteAsync(product);

                if (!response.IsSuccessful)
                {
                    return new Response<DeleteProductDto>
                        (
                           false,
                           HttpStatusCode.NotFound,
                           ResponseMessages.NullInput,
                           null
                        );
                }
                else
                {
                    return new Response<DeleteProductDto>
                 (
                    true,
                    HttpStatusCode.OK,
                    ResponseMessages.SuccessfullOperation,
                    deleteProductDto
                 );
                }
            }
        }
        #endregion

        #region [- GetAllAsync() -]
        public async Task<IResponse<List<GetAllProductDto>>> GetAllAsync()
        {
            var product = await _productRepository.SelectAll();

            if (!product.IsSuccessful || product.Value == null)
            {
                return new Response<List<GetAllProductDto>>
                    (
                       false,
                       HttpStatusCode.NotFound,
                       ResponseMessages.NullInput,
                       null
                    );
            }
            else
            {
                var result = product.Value.Select(product => new GetAllProductDto()
                {
                    Id = product.Id,
                    Title = product.Title,
                    RecordDescription = product.RecordDescription,
                    UnitPrice = product.UnitPrice
                }).ToList();

                return new Response<List<GetAllProductDto>>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       result
                    );
            }
        }
        #endregion

        #region [- GetAsync() -]
        public async Task<IResponse<GetProductDto>> GetByIdAsync(GetProductDto getProductDto)
        {
            var product = new Product()
            {
                Id = getProductDto.Id
            };
            var response = await _productRepository.SelectById(product);

            if (!response.IsSuccessful || response.Value == null)
            {
                return new Response<GetProductDto>
                    (
                       false,
                       HttpStatusCode.NotFound,
                       ResponseMessages.NullInput,
                       null
                    );
            }
            var result = new GetProductDto()
            {
                Id = response.Value!.Id,
                Title = response.Value.Title,
                RecordDescription = response.Value.RecordDescription,
                UnitPrice = response.Value.UnitPrice
            };
            return new Response<GetProductDto>
                (
                   true,
                   HttpStatusCode.OK,
                   ResponseMessages.SuccessfullOperation,
                   result
                );
        }
        #endregion
    }
}
