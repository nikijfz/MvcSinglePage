namespace SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos
{
    public class PostOrderHeaderDto
    {
        public Guid SellerId { get; set; }
        public Guid BuyerId { get; set; }
        public List<PostOrderDetailDto> OrderDetails { get; set; } = new();
    }
}
