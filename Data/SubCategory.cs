namespace ECommerceInventory.Data;

public class SubCategory
{
    public required int Id { get; init; }
    public required Category Category { get; init; }
    public string Name { get; init; }
}