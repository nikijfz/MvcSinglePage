using SinglePageArchitecture.Models.Frameworks;

namespace SinglePageArchitecture.Models.DomainModels.PersonAggregates
{
    public class Person: IDbSetEntity
    {
        public Guid Id { get; set; }
        public Guid GuidKey { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsDeleted { get; set; }
    }
}
