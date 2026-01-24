using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using TestAspire.Api.Domain;
using TestAspire.Api.Persistence;
using TestAspire.Shared.DTOs;
using TestAspire.Shared.Validation;

namespace TestAspire.Api.Persons;

internal static class ReadPerson
{
    internal static async Task<Results<Ok<PersonEditionDTO>, NotFound>> Execute([NotEmpty] Guid id, 
        AppDbContext dbContext, CancellationToken ct)
    {
        var person = await dbContext.Set<Person>()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (person is null)
            return TypedResults.NotFound();
        
        return TypedResults.Ok(person.ToDTO());
    }
}