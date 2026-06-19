namespace SinglePageArchitecture.ApplicationServices.Dtos.OrderDtos
{
    public class PutOrderDetailDto
    {
        public Guid ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}
