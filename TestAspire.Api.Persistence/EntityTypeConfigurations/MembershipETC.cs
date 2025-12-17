using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAspire.Api.Domain;

namespace TestAspire.Api.Persistence.EntityTypeConfigurations;

public class MembershipETC : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("Membership");
        builder.HasOne(m => m.Person).WithMany(p => p.Memberships).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(m => m.Department).WithMany().OnDelete(DeleteBehavior.Cascade);
    }
}