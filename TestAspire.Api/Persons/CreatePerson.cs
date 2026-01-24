using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TestAspire.Api.Domain;
using TestAspire.Api.Persistence;
using TestAspire.Shared.DTOs;

namespace TestAspire.Api.Persons;

internal static class CreatePerson
{
    internal static async Task<Created> Execute([FromBody] PersonEditionDTO request, AppDbContext dbContext, CancellationToken ct)
    {
        var person = new Person(request.Firstname, request.Lastname, request.BirthDate);
        await dbContext.AddAsync(person, ct);
        await dbContext.SaveChangesAsync(ct);
        return TypedResults.Created($"/persons/{person.Id}");
    }
}