using System.Net;
using System.Reflection;
using ECommerceInventory.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace ECommerceInventory;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connString));
        var ipAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault().ToString();
        
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(swaggerOptions =>
        {
            swaggerOptions.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "BigShop Inventory", 
                Version = "v1",
                Description = "API for interacting with the BigShop's product database. Deletion endpoint requires you to be authorized as an admin. Token is:" 
            });
            swaggerOptions.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme.",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
            });
            swaggerOptions.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("bearer", document)] = []
            });
        });
        builder.Services.AddOpenApi();

        builder.Services.AddAuthentication()
            .AddJwtBearer();
        
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy("admin_privileges", policy => policy
                .RequireRole("admin")
                .RequireClaim("scope", "product_deletion"))
            .AddPolicy("user_privileges", policy => policy
                .RequireRole("user")
                .RequireClaim("scope", "basic_permissions"));
        
        builder.Services.AddScoped<ProductService>();
        
        var app = builder.Build();

        app.UseSwagger();
        
        app.UseSwaggerUI(options =>
        {
            options.SupportedSubmitMethods(SubmitMethod.Get, SubmitMethod.Post, SubmitMethod.Put, SubmitMethod.Patch, SubmitMethod.Delete);
        });
        
        app.UseHttpsRedirection();

        var productRoute = app.MapGroup("product");
        
        
        productRoute.MapGet("get",
                [ProducesResponseType(typeof(ProductViewModel[]), StatusCodes.Status200OK)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                async (ProductService service) =>
        {
            var products =  await service.ListProducts();
            return Results.Ok(products);
        })
        .WithTags("Product")
        .WithSummary("Fetches all the products in the database.");
        
        
        productRoute.MapGet("/get/{id:int}", 
                [ProducesResponseType(typeof(ProductViewModel), StatusCodes.Status200OK)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                (int id, ProductService service) =>
        {
            var product =  service.GetProduct(id).Result;
            return product != null
                ? Results.Ok(product)
                : Results.NotFound();
        })
        .WithTags("Product")
        .WithName("get-product")
        .WithSummary("Fetches all the products in the database.");
        
        productRoute.MapPost("/add/", 
                [ProducesResponseType(typeof(ProductViewModel), StatusCodes.Status201Created)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                async (CreateProductCommand cmd, ProductService service) =>
        {
            var productId = await service.AddProduct(cmd);

            return Results.CreatedAtRoute("get-product", new{ id = productId}, $"The product was successfully created with the ID: {productId}");
        })
            .WithTags("Product")
            .WithSummary("Adds a product to the database.")
            .RequireAuthorization("user_privileges");

        productRoute.MapPatch("/update/", 
                [ProducesResponseType(typeof(ProductViewModel), StatusCodes.Status200OK)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                [ProducesResponseType(StatusCodes.Status400BadRequest)]
                async (UpdateProductCommand cmd, ProductService service) =>
        {
            try
            {
                var product = await service.UpdateProduct(cmd);
                return Results.Ok(product);
            }catch (Exception e)
            {
                return Results.BadRequest("Wrong input");
            }
        })
            .WithTags("Product")
            .WithSummary("Updates a product's fields on the provided ID.")
            .RequireAuthorization("user_privileges");
        
        productRoute.MapDelete("/delete/{id:int}", 
                [ProducesResponseType(StatusCodes.Status200OK)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                [ProducesResponseType(StatusCodes.Status401Unauthorized)]
                async (int id, ProductService service) =>
        {
            try
            {
                await service.DeleteProduct(id);
                return Results.Ok();
            }catch (Exception e)
            {
                return Results.NotFound();
            }
        })
            .WithTags("Product")
            .WithSummary("Deletes a product matching the provided ID.")
            .WithDescription("Requires admin permissions to make this request.")
            .RequireAuthorization("admin_privileges");

        Console.WriteLine(ipAddress);
        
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
        public int ID { get; set; }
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