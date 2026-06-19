using Azure;
using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;

namespace SinglePageArchitecture.Models.Services.Contracts
{
    public interface IRepository<T, TCollection>
    {
        Task<IResponse<T>> Insert(T obj);
        Task<IResponse<T>> UpdateAsync(T obj);
        Task<IResponse<T>> DeleteAsync(T obj);
        Task<IResponse<TCollection>> SelectAll();
        Task<IResponse<T>> SelectById(T obj);
    }
}
