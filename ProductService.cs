using ECommerceInventory.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceInventory;

public class ProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Program.ProductViewModel>> ListProducts()
    {
        return await _context.Products
            .Select(p => new Program.ProductViewModel()
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Supplier = p.Supplier.Name,
                    SubCategory = p.SubCategory.Name,
                    Category = p.SubCategory.Category.name,
                    Description = p.Description,
                    Stock = p.Stock,
                    Weight = p.Weight
                })
            .ToListAsync();
    }
    
    
    public async Task<Program.ProductViewModel>? GetProduct(int id)
    {
        try
        {
            return await _context.Products
                .Where(p => id == p.Id)
                .Select(p => new Program.ProductViewModel()
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Supplier = p.Supplier.Name,
                    SubCategory = p.SubCategory.Name,
                    Category = p.SubCategory.Category.name,
                    Description = p.Description,
                    Stock = p.Stock,
                    Weight = p.Weight
                })
                .SingleAsync();
        }
        catch (Exception e)
        {
           return null;
        }
    }
    
    public async Task<int> AddProduct(Program.CreateProductCommand cmd)
    {
        var product = BindToProduct(cmd);

        _context.Add(product);
        await _context.SaveChangesAsync();
        return product.Id;
    }

    public async Task<Product> UpdateProduct(Program.ProductViewModel cmd)
    {
        var product = await _context.Products.FindAsync(cmd.Id);
        if (product is null)
            throw new Exception("Product not found");
        UpdateProduct(product, cmd);
        _context.Update(product);
        await _context.SaveChangesAsync();
        return product;
    }

    private void UpdateProduct(Product p, Program.ProductViewModel cmd)
    {
        p.Name = cmd.Name;
        p.Price = cmd.Price;
        p.Stock = cmd.Stock;
        p.UpdatedDate = DateTime.UtcNow;
        p.Weight = cmd.Weight;
        p.Description = cmd.Description;
        p.SubCategory = _context.SubCategories
            .Where(subCat => subCat.Name.ToLower().Trim() == cmd.SubCategory.ToLower().Trim())
            .SingleOrDefaultAsync()
            .Result;
        p.Supplier = _context.Suppliers
            .Where(supplier => supplier.Name.ToLower().Trim() == cmd.Supplier.ToLower().Trim())
            .SingleOrDefaultAsync()
            .Result;
    }


    private Product BindToProduct(Program.CreateProductCommand cmd) => new Product()
    {
        Name = cmd.Name,
        Price = cmd.Price,
        CreatedDate = DateTime.UtcNow,
        UpdatedDate = DateTime.UtcNow,
        Description = cmd.Description,
        Stock = cmd.Stock,
        Weight = cmd.Weight,
        SubCategory = _context.SubCategories
            .Where(subCat => subCat.Name.Trim().ToLower() == cmd.SubCategory.Trim().ToLower())
            .SingleOrDefaultAsync()
            .Result,
        Supplier = _context.Suppliers
            .Where(supplier => supplier.Name.Trim().ToLower() == cmd.Supplier.Trim().ToLower())
            .SingleOrDefaultAsync()
            .Result,
    };

    public async Task DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
            throw new Exception("Product not found");
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}