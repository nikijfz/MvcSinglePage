namespace SinglePageArchitecture.ApplicationServices.Dtos.ProductDtos
{
    public class DeleteProductDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string RecordDescription { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
