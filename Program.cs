using ECommerceInventory.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace ECommerceInventory;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connString);
        });
        
        //Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(swaggerOptions =>
        {
            swaggerOptions.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "BigShop Inventory", 
                Version = "v1",
                Description = "API for interacting with the BigShop's product database. Deletion endpoint requires you to be authorized as an admin. Token is in the terminal where you ran docker." 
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
        
        //Authentication and Authorization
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
        builder.Services.AddScoped<SupplierService>();
        
        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SupportedSubmitMethods(SubmitMethod.Get, SubmitMethod.Post, SubmitMethod.Put, SubmitMethod.Patch, SubmitMethod.Delete);
        });
        
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
        
        var productRoute = app.MapGroup("product");
        var supplierRoute = app.MapGroup("supplier");
        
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
        .WithSummary("Fetches a product at the specified ID in the database.");
        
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
            .WithDescription("Product needs a supplier, ensure one is made before trying to send a POST for product, requires user permissions to make this request.")
            .RequireAuthorization("user_privileges");

        productRoute.MapPatch("/update/", 
                [ProducesResponseType(typeof(ProductViewModel), StatusCodes.Status200OK)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                [ProducesResponseType(StatusCodes.Status400BadRequest)]
                async (ProductViewModel cmd, ProductService service) =>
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
            .WithDescription("Requires user permissions to make this request.")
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

        supplierRoute.MapGet("get",
            [ProducesResponseType(typeof(SupplierViewModel), StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            async (SupplierService service) =>
            {
                var suppliers =  await service.ListSuppliers();
                return Results.Ok(suppliers);
            })
            .WithTags("Supplier")
            .WithSummary("Fetches all the suppliers in the database.");
        
        supplierRoute.MapGet("/get/{id:int}", 
                [ProducesResponseType(typeof(SupplierViewModel), StatusCodes.Status200OK)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                (int id, SupplierService service) =>
                {
                    var supplier =  service.GetSupplier(id).Result;
                    return supplier != null
                        ? Results.Ok(supplier)
                        : Results.NotFound();
                })
            .WithTags("Supplier")
            .WithName("get-supplier")
            .WithSummary("Fetches a supplier at the specified ID in the database.");
        
        supplierRoute.MapPost("/add/", 
                [ProducesResponseType(typeof(SupplierViewModel), StatusCodes.Status201Created)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                async (CreateSupplierCommand cmd, SupplierService service) =>
                {
                    var supplierId = await service.AddSupplier(cmd);

                    return Results.CreatedAtRoute("get-supplier", new{ id = supplierId}, $"The supplier was successfully created with the ID: {supplierId}");
                })
            .WithTags("Supplier")
            .WithSummary("Adds a supplier to the database.")
            .WithDescription("Requires user permissions to make this request.")
            .RequireAuthorization("user_privileges");
        
        supplierRoute.MapPatch("/update/", 
                [ProducesResponseType(typeof(SupplierViewModel), StatusCodes.Status200OK)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                [ProducesResponseType(StatusCodes.Status400BadRequest)]
                async (SupplierViewModel cmd, SupplierService service) =>
                {
                    try
                    {
                        var supplier = await service.UpdateSupplier(cmd);
                        return Results.Ok(supplier);
                    }catch (Exception e)
                    {
                        return Results.BadRequest("Wrong input");
                    }
                })
            .WithTags("Supplier")
            .WithSummary("Updates a product's fields on the provided ID.")
            .WithDescription("Requires user permissions to make this request.")
            .RequireAuthorization("user_privileges");
        
        supplierRoute.MapDelete("/delete/{id:int}", 
                [ProducesResponseType(StatusCodes.Status200OK)]
                [ProducesResponseType(StatusCodes.Status404NotFound)]
                [ProducesResponseType(StatusCodes.Status401Unauthorized)]
                async (int id, SupplierService service) =>
                {
                    try
                    {
                        await service.DeleteSupplier(id);
                        return Results.Ok();
                    }catch (Exception e)
                    {
                        return Results.NotFound();
                    }
                })
            .WithTags("Supplier")
            .WithSummary("Deletes a supplier matching the provided ID.")
            .WithDescription("Requires admin permissions to make this request.")
            .RequireAuthorization("admin_privileges");

        Console.WriteLine(connString);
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
    

    public class ProductViewModel
    {
        public int Id { get; set; }
        public required string Supplier {get; set; }
        public required string Category {get; set; }
        public required string SubCategory { get; set; }
        public required string Name {get; set;}
        public required string Description {get; set;}
        public float Weight {get; set;}
        public double Price {get; set;}
        public int Stock {get; set;}
    }
    
    public class CreateSupplierCommand
    {
        public string Name { get; init; }
        public string City { get; init; }
        public string State { get; init; }
        public string Country { get; init; }
        public string Address { get; init; }
        public string PostalCode { get; init; }
        public int Phone { get; init; }
        public string Email { get; init; }
        public string Website { get; init; }
    }

    public class SupplierViewModel : Supplier;
    
    private static Category CreateCategory(string name) => new Category
    {
        name = name,
    };
    
    private static SubCategory CreateSubCategory(string name, Category category) => new SubCategory
    {
        Name = name,
        Category = category
    };

}