namespace TestAspire.Api.Departments;

internal static class DepartmentsEndpoints
{
    internal static void MapDepartmentsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/departments")
            .WithTags("Departments")
            .RequireAuthorization();
        
        group.MapGet("/", GetAllDepartments.Execute)
            .WithName("GetAllDepartments")
            .WithDisplayName("Get all departments")
            .WithDescription("Get a list of all departments");
    }
}