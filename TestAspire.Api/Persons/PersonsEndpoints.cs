namespace TestAspire.Api.Persons;

internal static class PersonsEndpoints
{
    internal static void MapPersonsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/persons")
            .WithTags("Persons")
            .RequireAuthorization();
        
        group.MapPost("/", CreatePerson.Execute)
            .WithName("CreatePerson")
            .WithDisplayName("Create person")
            .WithDescription("Creates a new person");
        
        group.MapGet("/{id}", ReadPerson.Execute)
            .WithName("ReadPerson")
            .WithDisplayName("Read person")
            .WithDescription("Reads a person by id");
        
        group.MapPut("/{id}", UpdatePerson.Execute)
            .WithName("UpdatePerson")
            .WithDisplayName("Update person")
            .WithDescription("Updates an existing person");
        
        group.MapDelete("/{id}", DeletePerson.Execute)
            .WithName("DeletePerson")
            .WithDisplayName("Delete person")
            .WithDescription("Deletes a person by id");
        
        group.MapPost("/search", SearchPersons.Execute)
            .WithName("SearchPersons")
            .WithDisplayName("Search persons")
            .WithDescription("Searches persons with pagination, filtering and sorting");
    }
}