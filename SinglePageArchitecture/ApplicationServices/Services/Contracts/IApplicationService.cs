using SinglePageArchitecture.Frameworks.ResponseFrameworks.Contracts;

namespace SinglePageArchitecture.ApplicationServices.Services.Contracts
{
    public interface IApplicationService<TPost, TPut, TDelete, TGetAll, TGet>
    {
        Task<IResponse<TPost>> PostAsync(TPost obj);
        Task<IResponse<TPut>> PutAsync(TPut obj);
        Task<IResponse<TDelete>> DeleteAsync(TDelete obj);
        Task<IResponse<List<TGetAll>>> GetAllAsync();
        Task<IResponse<TGet>> GetByIdAsync(TGet obj);
    }
}
