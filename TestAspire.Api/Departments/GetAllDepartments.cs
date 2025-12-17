using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using TestAspire.Api.Domain;
using TestAspire.Api.Persistence;
using TestAspire.Shared;
using TestAspire.Shared.DTOs;

namespace TestAspire.Api.Departments;

internal static class GetAllDepartments
{
    internal static async Task<Ok<List<DepartmentDTO>>> Execute(AppDbContext dbContext, CancellationToken ct)
    {
        var data = await dbContext.Set<Department>()
            .Select(d => new DepartmentDTO
            {
                Id = d.Id,
                Name = d.Name
            }).ToListAsync(ct);
        return TypedResults.Ok(data);
    }
}