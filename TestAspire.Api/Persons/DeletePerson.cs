using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using TestAspire.Api.Domain;
using TestAspire.Api.Persistence;
using TestAspire.Shared.Validation;

namespace TestAspire.Api.Persons;

internal static class DeletePerson
{
    internal static async Task<Results<NoContent, NotFound>> Execute(
        [NotEmpty] Guid id, 
        AppDbContext dbContext, 
        CancellationToken ct)
    {
        var person = await dbContext.Set<Person>()
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (person is null)
            return TypedResults.NotFound();
        
        dbContext.Set<Person>().Remove(person);
        await dbContext.SaveChangesAsync(ct);
        
        return TypedResults.NoContent();
    }
}