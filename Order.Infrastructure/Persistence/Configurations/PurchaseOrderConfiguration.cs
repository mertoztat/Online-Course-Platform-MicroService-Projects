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
        builder.Property(x => x.CouponCode).HasMaxLength(PurchaseOrder.CouponCodeMaxLength);
        builder.Property(x => x.Created).IsRequired();
        builder.Property<uint>("xmin").IsRowVersion();
        builder.Property(x => x.TotalPrice).IsRequired().HasPrecision(18, 2);
        builder.Property(x => x.TotalPriceWithAppliedDiscount).IsRequired().HasPrecision(18, 2);
        // Address has no identity of its own: it is saved in the same row of the order (4 columns), not in a table of its own
        builder.OwnsOne(x => x.Address, address =>
        {
            address.Property(x => x.Line).IsRequired().HasMaxLength(Address.LineMaxLength);
            address.Property(x => x.District).IsRequired().HasMaxLength(Address.DistrictMaxLength);
            address.Property(x => x.City).IsRequired().HasMaxLength(Address.CityMaxLength);
            address.Property(x => x.ZipCode).IsRequired().HasMaxLength(Address.ZipCodeMaxLength);
        });
        // an order always has an address
        builder.Navigation(x => x.Address).IsRequired();

        // one order has many lines. The line doesn't know its order (no property for it), so the foreign key is a shadow property
        builder.HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey("PurchaseOrderId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        // the list is reached through the private field _items, not through the read only property
        // an order is always loaded as a whole: an order without its lines would break its rules (MarkAsPaid would say
        // "an order without a line can't be paid" for an order that has lines). Only the queries that load orders as entities
        // are affected: lists have to be projections (Select) with paging and batch jobs have to work in groups
        builder.Navigation(x => x.Items).UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
