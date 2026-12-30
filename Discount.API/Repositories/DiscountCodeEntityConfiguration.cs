using Discount.API.Features.Discounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MongoDB.EntityFrameworkCore.Extensions;

namespace Discount.API.Repositories;

public class DiscountCodeEntityConfiguration : IEntityTypeConfiguration<DiscountCode>
{
    public void Configure(EntityTypeBuilder<DiscountCode> builder)
    {
        //collection - document - field
        builder.ToCollection("discountCodes");
        builder.HasKey(discountCode => discountCode.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.UserId).HasElementName("userId");
        builder.Property(x => x.UsedBy).HasElementName("usedBy");
        builder.Property(x => x.Rate).HasElementName("rate");
        builder.Property(x => x.Code).HasElementName("code").HasMaxLength(10);
        builder.Property(x => x.Created).HasElementName("created");
        builder.Property(x => x.Updated).HasElementName("updated");
        builder.Property(x => x.Expired).HasElementName("expired");
    }
}
