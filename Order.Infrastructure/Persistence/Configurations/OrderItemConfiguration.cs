using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items");

        builder.HasKey(x => x.Id);
        // the order doesn't give an id to its lines: EF Core generates it when the line is saved
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.ProductId).IsRequired();
        builder.Property(x => x.ProductName).IsRequired().HasMaxLength(OrderItem.ProductNameMaxLength);
        builder.Property(x => x.UnitPrice).IsRequired().HasPrecision(18, 2);

        // the domain doesn't allow the same product twice in an order (PurchaseOrder.AddItem), the database guarantees it too.
        // "PurchaseOrderId" is the shadow foreign key that was defined in PurchaseOrderConfiguration
        builder.HasIndex("PurchaseOrderId", nameof(OrderItem.ProductId)).IsUnique();
    }
}
