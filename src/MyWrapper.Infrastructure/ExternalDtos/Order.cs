namespace MyWrapper.Infrastructure.ExternalDtos;

public class Order
{
    public long? Id { get; set; }
    public long? Petid { get; set; }
    public int? Quantity { get; set; }
    public string? Shipdate { get; set; }
    public string? Status { get; set; }
    public bool? Complete { get; set; }
}