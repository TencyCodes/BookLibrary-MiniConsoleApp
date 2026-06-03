
using BookLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookLibrary.Data.Configurations;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.HasKey(a=>a.Id);

        builder.ToTable("Authors");

        builder
            .Property(a=>a.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder
            .Property(a=>a.FirstName)
            .IsRequired()
            .HasMaxLength(100);
        builder
            .Property(a=>a.LastName)
            .IsRequired()
            .HasMaxLength(100);
        builder
            .Property(a=>a.BirthDate)
            .IsRequired(false);
        builder
            .Property(a=>a.Bio)
            .IsRequired(false);
        builder
            .HasMany(a=>a.Books)
            .WithOne(b=>b.Author)
            .HasForeignKey(b=>b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
