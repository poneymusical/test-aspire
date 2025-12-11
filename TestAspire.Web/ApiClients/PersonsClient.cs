using Telerik.DataSource;
using TestAspire.DTOs;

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
}