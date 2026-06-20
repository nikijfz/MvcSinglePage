using Microsoft.EntityFrameworkCore;
using SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos;
using SinglePageArchitecture.ApplicationServices.Services.Contracts;
using SinglePageArchitecture.Frameworks;
using SinglePageArchitecture.Frameworks.ResponseFrameworks;
using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.Models;
using SinglePageArchitecture.Models.DomainModels.OrderAggregates;
using SinglePageArchitecture.Models.Services.Contracts;
using System.Net;

namespace SinglePageArchitecture.ApplicationServices.Services
{
    public class OrderApplicationService : IOrderApplicationService
    {
        #region [- Private Fields -]
        private readonly IOrderHeaderRepository _orderHeaderRepository;
        private readonly IOrderDetailRepository _orderDetailRepository;
        private readonly ProjectDbContext _context;
        #endregion

        #region [- Ctor() -]
        public OrderApplicationService(
            IOrderHeaderRepository orderHeaderRepository,
            IOrderDetailRepository orderDetailRepository,
            ProjectDbContext context)
        {
            _orderHeaderRepository = orderHeaderRepository;
            _orderDetailRepository = orderDetailRepository;
            _context = context;
        }
        #endregion

        #region [- PostAsync() -]
        public async Task<IResponse<PostOrderHeaderDto>> PostAsync(PostOrderHeaderDto dto)
        {
            if (dto is null || dto.OrderDetails is null || !dto.OrderDetails.Any())
            {
                return new Response<PostOrderHeaderDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.NullInput,
                       null
                    );
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var orderHeader = new OrderHeader
                {
                    Id = Guid.NewGuid(),
                    SellerId = dto.SellerId,
                    BuyerId = dto.BuyerId
                };

                var headerResponse = await _orderHeaderRepository.Insert(orderHeader);
                if (!headerResponse.IsSuccessful)
                {
                    await transaction.RollbackAsync();
                    return new Response<PostOrderHeaderDto>
                        ( 
                           false,
                           HttpStatusCode.InternalServerError,
                           ResponseMessages.Error,
                           null
                        );
                }

                foreach (var item in dto.OrderDetails)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderHeaderId = orderHeader.Id,
                        ProductId = item.ProductId,
                        UnitPrice = item.UnitPrice,
                        Amount = item.Amount
                    };

                    var detailResponse = await _orderDetailRepository.Insert(orderDetail);
                    if (!detailResponse.IsSuccessful)
                    {
                        await transaction.RollbackAsync();
                        return new Response<PostOrderHeaderDto>
                            (
                               false, 
                               HttpStatusCode.InternalServerError,
                               ResponseMessages.Error,
                               null
                            );
                    }
                }

                await transaction.CommitAsync();

