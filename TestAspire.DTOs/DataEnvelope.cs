namespace TestAspire.DTOs;

public class DataEnvelope<TModel>
{
    public required List<TModel> Data { get; set; } = [];
    public required int TotalCount { get; set; }
}