using Microsoft.EntityFrameworkCore;
using secondapi.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace secondapi.Infrastructure.Data.Configurations;



public class PhoneNumberConfiguration : IEntityTypeConfiguration<PhoneNumber> 
{
    public void Configure(EntityTypeBuilder<PhoneNumber> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Value).IsRequired().HasMaxLength(15);
        builder.Property(u => u.Type).IsRequired();
        builder.HasOne(p => p.User)
               .WithMany(u => u.PhoneNumbers)
               .HasForeignKey(p => p.UserId);
    }

}