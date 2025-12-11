using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAspire.Api.Domain;

namespace TestAspire.Api.Persistence.EntityTypeConfigurations;

public class PersonETC : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("Person");
    }
}