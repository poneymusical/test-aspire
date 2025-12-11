using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using TestAspire.Api.Domain;
using TestAspire.Api.Persistence;

namespace TestAspire.Api.Persons;

internal static class SearchPersons
{
    internal static async Task<Ok<List<Person>>> Execute(AppDbContext dbContext, CancellationToken ct)
    {
        return TypedResults.Ok(await dbContext.Set<Person>().ToListAsync(ct));
    }
}