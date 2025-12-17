using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Telerik.DataSource;
using Telerik.DataSource.Extensions;
using TestAspire.Api.Domain;
using TestAspire.Api.Persistence;
using TestAspire.Shared;
using TestAspire.Shared.DTOs;

namespace TestAspire.Api.Persons;

internal static class SearchPersons
{
    internal static async Task<Ok<DataEnvelope<PersonListItemDTO>>> Execute(
        [FromBody] DataSourceRequest dataSourceRequest,
        AppDbContext dbContext, CancellationToken ct)
    {
        var queryable = dbContext.Set<Person>()
            .Include(p => p.Memberships)
            .ThenInclude(m => m.Department)
            .AsNoTracking();

        //This could be done in the Blazor app directly to avoid passing the age as a property of the DTO.
        //The class is exactly the same => the code to replace the filter is strictly identical.
        ReplaceAgeFilterByBirthDateFilter(dataSourceRequest);
        queryable = ApplyMembershipsFilter(queryable, dataSourceRequest);

        var dataSourceResult = await queryable.ToDataSourceResultAsync(dataSourceRequest, person =>
            new PersonListItemDTO
            {
                Id = person.Id,
                Firstname = person.Firstname,
                Lastname = person.Lastname,
                BirthDate = person.BirthDate,
                Age = person.ComputeAge(),
                ActiveMemberships = person.Memberships.Select(m => new DepartmentDTO
                {
                    Id = m.Department.Id,
                    Name = m.Department.Name
                }).ToList()
            });

        var dataEnvelope = new DataEnvelope<PersonListItemDTO>
        {
            Data = dataSourceResult.Data.Cast<PersonListItemDTO>().ToList(),
            TotalCount = dataSourceResult.Total
        };
        return TypedResults.Ok(dataEnvelope);
    }

    private static IQueryable<Person> ApplyMembershipsFilter(IQueryable<Person> queryable, DataSourceRequest dataSourceRequest)
    {
        var activeMembershipsIFilter = dataSourceRequest.Filters
            .FirstOrDefault(ifd =>
                ifd is CompositeFilterDescriptor cfd
                && cfd.FilterDescriptors.Cast<FilterDescriptor>()
                    .Any(fd => fd.Member == nameof(PersonListItemDTO.ActiveMemberships)));

        if (activeMembershipsIFilter is null)
            return queryable;
        
        var activeMembershipsIFilterIndex = dataSourceRequest.Filters.IndexOf(activeMembershipsIFilter);
        dataSourceRequest.Filters.RemoveAt(activeMembershipsIFilterIndex);
        
        var departmentIds = ((CompositeFilterDescriptor)activeMembershipsIFilter).FilterDescriptors
            .Cast<FilterDescriptor>()
            .Select(fd => Guid.Parse((string)fd.Value))
            .ToList(); //This ToList is required otherwise the filter does not work (don't know why)
        
        queryable = queryable.Where(p => p.Memberships.Any(m => departmentIds.Contains(m.Department.Id)));
        return queryable;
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