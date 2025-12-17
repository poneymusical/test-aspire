using Microsoft.AspNetCore.Http.HttpResults;
using TestAspire.Api.Persistence;

namespace TestAspire.Api.Persons;

internal static class EditPerson
{
    internal static async Task<Ok> Execute(AppDbContext dbContext, CancellationToken ct)
    {
        return TypedResults.Ok();
    }
}