using Microsoft.EntityFrameworkCore;
using SinglePageArchitecture.Frameworks;
using SinglePageArchitecture.Frameworks.ResponseFrameworks;
using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;
using SinglePageArchitecture.Models.DomainModels.ProductAggregates;
using SinglePageArchitecture.Models.Services.Contracts;
using System.Net;

namespace SinglePageArchitecture.Models.Services.Repositories
{
    public class ProductRepository : IProductRepository
    {
        #region [- Private Fields() -]
        private readonly ProjectDbContext _context;
        #endregion

        #region [- Ctor() -]
        public ProductRepository(ProjectDbContext context)
        {
            _context = context;
        }
        #endregion

        #region [- Insert() -]
        public async Task<IResponse<Product>> Insert(Product product)
        {
            try
            {
                _context.Set<Product>().Add(product);
                await _context.SaveChangesAsync();
                return new Response<Product>
                    (
                       true,
                       HttpStatusCode.Created,
                       ResponseMessages.SuccessfullOperation,
                       product
                    );
            }
            catch (Exception)
            {
                return new Response<Product>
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
        public async Task<IResponse<Product>> UpdateAsync(Product product)
        {
            try
            {
                var existingProduct = await _context.Set<Product>().FindAsync(product.Id);
                _context.Entry(existingProduct!).CurrentValues.SetValues(product);
                await _context.SaveChangesAsync();
                return new Response<Product>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       product
                    );
            }
            catch (Exception)
            {
                return new Response<Product>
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
        public async Task<IResponse<Product>> DeleteAsync(Product product)
        {
            try
            {
                _context.Entry(product).State = EntityState.Deleted;
                await _context.SaveChangesAsync();
                return new Response<Product>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       product
                    );
            }
            catch (Exception)
            {
                return new Response<Product>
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
        public async Task<IResponse<IEnumerable<Product>>> SelectAll()
        {
            try
            {
                var product = await _context.Set<Product>().AsNoTracking().ToListAsync();
                return new Response<IEnumerable<Product>>
                    (
                       true,
                       HttpStatusCode.OK,
                       ResponseMessages.SuccessfullOperation,
                       product
                    );
            }
            catch (Exception)
            {
                return new Response<IEnumerable<Product>>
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
        public async Task<IResponse<Product>> SelectById(Product product)
        {
            try
            {
                var responseValue = await _context.Set<Product>().FindAsync(product.Id);
                return responseValue is null ?
                    new Response<Product>
                    (
                        false,
                        HttpStatusCode.UnprocessableContent,
                        ResponseMessages.NullInput,
                        null
                    ) :
                    new Response<Product>
                    (
                        true,
                        HttpStatusCode.OK,
                        ResponseMessages.SuccessfullOperation,
                        responseValue
                    );
            }
            catch (Exception)
            {
                return new Response<Product>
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
