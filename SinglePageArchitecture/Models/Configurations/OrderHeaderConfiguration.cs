using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinglePageArchitecture.Models.DomainModels.OrderAggregates;
using SinglePageArchitecture.Models.DomainModels.PersonAggregates;

namespace SinglePageArchitecture.Models.Configurations
{
    public class OrderHeaderConfiguration : IEntityTypeConfiguration<OrderHeader>
    {
        public void Configure(EntityTypeBuilder<OrderHeader> builder)
        {
            builder.ToTable("OrderHeader", "Orders");

            builder.HasKey(oh => oh.Id);

            builder.HasOne<Person>()
                  .WithMany()
                  .HasForeignKey(oh => oh.SellerId)
                  .OnDelete(DeleteBehavior.NoAction); 

            builder.HasOne<Person>()
                   .WithMany()
                   .HasForeignKey(oh => oh.BuyerId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
