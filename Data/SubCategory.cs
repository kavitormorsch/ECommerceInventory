namespace ECommerceInventory.Data;

public class SubCategory
{
    public int Id { get; init; }
    public required Category Category { get; init; }
    public string Name { get; init; }
}