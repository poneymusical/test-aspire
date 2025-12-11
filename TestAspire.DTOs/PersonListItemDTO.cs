namespace TestAspire.DTOs;

public record PersonListItemDTO(Guid Id, string Firstname, string Lastname, DateOnly BirthDate);