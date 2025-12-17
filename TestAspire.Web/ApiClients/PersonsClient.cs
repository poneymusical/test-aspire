using Telerik.DataSource;
using TestAspire.Shared.DTOs;

namespace TestAspire.Web.ApiClients;

public class PersonsClient(HttpClient client)
{
    public async Task<DataEnvelope<PersonListItemDTO>> SearchPersons(DataSourceRequest dataSourceRequest,
        CancellationToken ct)
    {
        var response = await client.PostAsJsonAsync("/persons/search", dataSourceRequest, ct);
        response.EnsureSuccessStatusCode();
        var dataEnvelope = await response.Content.ReadFromJsonAsync<DataEnvelope<PersonListItemDTO>>(ct);
        return dataEnvelope!;
    }
    
    public async Task DeletePerson(Guid id, CancellationToken ct)
    {
        var response = await client.DeleteAsync($"persons/{id}", ct);
        response.EnsureSuccessStatusCode();
    }
    
    public async Task AddPerson(AddPersonDTO request, CancellationToken ct)
    {
        var response = await client.PostAsJsonAsync("/persons", request, ct);
        response.EnsureSuccessStatusCode();
    }
}