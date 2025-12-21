namespace TestAspire.Api.Persons;

internal static class PersonsEndpoints
{
    internal static void MapPersonsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/persons")
            .WithTags("Persons")
            .RequireAuthorization();
        
        group.MapPost("/search", SearchPersons.Execute)
            .WithName("SearchPersons")
            .WithDisplayName("Search persons")
            .WithDescription("Search persons with pagination, filtering and sorting");
        
        group.MapDelete("/{id}", DeletePerson.Execute)
            .WithName("DeletePerson")
            .WithDisplayName("Delete person")
            .WithDescription("Delete a person by id");
        
        group.MapPost("/", AddPerson.Execute)
            .WithName("AddPerson")
            .WithDisplayName("Add person")
            .WithDescription("Add a new person");
    }
}