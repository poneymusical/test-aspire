using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Telerik.DataSource;
using Telerik.DataSource.Extensions;
using TestAspire.Api.Domain;
using TestAspire.Api.Persistence;
using TestAspire.DTOs;

namespace TestAspire.Api.Persons;

internal static class SearchPersons
{
    internal static async Task<Ok<DataEnvelope<PersonListItemDTO>>> Execute([FromBody]DataSourceRequest gridRequest, 
        AppDbContext dbContext, CancellationToken ct)
    {
        var queryable = dbContext.Set<Person>().AsNoTracking();
        var dataSourceResult = await queryable.ToDataSourceResultAsync(gridRequest, person => 
            new PersonListItemDTO(person.Id, person.Firstname, person.Lastname, person.BirthDate));
        var dataEnvelope = new DataEnvelope<PersonListItemDTO>
        {
            Data = dataSourceResult.Data.Cast<PersonListItemDTO>().ToList(),
            TotalCount = dataSourceResult.Total
        };
        return TypedResults.Ok(dataEnvelope);
    }
}