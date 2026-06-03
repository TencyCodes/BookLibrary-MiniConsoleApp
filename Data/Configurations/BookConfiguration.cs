
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BookLibrary.Entities;

namespace BookLibrary.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder) //add columnname for every property 
    {
        builder.HasKey(b=>b.Id);

        builder.ToTable("Books");

        builder
            .Property(b=>b.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder
            .Property(b=>b.Title)
            .IsRequired()
            .HasMaxLength(200);
         builder
            .Property(b => b.ISBN)
            .IsRequired()
            .HasMaxLength(20);
        builder
            .Property(b=>b.Pages)
            .IsRequired();
        builder
            .Property(b => b.PublishedOn)
            .IsRequired()
            .HasColumnType("date");
        builder
            .Property(b => b.AuthorId)
            .IsRequired();

        builder
            .Property(b => b.CategoryId)
            .IsRequired();
        builder
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasOne(b => b.Category)
            .WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder
            .HasIndex(b => b.ISBN)
            .IsUnique();
    }

}
