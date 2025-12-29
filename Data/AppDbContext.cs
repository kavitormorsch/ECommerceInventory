using Microsoft.EntityFrameworkCore;

namespace ECommerceInventory.Data;

public class AppDbContext : DbContext
{
    public AppDbContext (DbContextOptions<AppDbContext> options)
        : base(options) {}
    public DbSet<Category> Categories { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<SubCategory> SubCategories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSeeding(((context, _) =>
        {
            var categoriesList = context.Set<Category>().FirstOrDefault();
            if (categoriesList == null)
            {
                context.Set<Category>().Add(CreateCategory("Technology"));
                context.Set<Category>().Add(CreateCategory("Cosmetics"));
                context.Set<Category>().Add(CreateCategory("Furniture"));
                context.Set<Category>().Add(CreateCategory("Fashion"));
                context.Set<Category>().Add(CreateCategory("Books"));
                context.Set<Category>().Add(CreateCategory("Sports"));
                context.Set<Category>().Add(CreateCategory("Vehicle Parts"));
                context.SaveChanges();
            }
            
            var subCategoriesList = context.Set<SubCategory>().FirstOrDefault();
            var categories = new[]
            {
                context.Set<Category>().Single(c => c.name == "Technology"),
                context.Set<Category>().Single(c => c.name == "Cosmetics"),
                context.Set<Category>().Single(c => c.name == "Furniture"),
                context.Set<Category>().Single(c => c.name == "Fashion"),
                context.Set<Category>().Single(c => c.name == "Books"),
                context.Set<Category>().Single(c => c.name == "Sports"),
                context.Set<Category>().Single(c => c.name == "Vehicle Parts"),
            };
            
            if (subCategoriesList == null)
            {
                context.Set<SubCategory>().Add(CreateSubCategory("Cellphones", categories[0]));
                context.Set<SubCategory>().Add(CreateSubCategory("Computer Parts", categories[0]));
                context.Set<SubCategory>().Add(CreateSubCategory("Peripherals", categories[0]));
                context.Set<SubCategory>().Add(CreateSubCategory("Accessories", categories[0]));
                context.Set<SubCategory>().Add(CreateSubCategory("Storage Devices", categories[0]));
                context.Set<SubCategory>().Add(CreateSubCategory("Televisions", categories[0]));
                context.Set<SubCategory>().Add(CreateSubCategory("Laundry Machines", categories[0]));
                context.Set<SubCategory>().Add(CreateSubCategory("Dish Washers", categories[0]));
                context.Set<SubCategory>().Add(CreateSubCategory("Ovens", categories[0]));

                context.Set<SubCategory>().Add(CreateSubCategory("Lipsticks", categories[1]));
                context.Set<SubCategory>().Add(CreateSubCategory("Pocket Mirrors", categories[1]));

                context.Set<SubCategory>().Add(CreateSubCategory("Tables", categories[2]));
                context.Set<SubCategory>().Add(CreateSubCategory("Desks", categories[2]));
                context.Set<SubCategory>().Add(CreateSubCategory("Beds", categories[2]));
                context.Set<SubCategory>().Add(CreateSubCategory("Wardrobes", categories[2]));
                context.Set<SubCategory>().Add(CreateSubCategory("Drawers", categories[2]));
                context.Set<SubCategory>().Add(CreateSubCategory("Racks", categories[2]));

                context.Set<SubCategory>().Add(CreateSubCategory("Shirts", categories[3]));
                context.Set<SubCategory>().Add(CreateSubCategory("Hats", categories[3]));
                context.Set<SubCategory>().Add(CreateSubCategory("Pants", categories[3]));
                context.Set<SubCategory>().Add(CreateSubCategory("Underwear", categories[3]));
                context.Set<SubCategory>().Add(CreateSubCategory("Footwear", categories[3]));
                context.Set<SubCategory>().Add(CreateSubCategory("Watches", categories[3]));

                context.Set<SubCategory>().Add(CreateSubCategory("Sci-Fi", categories[4]));
                context.Set<SubCategory>().Add(CreateSubCategory("Romance", categories[4]));
                context.Set<SubCategory>().Add(CreateSubCategory("Biography", categories[4]));
                context.Set<SubCategory>().Add(CreateSubCategory("Documentary", categories[4]));
                context.Set<SubCategory>().Add(CreateSubCategory("Horror", categories[4]));

                context.Set<SubCategory>().Add(CreateSubCategory("Sportswear", categories[5]));
                context.Set<SubCategory>().Add(CreateSubCategory("Balls", categories[5]));
                context.Set<SubCategory>().Add(CreateSubCategory("Rackets", categories[5]));

                context.Set<SubCategory>().Add(CreateSubCategory("Car Accessories", categories[6]));
                context.Set<SubCategory>().Add(CreateSubCategory("Engines", categories[6]));
                context.Set<SubCategory>().Add(CreateSubCategory("Pistons", categories[6]));
                context.SaveChanges();
            }
        }))
            .UseAsyncSeeding(( async (context, _, cancellationToken) =>
        {
            var categoriesList = await context.Set<Category>().FirstOrDefaultAsync();
            if (categoriesList == null)
            {
                await context.Set<Category>().AddAsync(CreateCategory("Technology"));
                await context.Set<Category>().AddAsync(CreateCategory("Cosmetics"));
                await context.Set<Category>().AddAsync(CreateCategory("Furniture"));
                await context.Set<Category>().AddAsync(CreateCategory("Fashion"));
                await context.Set<Category>().AddAsync(CreateCategory("Books"));
                await context.Set<Category>().AddAsync(CreateCategory("Sports"));
                await context.Set<Category>().AddAsync(CreateCategory("Vehicle Parts"));
                await context.SaveChangesAsync();
            }
            
            var subCategoriesList = await context.Set<SubCategory>().FirstOrDefaultAsync();
            var categories = new[]
            {
                context.Set<Category>().SingleAsync(c => c.name == "Technology").Result,
                context.Set<Category>().SingleAsync(c => c.name == "Cosmetics").Result,
                context.Set<Category>().SingleAsync(c => c.name == "Furniture").Result,
                context.Set<Category>().SingleAsync(c => c.name == "Fashion").Result,
                context.Set<Category>().SingleAsync(c => c.name == "Books").Result,
                context.Set<Category>().SingleAsync(c => c.name == "Sports").Result,
                context.Set<Category>().SingleAsync(c => c.name == "Vehicle Parts").Result,
            };
            if (subCategoriesList == null)
            {
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Cellphones", categories[0]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Computer Parts", categories[0]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Peripherals", categories[0]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Accessories", categories[0]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Storage Devices", categories[0]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Televisions", categories[0]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Laundry Machines", categories[0]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Dish Washers", categories[0]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Ovens", categories[0]));

                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Lipsticks", categories[1]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Pocket Mirrors", categories[1]));

                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Tables", categories[2]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Desks", categories[2]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Beds", categories[2]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Wardrobes", categories[2]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Drawers", categories[2]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Racks", categories[2]));

                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Shirts", categories[3]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Hats", categories[3]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Pants", categories[3]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Underwear", categories[3]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Footwear", categories[3]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Watches", categories[3]));

                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Sci-Fi", categories[4]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Romance", categories[4]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Biography", categories[4]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Documentary", categories[4]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Horror", categories[4]));

                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Sportswear", categories[5]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Balls", categories[5]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Rackets", categories[5]));

                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Car Accessories", categories[6]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Engines", categories[6]));
                await context.Set<SubCategory>().AddAsync(CreateSubCategory("Pistons", categories[6]));
                await context.SaveChangesAsync();
            }
        }));
        base.OnConfiguring(optionsBuilder);
        
    }

    private Category CreateCategory(string name) => new Category
    {
        name = name,
    };
    
    private SubCategory CreateSubCategory(string name, Category category) => new SubCategory
    {
        Name = name,
        Category = category
    };

}