namespace SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos
{
    public class PutOrderHeaderDto
    {
        public Guid Id { get; set; } 
        public Guid SellerId { get; set; }
        public Guid BuyerId { get; set; }
        public List<PutOrderDetailDto> OrderDetails { get; set; } = new();
    }
}
