using Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.OwnsOne(o => o.ShippingAddress,sh => sh.WithOwner());
            builder.HasMany(o => o.OrderItems).WithOne();
            //builder.HasOne(o => o.DeliveryMethod).WithMany().OnDelete(DeleteBehavior.SetNull);
            builder.Property(o => o.PaymentStatus).HasConversion(
                py => py.ToString(),ps =>Enum.Parse<OrderPaymentStatus>(ps));
            builder.Property(o=>o.subtotal).HasColumnType("decimal(18,2)");
        }
    }
}
