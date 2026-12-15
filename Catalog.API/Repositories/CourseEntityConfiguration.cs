using Catalog.API.Features.Courses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MongoDB.EntityFrameworkCore.Extensions;

namespace Catalog.API.Repositories;

public class CourseEntityConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        //collection - document - field
        builder.ToCollection("courses");
        builder.HasKey(course => course.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Name).HasElementName("name").HasMaxLength(100);
        builder.Property(x => x.Description).HasElementName("description").HasMaxLength(1000);
        builder.Property(x => x.CreatedDate).HasElementName("createdDate");
        builder.Property(x => x.CreatedDate).HasElementName("createdDate");
        builder.Property(x => x.UserId).HasElementName("userId");
        builder.Property(x => x.CategoryId).HasElementName("categoryId");
        builder.Property(x => x.ImageUrl).HasElementName("imageUrl");
        builder.Ignore(x => x.Category);
        builder.OwnsOne(c => c.Feature, cfg =>
        {
            cfg.HasElementName("feature");
            cfg.Property(x => x.Duration).HasElementName("duration");
            cfg.Property(x => x.Rating).HasElementName("rating");
            cfg.Property(x => x.EducatorName).HasElementName("educatorName").HasMaxLength(100);
        });
    }
}