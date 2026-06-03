
using BookLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLibrary.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c=>c.Id);

        builder.ToTable("Categories");

        builder
            .Property(c=>c.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder
            .Property(c=>c.Name)
            .IsRequired()
            .HasMaxLength(50)
            .HasColumnType("nvarchar(50)");
        builder
            .Property(c=>c.Description)
            .IsRequired(false)
            .HasColumnType("nvarchar(500)");
        builder
            .HasMany(c=>c.Books)
            .WithOne(b=>b.Category)
            .HasForeignKey(b=>b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
