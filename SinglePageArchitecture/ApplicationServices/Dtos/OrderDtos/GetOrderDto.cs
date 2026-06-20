namespace SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos
{
    public class GetOrderDto
    {
        public Guid Id { get; set; }
        public Guid SellerId { get; set; }
        public Guid BuyerId { get; set; }
        public List<GetAllOrderDetailDto> OrderDetails { get; set; } = new();
    }
}
