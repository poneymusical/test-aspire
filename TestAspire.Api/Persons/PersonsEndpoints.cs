namespace TestAspire.Api.Persons;

internal static class PersonsEndpoints
{
    internal static void MapPersonsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/persons")
            .WithTags("Persons");
        
        group.MapPost("/search", SearchPersons.Execute)
            .WithName("SearchPersons")
            .WithDisplayName("Search persons")
            .WithDescription("Search persons with pagination, filtering and sorting");
    }
}