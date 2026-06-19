using SinglePageArchitecture.Models.Frameworks;

namespace SinglePageArchitecture.Models.DomainModels.OrderAggregates
{
    public class OrderHeader : IDbSetEntity
    {
        public Guid Id { get; set; }
        public Guid SellerId { get; set; }
        public Guid BuyerId { get; set; }
    }

}
