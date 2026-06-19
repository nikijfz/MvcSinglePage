using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinglePageArchitecture.Models.DomainModels.OrderAggregates;
using SinglePageArchitecture.Models.DomainModels.PersonAggregates;
using SinglePageArchitecture.Models.DomainModels.ProductAggregates;

namespace SinglePageArchitecture.Models.Configurations
{
    public class OrderDetailConfiguration : IEntityTypeConfiguration<OrderDetail>
    {
        public void Configure(EntityTypeBuilder<OrderDetail> builder)
        {
            builder.ToTable("OrderDetail", "AppOrder");

            builder.HasKey(od => new { od.OrderHeaderId, od.ProductId });

            builder.HasOne<OrderHeader>()
                   .WithMany()
                   .HasForeignKey(od => od.OrderHeaderId)
                   .OnDelete(DeleteBehavior.Cascade);  

            builder.HasOne<Product>()
                   .WithMany()
                   .HasForeignKey(od => od.ProductId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
