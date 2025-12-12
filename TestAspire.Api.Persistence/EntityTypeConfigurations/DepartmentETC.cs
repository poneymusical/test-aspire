using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAspire.Api.Domain;

namespace TestAspire.Api.Persistence.EntityTypeConfigurations;

public class DepartmentETC : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Department");
    }
}