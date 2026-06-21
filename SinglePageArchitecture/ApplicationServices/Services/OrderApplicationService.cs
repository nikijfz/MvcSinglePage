using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.ApplicationServices.Services.Contracts;
using SinglePageArchitecture.Models.DomainModels.OrderAggregates;
using SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos;
using SinglePageArchitecture.Frameworks.ResponseFrameworks;
using SinglePageArchitecture.Models.Services.Contracts;
using SinglePageArchitecture.Frameworks;
using System.Net;

namespace SinglePageArchitecture.ApplicationServices.Services
{
    public class OrderApplicationService : IOrderApplicationService
    {
        #region [- Private Fields -]
        private readonly IOrderHeaderRepository _orderHeaderRepository;
        private readonly IOrderDetailRepository _orderDetailRepository;
        #endregion

        #region [- Ctor() -]
        public OrderApplicationService(IOrderHeaderRepository orderHeaderRepository, IOrderDetailRepository orderDetailRepository)
        {
            _orderHeaderRepository = orderHeaderRepository;
            _orderDetailRepository = orderDetailRepository;
        }
        #endregion

        #region [- PostAsync() -]
        public async Task<IResponse<PostOrderHeaderDto>> PostAsync(PostOrderHeaderDto postOrderHeaderDto)
        {
            if (postOrderHeaderDto is null)
            {
                return new Response<PostOrderHeaderDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.Error,
                       null
                    );
            }

            var orderHeader = new OrderHeader()
            {
                SellerId = postOrderHeaderDto.SellerId,
                BuyerId = postOrderHeaderDto.BuyerId
            };

            var headerResponse = await _orderHeaderRepository.Insert(orderHeader);
            if (!headerResponse.IsSuccessful)
            {
                return new Response<PostOrderHeaderDto>
                    (
                       false,
                       HttpStatusCode.NotFound,
                       ResponseMessages.NullInput,
                       null
                    );
            }

            foreach (var item in postOrderHeaderDto.OrderDetails)
            {
                var orderDetail = new OrderDetail()
                {
                    OrderHeaderId = orderHeader.Id,
                    ProductId = item.ProductId,
                    UnitPrice = item.UnitPrice,
                    Amount = item.Amount
                };

                var detailResponse = await _orderDetailRepository.Insert(orderDetail);
                if (!detailResponse.IsSuccessful)
                {
                    return new Response<PostOrderHeaderDto>
                        (
                           false,
                           HttpStatusCode.NotFound,
                           ResponseMessages.NullInput,
                           null
                        );
                }
            }

            return new Response<PostOrderHeaderDto>
                (
                   true,
                   HttpStatusCode.Created,
                   ResponseMessages.SuccessfullOperation,
                   postOrderHeaderDto
                );
        }
        #endregion

        #region [- DeleteAsync() -]
        public async Task<IResponse<DeleteOrderDto>> DeleteAsync(DeleteOrderDto deleteOrderDto)
        {
            if (deleteOrderDto is null)
            {
                return new Response<DeleteOrderDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.Error,
                       null
                    );
            }

            var orderHeader = new OrderHeader()
            {
                Id = deleteOrderDto.Id
            };

            var response = await _orderHeaderRepository.DeleteAsync(orderHeader);
            if (!response.IsSuccessful)
            {
                return new Response<DeleteOrderDto>
                    (
                       false,
                       HttpStatusCode.NotFound,
                       ResponseMessages.NullInput,
                       null
                    );
            }

            return new Response<DeleteOrderDto>
                (
                   true,
                   HttpStatusCode.OK,
                   ResponseMessages.SuccessfullOperation,
                   deleteOrderDto
                );
        }
        #endregion

        #region [- GetAllAsync() -]
        public async Task<IResponse<List<GetAllOrderHeaderDto>>> GetAllAsync()
        {
            var orderHeaders = await _orderHeaderRepository.SelectAll();
            if (!orderHeaders.IsSuccessful || orderHeaders.Value == null)
            {
                return new Response<List<GetAllOrderHeaderDto>>
                    (
                       false,
                       HttpStatusCode.NotFound,
                       ResponseMessages.NullInput,
                       null
                    );
            }

            var allDetails = await _orderDetailRepository.SelectAll();
            var detailsList = allDetails.IsSuccessful && allDetails.Value != null
                ? allDetails.Value.ToList()
                : new List<OrderDetail>();

            var result = orderHeaders.Value.Select(header => new GetAllOrderHeaderDto()
            {
                Id = header.Id,
                SellerId = header.SellerId,
                BuyerId = header.BuyerId,
                OrderDetails = detailsList
                    .Where(d => d.OrderHeaderId == header.Id)
                    .Select(d => new GetAllOrderDetailDto()
                    {
                        ProductId = d.ProductId,
                        UnitPrice = d.UnitPrice,
                        Amount = d.Amount
                    }).ToList()
            }).ToList();

            return new Response<List<GetAllOrderHeaderDto>>
                (
                   true,
                   HttpStatusCode.OK,
                   ResponseMessages.SuccessfullOperation,
                   result
                );
        }
        #endregion

        #region [- GetByIdAsync() -]
        public async Task<IResponse<GetOrderDto>> GetByIdAsync(GetOrderDto getOrderDto)
        {
            if (getOrderDto is null)
            {
                return new Response<GetOrderDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.Error,
                       null
                    );
            }

            var orderHeader = new OrderHeader()
            {
                Id = getOrderDto.Id
            };

            var response = await _orderHeaderRepository.SelectById(orderHeader);
            if (!response.IsSuccessful || response.Value == null)
            {
                return new Response<GetOrderDto>
                    (
                       false,
                       HttpStatusCode.NotFound,
                       ResponseMessages.NullInput,
                       null
                    );
            }

            var allDetails = await _orderDetailRepository.SelectAll();
            var details = allDetails.IsSuccessful && allDetails.Value != null
                ? allDetails.Value.Where(d => d.OrderHeaderId == getOrderDto.Id).ToList()
                : new List<OrderDetail>();

            var result = new GetOrderDto()
            {
                Id = response.Value!.Id,
                SellerId = response.Value.SellerId,
                BuyerId = response.Value.BuyerId,
                OrderDetails = details.Select(d => new GetAllOrderDetailDto()
                {
                    ProductId = d.ProductId,
                    UnitPrice = d.UnitPrice,
                    Amount = d.Amount
                }).ToList()
            };

            return new Response<GetOrderDto>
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
