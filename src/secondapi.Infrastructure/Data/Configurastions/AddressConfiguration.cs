using Microsoft.EntityFrameworkCore;
using secondapi.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace secondapi.Infrastructure.Data.Configurations;


public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Detail).IsRequired().HasMaxLength(500);
        builder.HasOne(u => u.User)
               .WithMany(p => p.Addresses)
               .HasForeignKey(p => p.UserId);
    }
}