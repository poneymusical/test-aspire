using TestAspire.Api.Domain;
using TestAspire.Shared.DTOs;

namespace TestAspire.Api.Persons;

internal static class PersonsExtensions
{
    internal static PersonEditionDTO ToDTO(this Person person) => new()
        {
            Id = person.Id,
            Firstname = person.Firstname,
            Lastname = person.Lastname,
            BirthDate = person.BirthDate
        };
}