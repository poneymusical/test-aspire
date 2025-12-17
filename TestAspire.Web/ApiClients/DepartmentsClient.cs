using TestAspire.Shared;
using TestAspire.Shared.DTOs;

namespace TestAspire.Web.ApiClients;

public class DepartmentsClient(HttpClient client)
{
    public async Task<List<DepartmentDTO>> GetAllDepartments(CancellationToken ct)
    {
        var response = await client.GetAsync("/departments", ct);
        response.EnsureSuccessStatusCode();
        var departments = await response.Content.ReadFromJsonAsync<List<DepartmentDTO>>(ct);
        return departments!;
    }
}