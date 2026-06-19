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
            catch (DbUpdateException ex) // 👈 این بخش را اضافه کنید
            {
                // خطای اصلی دیتابیس را در پنجره Output چاپ کن
                var innerEx = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                System.Diagnostics.Debug.WriteLine("--- DB ERROR DETAIL: " + innerEx);

                return new Response<OrderHeader>(false, HttpStatusCode.InternalServerError, innerEx, null);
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

        #region [- Update() -]
        public async Task<IResponse<OrderHeader>> UpdateAsync(OrderHeader orderHeader)
        {
            try
            {
                var existingOrderHeader = await _context.Set<OrderHeader>().FindAsync(orderHeader.Id);

                _context.Entry(existingOrderHeader!).CurrentValues.SetValues(orderHeader);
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
