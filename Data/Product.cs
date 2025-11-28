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
    public float Weight {get; set;}
    public double Price {get; set;}
    public int Stock {get; set;}
    public DateTime CreatedDate {get; set;}
    public DateTime UpdatedDate {get; set;}
}