using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.EntityFrameworkCore.EntityTypeConfiguration
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {
            builder.ToTable("Membership");

            builder.HasData(
                new Membership
                {
                    Id = 1,
                    Type = MembershipType.Basic,
                    BorrowLimit = 3,
                    IsUnlimited = false,
                    Price = 0
                },
                new Membership
                {
                    Id = 2,
                    Type = MembershipType.Premium,
                    BorrowLimit = 10,
                    IsUnlimited = false,
                    Price = 99
                },
                new Membership
                {
                    Id = 3,
                    Type = MembershipType.VIP,
                    BorrowLimit = 0,
                    IsUnlimited = true,
                    Price = 199
                }
            );
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Price)
                .IsRequired().
                HasPrecision(18, 2); ;
            
            builder.Property(x => x.Type)
                .IsRequired();

            builder.Property(x => x.IsUnlimited).IsRequired();
            
            builder.HasMany(x => x.Users)
               .WithOne(x => x.Membership)
               .HasForeignKey(x => x.MembershipId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
