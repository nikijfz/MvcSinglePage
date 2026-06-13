using SinglePageArchitecture.Models.DomainModels.PersonAggregates;

namespace SinglePageArchitecture.Models.Services.Contracts
{
    public interface IPersonRepository : IRepository<Person, IEnumerable<Person>>
    {
    }
}