                return new Response<PostOrderHeaderDto>
                    (
                       true,
                       HttpStatusCode.Created, 
                       ResponseMessages.SuccessfullOperation,
                       dto
                    );
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new Response<PostOrderHeaderDto>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- PutAsync() -]
        public async Task<IResponse<PutOrderHeaderDto>> PutAsync(PutOrderHeaderDto dto)
        {
            if (dto is null || dto.OrderDetails is null || !dto.OrderDetails.Any())
            {
                return new Response<PutOrderHeaderDto>
                    ( 
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.NullInput, 
                       null
                    );
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var oldDetails = await _context.Set<OrderDetail>()
                    .Where(d => d.OrderHeaderId == dto.Id)
                    .ToListAsync();

                if (oldDetails.Any())
                {
                    _context.Set<OrderDetail>().RemoveRange(oldDetails);
                }

                foreach (var item in dto.OrderDetails)
                {
                    var newDetail = new OrderDetail
                    {
                        OrderHeaderId = dto.Id,
                        ProductId = item.ProductId,
                        UnitPrice = item.UnitPrice,
                        Amount = item.Amount
                    };
                    await _orderDetailRepository.Insert(newDetail);
                }

                var header = new OrderHeader
                {
                    Id = dto.Id,
                    SellerId = dto.SellerId,
                    BuyerId = dto.BuyerId
                };

                var updateResponse = await _orderHeaderRepository.UpdateAsync(header);
                if (!updateResponse.IsSuccessful)
                {
                    await transaction.RollbackAsync();
                    return new Response<PutOrderHeaderDto>
                        (
                           false, 
                           HttpStatusCode.InternalServerError,
                           ResponseMessages.Error, 
                           null
                        );
                }

                await transaction.CommitAsync();
                return new Response<PutOrderHeaderDto>
                    (
                       true,
                       HttpStatusCode.OK, 
                       ResponseMessages.SuccessfullOperation,
                       dto
                    );
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new Response<PutOrderHeaderDto>
                    (
                       false, 
                       HttpStatusCode.InternalServerError, 
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- DeleteAsync() -]
        public async Task<IResponse<DeleteOrderDto>> DeleteAsync(DeleteOrderDto dto)
        {
            if (dto is null || dto.Id == Guid.Empty)
            {
                return new Response<DeleteOrderDto>
                    (
                       false,
                       HttpStatusCode.BadRequest,
                       ResponseMessages.NullInput,
                       null
                    );
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var details = await _context.Set<OrderDetail>()
                    .Where(d => d.OrderHeaderId == dto.Id)
                    .ToListAsync();

                if (details.Any())
                    _context.Set<OrderDetail>().RemoveRange(details);

                var header = await _context.Set<OrderHeader>().FindAsync(dto.Id);
                if (header == null)
                {
                    await transaction.RollbackAsync();
                    return new Response<DeleteOrderDto>
                        (
                           false,
                           HttpStatusCode.NotFound,
                           ResponseMessages.NullInput,
                           null
                        );
                }

                _context.Set<OrderHeader>().Remove(header);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return new Response<DeleteOrderDto>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       dto
                    );
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return new Response<DeleteOrderDto>
                    (
                       false,
                       HttpStatusCode.InternalServerError, 
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- GetAllAsync() -]
        public async Task<IResponse<List<GetAllOrderHeaderDto>>> GetAllAsync()
        {
            try
            {
                var headersResponse = await _orderHeaderRepository.SelectAll();
                if (!headersResponse.IsSuccessful || headersResponse.Value == null)
                {
                    return new Response<List<GetAllOrderHeaderDto>>
                        (
                           false,
                           HttpStatusCode.NotFound,
                           ResponseMessages.NullInput, 
                           null
                        );
                }

                var allDetailsResponse = await _orderDetailRepository.SelectAll();
                var allDetails = allDetailsResponse.IsSuccessful && allDetailsResponse.Value != null
                    ? allDetailsResponse.Value.ToList()
                    : new List<OrderDetail>();

                var result = headersResponse.Value.Select(header =>
                {
                    var details = allDetails
                        .Where(d => d.OrderHeaderId == header.Id)
                        .Select(d => new GetAllOrderDetailDto
                        {
                            ProductId = d.ProductId,
                            UnitPrice = d.UnitPrice,
                            Amount = d.Amount
                        })
                        .ToList();

                    return new GetAllOrderHeaderDto
                    {
                        Id = header.Id,
                        SellerId = header.SellerId,
                        BuyerId = header.BuyerId,
                        OrderDetails = details
                    };
                }).ToList();

                return new Response<List<GetAllOrderHeaderDto>>
                    (
                       true,
                       HttpStatusCode.OK, 
                       ResponseMessages.SuccessfullOperation,
                       result
                    );
            }
            catch (Exception)
            {
                return new Response<List<GetAllOrderHeaderDto>>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- GetByIdAsync() -]
        public async Task<IResponse<GetOrderDto>> GetByIdAsync(GetOrderDto dto)
        {
            if (dto is null || dto.Id == Guid.Empty)
            {
                return new Response<GetOrderDto>
                    (
                       false, 
                       HttpStatusCode.BadRequest, 
                       ResponseMessages.NullInput, 
                       null
                    );
            }

            try
            {
                var headerParam = new OrderHeader { Id = dto.Id };
                var headerResponse = await _orderHeaderRepository.SelectById(headerParam);

                if (!headerResponse.IsSuccessful || headerResponse.Value == null)
                {
                    return new Response<GetOrderDto>
                        (
                           false, 
                           HttpStatusCode.NotFound, 
                           ResponseMessages.NullInput, 
                           null
                        );
                }

                var allDetailsResponse = await _orderDetailRepository.SelectAll();
                var details = allDetailsResponse.IsSuccessful && allDetailsResponse.Value != null
                    ? allDetailsResponse.Value.Where(d => d.OrderHeaderId == dto.Id).ToList()
                    : new List<OrderDetail>();

                var result = new GetOrderDto
                {
                    Id = headerResponse.Value.Id,
                    SellerId = headerResponse.Value.SellerId,
                    BuyerId = headerResponse.Value.BuyerId,
                    OrderDetails = details.Select(d => new GetAllOrderDetailDto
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
            catch (Exception)
            {
                return new Response<GetOrderDto>
                    (
                       false,
                       HttpStatusCode.InternalServerError, 
                       ResponseMessages.Error, 
                       null
                    );
            }
        }
        #endregion
    }
}
