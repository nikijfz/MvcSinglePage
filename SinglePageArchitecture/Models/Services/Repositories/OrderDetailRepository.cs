namespace SinglePageArchitecture.Models.Services.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using SinglePageArchitecture.Frameworks;
    using SinglePageArchitecture.Frameworks.ResponseFrameworks;
    using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
    using SinglePageArchitecture.Models.DomainModels.OrderAggregates;
    using SinglePageArchitecture.Models.Services.Contracts;
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;

    public class OrderDetailRepository : IOrderDetailRepository
    {
        #region [- Private Fields() -]
        private readonly ProjectDbContext _context;
        #endregion

        #region [- Ctor() -]
        public OrderDetailRepository(ProjectDbContext context)
        {
            _context = context;
        }
        #endregion

        #region [- Insert() -]
        public async Task<IResponse<OrderDetail>> Insert(OrderDetail orderDetail)
        {
            try
            {
                _context.Set<OrderDetail>().Add(orderDetail);
                await _context.SaveChangesAsync();
                return new Response<OrderDetail>
                    (
                       true,
                       HttpStatusCode.Created,
                       ResponseMessages.SuccessfullOperation,
                       orderDetail
                    );
            }
            catch (Exception)
            {
                return new Response<OrderDetail>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- Update() -]
        public async Task<IResponse<OrderDetail>> UpdateAsync(OrderDetail orderDetail)
        {
            try
            {
                var existingOrderDetail = await _context.Set<OrderDetail>()
                    .FindAsync(orderDetail.OrderHeaderId, orderDetail.ProductId);

                _context.Entry(existingOrderDetail!).CurrentValues.SetValues(orderDetail);
                await _context.SaveChangesAsync();
                return new Response<OrderDetail>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       orderDetail
                    );
            }
            catch (Exception)
            {
                return new Response<OrderDetail>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- Delete() -]
        public async Task<IResponse<OrderDetail>> DeleteAsync(OrderDetail orderDetail)
        {
            try
            {
                _context.Entry(orderDetail).State = EntityState.Deleted;
                await _context.SaveChangesAsync();
                return new Response<OrderDetail>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       orderDetail
                    );
            }
            catch (Exception)
            {
                return new Response<OrderDetail>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- SelectAll() -]
        public async Task<IResponse<IEnumerable<OrderDetail>>> SelectAll()
        {
            try
            {
                var orderDetails = await _context.Set<OrderDetail>().AsNoTracking().ToListAsync();
                return new Response<IEnumerable<OrderDetail>>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       orderDetails
                    );
            }
            catch (Exception)
            {
                return new Response<IEnumerable<OrderDetail>>
                    (
                       false,
                       HttpStatusCode.InternalServerError,
                       ResponseMessages.Error,
                       null
                    );
            }
        }
        #endregion

        #region [- SelectById() -]
        public async Task<IResponse<OrderDetail>> SelectById(OrderDetail orderDetail)
        {
            try
            {
                // جستجو بر اساس کلید ترکیبی
                var responseValue = await _context.Set<OrderDetail>()
                    .FindAsync(orderDetail.OrderHeaderId, orderDetail.ProductId);

                return responseValue is null ?
                    new Response<OrderDetail>
                    (
                        false,
                        HttpStatusCode.UnprocessableContent,
                        ResponseMessages.NullInput,
                        null
                    ) :
                    new Response<OrderDetail>
                    (
                        true,
                        HttpStatusCode.OK,
                        ResponseMessages.SuccessfullOperation,
                        responseValue
                    );
            }
            catch (Exception)
            {
                return new Response<OrderDetail>
                    (
                       false,
                       HttpStatusCode.UnprocessableContent,
                       ResponseMessages.NullInput,
                       null
                    );
            }
        }
        #endregion
    }
}
