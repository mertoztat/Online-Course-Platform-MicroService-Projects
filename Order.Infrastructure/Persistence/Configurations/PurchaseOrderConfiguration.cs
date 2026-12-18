using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Order.Domain.Entities;
using Order.Domain.ValueObjects;

namespace Order.Infrastructure.Persistence.Configurations;

public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
{
    public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Code).IsRequired().HasMaxLength(PurchaseOrder.CodeMaxLength);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.BuyerId).IsRequired();
        builder.HasIndex(x => x.BuyerId);
        builder.Property(x => x.Status).IsRequired().HasConversion<int>();
        builder.Property(x => x.DiscountRate)
            .HasConversion(new ValueConverter<Percentage, decimal>(rate => rate.Value, value => new Percentage(value)))
            .HasPrecision(5, 2);
        builder.Property(x => x.PaymentId);
        builder.Property(x => x.Created).IsRequired();
        builder.Property(x => x.TotalPrice).IsRequired().HasPrecision(18, 2);
        builder.Property(x => x.TotalPriceWithAppliedDiscount).IsRequired().HasPrecision(18, 2);
        builder.Ignore(x => x.Address);
        builder.Ignore(x => x.Items);
    }
}
