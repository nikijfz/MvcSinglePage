namespace SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos
{
    public class GetOrderDto
    {
        public Guid Id { get; set; }
        public Guid SellerId { get; set; }
        public Guid BuyerId { get; set; }
        public string BuyerName { get; set; }
        public List<GetOrderDetailItemsDto> OrderDetails { get; set; } = new();
        public decimal TotalAmount => OrderDetails.Sum(x => x.UnitPrice * x.Amount);
    }
}
