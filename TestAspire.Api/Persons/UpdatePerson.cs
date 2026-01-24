using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestAspire.Api.Domain;
using TestAspire.Api.Persistence;
using TestAspire.Shared.DTOs;
using TestAspire.Shared.Validation;

namespace TestAspire.Api.Persons;

internal static class UpdatePerson
{
    internal static async Task<Results<Ok<PersonEditionDTO>, NotFound>> Execute([NotEmpty] Guid id, [FromBody] PersonEditionDTO request, 
        AppDbContext dbContext, CancellationToken ct)
    {
        var person = await dbContext.Set<Person>()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        
        if (person is null)
            return TypedResults.NotFound();
        
        person.Firstname = request.Firstname;
        person.Lastname = request.Lastname;
        person.BirthDate = request.BirthDate;
        
        await dbContext.SaveChangesAsync(ct);
        
        return TypedResults.Ok(person.ToDTO());
    }
}