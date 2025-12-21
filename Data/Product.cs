using System.ComponentModel.DataAnnotations;

namespace ECommerceInventory.Data;

public class Product
{
    [Key]
    public int Id {get; set;}
    public required Supplier Supplier {get; set;}
    public required SubCategory SubCategory {get; set;}
    public required string Name {get; set;}
    public required string Description {get; set;}
    public required float Weight {get; set;}
    public required double Price {get; set;}
    public required int Stock {get; set;}
    public DateTime CreatedDate {get; set;}
    public DateTime UpdatedDate {get; set;}
}