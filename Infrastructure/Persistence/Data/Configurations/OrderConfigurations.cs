namespace Persistence.Data.Configurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Domain.Entities.OrderModule.Order>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.OrderModule.Order> builder)
        {
            builder.OwnsOne(o => o.ShippingAddress, a => a.WithOwner());
            builder.HasMany(o => o.OrderItems).WithOne().OnDelete(DeleteBehavior.Cascade);
            builder.Property(o => o.PaymentStatus).HasConversion(
                ps => ps.ToString(), ps => Enum.Parse<OrderPaymentStatus>(ps));
            builder.HasOne(o => o.DeliveryMethod).WithMany().OnDelete(DeleteBehavior.SetNull);
            builder.Property(o => o.SubTotal).HasColumnType("decimal(18,4)");
        }
    }
}
