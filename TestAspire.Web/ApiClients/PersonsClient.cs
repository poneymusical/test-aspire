using Telerik.DataSource;
using TestAspire.Shared.DTOs;

namespace TestAspire.Web.ApiClients;

public class PersonsClient(HttpClient client)
{
    public async Task AddPerson(PersonEditionDTO request, CancellationToken ct)
    {
        var response = await client.PostAsJsonAsync("/persons", request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<PersonEditionDTO> ReadPerson(Guid id, CancellationToken ct)
    {
        var response = await client.GetAsync($"persons/{id}", ct);
        response.EnsureSuccessStatusCode();
        var dto = await response.Content.ReadFromJsonAsync<PersonEditionDTO>(cancellationToken: ct);
        return dto!;
    }   

    public async Task<PersonEditionDTO> UpdatePerson(Guid id, PersonEditionDTO request, CancellationToken ct)
    {
        var response = await client.PutAsJsonAsync($"persons/{id}", request, ct);
        response.EnsureSuccessStatusCode();
        var dto = await response.Content.ReadFromJsonAsync<PersonEditionDTO>(cancellationToken: ct);
        return dto!;
    }
    
    public async Task DeletePerson(Guid id, CancellationToken ct)
    {
        var response = await client.DeleteAsync($"persons/{id}", ct);
        response.EnsureSuccessStatusCode();
    }
    
    public async Task<DataEnvelope<PersonListItemDTO>> SearchPersons(DataSourceRequest dataSourceRequest,
        CancellationToken ct)
    {
        var response = await client.PostAsJsonAsync("/persons/search", dataSourceRequest, ct);
        response.EnsureSuccessStatusCode();
        var dataEnvelope = await response.Content.ReadFromJsonAsync<DataEnvelope<PersonListItemDTO>>(ct);
        return dataEnvelope!;
    }
}