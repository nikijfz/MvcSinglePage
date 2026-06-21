using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.Models.DomainModels.OrderAggregates;
using SinglePageArchitecture.Frameworks.ResponseFrameworks;
using SinglePageArchitecture.Models.Services.Contracts;
using SinglePageArchitecture.Frameworks;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace SinglePageArchitecture.Models.Services.Repositories
{
    public class OrderHeaderRepository : IOrderHeaderRepository
    {
        #region [- Private Fields() -]
        private readonly ProjectDbContext _context;
        #endregion

        #region [- Ctor() -]
        public OrderHeaderRepository(ProjectDbContext context)
        {
            _context = context;
        }
        #endregion

        #region [- Insert() -]
        public async Task<IResponse<OrderHeader>> Insert(OrderHeader orderHeader)
        {
            try
            {
                _context.Set<OrderHeader>().Add(orderHeader);
                await _context.SaveChangesAsync();
                return new Response<OrderHeader>
                    (
                       true,
                       HttpStatusCode.Created,
                       ResponseMessages.SuccessfullOperation,
                       orderHeader
                    );
            }
            catch (Exception)
            {
                return new Response<OrderHeader>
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
        public async Task<IResponse<OrderHeader>> DeleteAsync(OrderHeader orderHeader)
        {
            try
            {
                _context.Entry(orderHeader).State = EntityState.Deleted;
                await _context.SaveChangesAsync();
                return new Response<OrderHeader>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       orderHeader
                    );
            }
            catch (Exception)
            {
                return new Response<OrderHeader>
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
        public async Task<IResponse<IEnumerable<OrderHeader>>> SelectAll()
        {
            try
            {
                var orderHeaders = await _context.Set<OrderHeader>().AsNoTracking().ToListAsync();
                return new Response<IEnumerable<OrderHeader>>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       orderHeaders
                    );
            }
            catch (Exception)
            {
                return new Response<IEnumerable<OrderHeader>>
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
        public async Task<IResponse<OrderHeader>> SelectById(OrderHeader orderHeader)
        {
            try
            {
                var responseValue = await _context.Set<OrderHeader>().FindAsync(orderHeader.Id);
                return responseValue is null ?
                    new Response<OrderHeader>
                    (
                        false,
                        HttpStatusCode.UnprocessableContent,
                        ResponseMessages.NullInput,
                        null
                    ) :
                    new Response<OrderHeader>
                    (
                        true,
                        HttpStatusCode.OK,
                        ResponseMessages.SuccessfullOperation,
                        responseValue
                    );
            }
            catch (Exception)
            {
                return new Response<OrderHeader>
                    (
                       false,
                       HttpStatusCode.UnprocessableContent,
                       ResponseMessages.NullInput,
                       null
                    );
            }
        }
        #endregion

        #region [- SelectAllWithDetails() -]
        public async Task<IResponse<IEnumerable<OrderHeader>>> SelectAllWithDetails()
        {
            try
            {
                var orderHeaders = await _context.Set<OrderHeader>()
                    .Include("OrderDetails")
                    .AsNoTracking()
                    .ToListAsync();

                return new Response<IEnumerable<OrderHeader>>
                (
                    true,
                    HttpStatusCode.OK,
                    ResponseMessages.SuccessfullOperation,
                    orderHeaders
                );
            }
            catch (Exception)
            {
                return new Response<IEnumerable<OrderHeader>>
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
