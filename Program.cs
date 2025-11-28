using System.Reflection;
using ECommerceInventory.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

namespace ECommerceInventory;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Configuration.AddJsonFile("appsettings.secrets.json");
        var connString = builder.Configuration.GetConnectionString("DefaultConnection");
        
        builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connString));
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(swaggerOptions =>
        {
            swaggerOptions.SwaggerDoc("v1", new OpenApiInfo { Title = "E-Commerce Site Inventory", Version = "v1" });
        });
        builder.Services.AddOpenApi();
        
        builder.Services.AddScoped<ProductService>();
        
        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        var productRoute = app.MapGroup("product");
        
        productRoute.MapGet("get", async (ProductService service) =>
        {
            var products =  await service.ListProducts();
            return Results.Ok(products);
        })
        .WithTags("Product");
        
        productRoute.MapGet("/get/{id:int}", (int id, ProductService service) =>
        {
            var product =  service.GetProduct(id).Result;
            return product != null
                ? Results.Ok(product)
                : Results.NotFound();
        })
        .WithTags("Product")
        .WithName("get-product");
        productRoute.MapPost("/add/", async (CreateProductCommand cmd, ProductService service) =>
        {
            var productId = await service.AddProduct(cmd);

            return Results.CreatedAtRoute("get-product", new{ id = productId}, $"The product was successfully created with the ID: {productId}");
        })
        .WithTags("Product");

        productRoute.MapPatch("/update/", async (UpdateProductCommand cmd, ProductService service) =>
        {
            try
            {
                var product = await service.UpdateProduct(cmd);
                return Results.Ok(product);
            }
            catch (Exception e)
            {
                return Results.BadRequest("Wrong input");
            }

            
        }).WithTags("Product");
        
        productRoute.MapDelete("/delete/{id:int}", async (int id, ProductService service) =>
        {
            try
            {
                await service.DeleteProduct(id);
                return Results.Ok();
            }
            catch (Exception e)
            {
                return Results.NotFound();
            }
            
        }).WithTags("Product");

        app.Run();
    }

    public record CreateProductCommand
    {
        public required string Supplier {get; set; }
        public required string SubCategory { get; set; }
        public required string Name {get; set;}
        public required string Description {get; set;}
        public float Weight {get; set;}
        public double Price {get; set;}
        public int Stock {get; set;}
    }
    public record UpdateProductCommand
    {
        public required int Id {get; set;}
        public required string Supplier {get; set; }
        public required string SubCategory { get; set; }
        public required string Name {get; set;}
        public required string Description {get; set;}
        public float Weight {get; set;}
        public double Price {get; set;}
        public int Stock {get; set;}
    }


    public record ProductViewModel
    {
        public required string Supplier {get; set; }
        public required string Category {get; set; }
        public required string SubCategory { get; set; }
        public required string Name {get; set;}
        public required string Description {get; set;}
        public float Weight {get; set;}
        public double Price {get; set;}
        public int Stock {get; set;}
    }
    
}