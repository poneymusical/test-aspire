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
    internal static async Task<Ok<DataEnvelope<PersonListItemDTO>>> Execute(
        [FromBody] DataSourceRequest dataSourceRequest,
        AppDbContext dbContext, CancellationToken ct)
    {
        var queryable = dbContext.Set<Person>().AsNoTracking();

        //This could be done in the Blazor app directly to avoid passing the age as a property of the DTO.
        //The class is exactly the same => the code to replace the filter is strictly identical.
        ReplaceAgeFilterByBirthDateFilter(dataSourceRequest);
        
        var dataSourceResult = await queryable.ToDataSourceResultAsync(dataSourceRequest, person =>
            new PersonListItemDTO(person.Id, person.Firstname, person.Lastname, person.BirthDate));

        var dataEnvelope = new DataEnvelope<PersonListItemDTO>
        {
            Data = dataSourceResult.Data.Cast<PersonListItemDTO>().ToList(),
            TotalCount = dataSourceResult.Total
        };
        return TypedResults.Ok(dataEnvelope);
    }

    private static void ReplaceAgeFilterByBirthDateFilter(DataSourceRequest dataSourceRequest)
    {
        var ageIFilter = dataSourceRequest.Filters
            .FirstOrDefault(ifd =>
                ifd is CompositeFilterDescriptor cfd
                && cfd.FilterDescriptors.Cast<FilterDescriptor>()
                    .Any(fd => fd.Member == nameof(PersonListItemDTO.Age)));

        if (ageIFilter is null)
            return;

        var ageIFilterIndex = dataSourceRequest.Filters.IndexOf(ageIFilter);
        dataSourceRequest.Filters.RemoveAt(ageIFilterIndex);
        dataSourceRequest.Filters.Insert(ageIFilterIndex, ConvertAgeFilterToBirthDateFilter(ageIFilter)); 
    }
    
    private static IFilterDescriptor ConvertAgeFilterToBirthDateFilter(IFilterDescriptor iFilterDescriptor)
    {
        switch (iFilterDescriptor)
        {
            case CompositeFilterDescriptor compositeFilter:
                var convertedFilter = new CompositeFilterDescriptor
                {
                    LogicalOperator = compositeFilter.LogicalOperator,
                    FilterDescriptors = []
                };
                convertedFilter.FilterDescriptors.AddRange(
                    compositeFilter.FilterDescriptors.Select(ConvertAgeFilterToBirthDateFilter));
                return convertedFilter;
            case FilterDescriptor filterDescriptor:
                return ConvertAgeFilterToBirthDateFilter(filterDescriptor);
            default:
                throw new ArgumentOutOfRangeException(nameof(iFilterDescriptor), "Unsupported filter type");
        }
    }

    private static IFilterDescriptor ConvertAgeFilterToBirthDateFilter(FilterDescriptor filterDescriptor)
    {
        var age = (short)filterDescriptor.Value;
        switch (filterDescriptor.Operator)
        {
            case FilterOperator.IsGreaterThan:
                //If age > 10 at 2025-01-01 -> birthdate <= 2014-01-01
                return new FilterDescriptor
                {
                    Member = nameof(Person.BirthDate),
                    Operator = FilterOperator.IsLessThanOrEqualTo,
                    Value = ConvertAgeToThresholdBirthDate(age + 1)
                };
            case FilterOperator.IsGreaterThanOrEqualTo:
                //If age >= 10 at 2025-01-01 -> birthdate <= 2015-01-01
                return new FilterDescriptor
                {
                    Member = nameof(Person.BirthDate),
                    Operator = FilterOperator.IsLessThanOrEqualTo,
                    Value = ConvertAgeToThresholdBirthDate(age)
                };
            case FilterOperator.IsLessThan:
                //If age < 10 at 2025-01-01 -> birthdate > 2015-01-01
                return new FilterDescriptor
                {
                    Member = nameof(Person.BirthDate),
                    Operator = FilterOperator.IsGreaterThan,
                    Value = ConvertAgeToThresholdBirthDate(age)
                };
            case FilterOperator.IsLessThanOrEqualTo:
                //If age <= 10 at 2025-01-01 -> birthdate > 2014-01-01
                return new FilterDescriptor
                {
                    Member = nameof(Person.BirthDate),
                    Operator = FilterOperator.IsGreaterThan,
                    Value = ConvertAgeToThresholdBirthDate(age + 1)
                };
            case FilterOperator.IsEqualTo:
                //if age == 10 at 2025-01-01 -> birthdate > 2014-01-01 and birthdate <= 2015-01-01
                return new CompositeFilterDescriptor
                {
                    LogicalOperator = FilterCompositionLogicalOperator.And,
                    FilterDescriptors =
                    [
                        new FilterDescriptor
                        {
                            Member = nameof(Person.BirthDate),
                            Operator = FilterOperator.IsGreaterThan,
                            Value = ConvertAgeToThresholdBirthDate(age + 1)
                        },
                        new FilterDescriptor
                        {
                            Member = nameof(Person.BirthDate), 
                            Operator = FilterOperator.IsLessThanOrEqualTo,
                            Value = ConvertAgeToThresholdBirthDate(age)
                        }
                    ]
                };
            case FilterOperator.IsNotEqualTo:
                //If age != 10 at 2025-01-01 -> birthdate <= 2014-01-01 or birthdate > 2015-01-01
                return new CompositeFilterDescriptor
                {
                    LogicalOperator = FilterCompositionLogicalOperator.Or,
                    FilterDescriptors =
                    [
                        new FilterDescriptor
                        {
                            Member = nameof(Person.BirthDate),
                            Operator = FilterOperator.IsLessThanOrEqualTo,
                            Value = ConvertAgeToThresholdBirthDate(age + 1)
                        },
                        new FilterDescriptor
                        {
                            Member = nameof(Person.BirthDate), 
                            Operator = FilterOperator.IsGreaterThan,
                            Value = ConvertAgeToThresholdBirthDate(age)
                        }
                    ]
                };
            default:
                throw new ArgumentOutOfRangeException(nameof(filterDescriptor), "Unsupported filter operator");
        }
    }
    
    private static DateOnly ConvertAgeToThresholdBirthDate(int age) =>
        DateOnly.FromDateTime(DateTime.Today).AddYears(-age);
}