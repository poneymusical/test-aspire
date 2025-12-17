namespace TestAspire.Shared.DTOs;

public record DataEnvelope<TModel>
{
    public required List<TModel> Data { get; set; } = [];
    public required int TotalCount { get; set; }
}