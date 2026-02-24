using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using UTM_Market.Infrastructure;
using UTM_Market.Application;
using UTM_Market.Core.UseCases;
using UTM_Market.Core.Entities;
using System.Data;
using Microsoft.Data.SqlClient; // Needed for SqlException

var builder = Host.CreateApplicationBuilder(args);

// 1. Configuración de fuentes
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

// 2. Registro de Servicios
builder.Services.AddPersistence(builder.Configuration); // Register Infrastructure services
builder.Services.AddApplication();                     // Register Application Use Cases

// 3. Construcción del Host
using var host = builder.Build();

Console.WriteLine("✅ UTM Market Application Setup Complete");
Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");

// Run the interactive console menu
await RunConsoleMenu(host.Services);


static async Task RunConsoleMenu(IServiceProvider hostServices)
{
    var menuArt = """
        ╔════════════════════════════════════════╗
        ║          UTM Market CLI - Products     ║
        ╠════════════════════════════════════════╣
        ║ 1. List All Products                   ║
        ║ 2. Get Product by ID                   ║
        ║ 3. Register New Product                ║
        ║ 4. Exit                                ║
        ╚════════════════════════════════════════╝
        """;

    while (true)
    {
        Console.Clear();
        Console.WriteLine(menuArt);
        Console.Write("Enter your choice: ");
        var choice = Console.ReadLine();

        // Using a scope for each menu interaction ensures that any Scoped services
        // (like repositories) are properly disposed and recreated for each operation.
        await using (var scope = hostServices.CreateAsyncScope())
        {
            var services = scope.ServiceProvider;
            try
            {
                switch (choice)
                {
                    case "1":
                        await ListAllProducts(services);
                        break;
                    case "2":
                        await GetProductById(services);
                        break;
                    case "3":
                        await RegisterNewProduct(services);
                        break;
                    case "4":
                        Console.WriteLine("Exiting application. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
            catch (SqlException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Database Error: {ex.Message}");
                Console.WriteLine("Please ensure the database is running and accessible.");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                Console.ResetColor();
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}

static async Task ListAllProducts(IServiceProvider services)
{
    var useCase = services.GetRequiredService<IGetAllProductsUseCase>();
    Console.WriteLine("\n--- All Products ---");
    var products = new List<Product>();
    await foreach (var product in useCase.ExecuteAsync(CancellationToken.None))
    {
        products.Add(product);
        Console.WriteLine($"ID: {product.ProductID}, Name: {product.Name}, SKU: {product.SKU}, Brand: {product.Brand}, Price: {product.Price:C}, Stock: {product.Stock}");
    }
    if (!products.Any())
    {
        Console.WriteLine("No products found.");
    }
}

static async Task GetProductById(IServiceProvider services)
{
    var useCase = services.GetRequiredService<IGetProductByIdUseCase>();
    Console.WriteLine("\n--- Get Product by ID ---");
    Console.Write("Enter Product ID: ");
    if (int.TryParse(Console.ReadLine(), out int productId))
    {
        try
        {
            var product = await useCase.ExecuteAsync(productId, CancellationToken.None);
            if (product != null)
            {
                Console.WriteLine($"ID: {product.ProductID}, Name: {product.Name}, SKU: {product.SKU}, Brand: {product.Brand}, Price: {product.Price:C}, Stock: {product.Stock}");
            }
            else
            {
                Console.WriteLine($"Product with ID {productId} not found.");
            }
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Validation Error: {ex.Message}");
            Console.ResetColor();
        }
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Invalid input. Please enter a valid integer for Product ID.");
        Console.ResetColor();
    }
}

static async Task RegisterNewProduct(IServiceProvider services)
{
    var useCase = services.GetRequiredService<ICreateProductUseCase>();
    Console.WriteLine("\n--- Register New Product ---");

    Console.Write("Enter Product Name: ");
    var name = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(name))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Product name cannot be empty.");
        Console.ResetColor();
        return;
    }

    Console.Write("Enter SKU: ");
    var sku = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(sku))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("SKU cannot be empty.");
        Console.ResetColor();
        return;
    }

    Console.Write("Enter Brand (optional): ");
    var brand = Console.ReadLine()?.Trim();

    Console.Write("Enter Price: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Invalid price. Please enter a non-negative numeric value.");
        Console.ResetColor();
        return;
    }

    Console.Write("Enter Stock: ");
    if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Invalid stock. Please enter a non-negative integer value.");
        Console.ResetColor();
        return;
    }

    try
    {
        var newProduct = new Product(0, name, sku, brand ?? string.Empty) // ID 0 for new product
        {
            Price = price,
            Stock = stock
        };
        var createdProduct = await useCase.ExecuteAsync(newProduct, CancellationToken.None);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Product registered successfully! ID: {createdProduct.ProductID}, Name: {createdProduct.Name}");
        Console.ResetColor();
    }
    catch (ArgumentException ex)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Input Error: {ex.Message}");
        Console.ResetColor();
    }
    catch (InvalidOperationException ex)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Business Rule Violation: {ex.Message}");
        Console.ResetColor();
    }
}
