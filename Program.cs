using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UTMmarket.Application.Extensions;
using UTMmarket.Core.Entities;
using UTMmarket.Core.UseCases;
using UTMmarket.Infrastructure.Extensions;

// 1. Configuración del Host y Secretos
var builder = Host.CreateApplicationBuilder(args);

// Cargar Secretos de Usuario explícitamente en Desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets(typeof(Program).Assembly);
}

// 2. Inyección de Dependencias
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

using var host = builder.Build();

// Iniciar el Host (Necesario para que la configuración esté lista)
await host.StartAsync();

// 3. Ejecución del menú dentro de un Scope de Servicios
using (var scope = host.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    var cts = new CancellationTokenSource();
    
    // EJECUTAR PRUEBA DE CONEXIÓN A SOMEE
    await UTMmarket.Application.SomeeConnectivityTester.RunCheckAsync(sp);

    Console.CancelKeyPress += (s, e) => {
        e.Cancel = true;
        cts.Cancel();
    };

    try 
    {
        await ShowMenuAsync(sp, cts.Token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("\nSaliendo del sistema...");
    }
    catch (Exception ex)
    {
        // Detalle extendido para diagnosticar el "Error de instancia"
        Console.Error.WriteLine("\n=============================================");
        Console.Error.WriteLine("ERROR CRÍTICO DETECTADO");
        Console.Error.WriteLine($"Mensaje: {ex.Message}");
        if (ex.InnerException != null)
            Console.Error.WriteLine($"Causa: {ex.InnerException.Message}");
        Console.Error.WriteLine($"Tipo: {ex.GetType().Name}");
        Console.Error.WriteLine("=============================================");
    }
}

await host.StopAsync();

// --- Métodos de Interfaz de Usuario ---

static async Task ShowMenuAsync(IServiceProvider sp, CancellationToken ct)
{
    while (!ct.IsCancellationRequested)
    {
        Console.Clear();
        Console.WriteLine("""
        =============================================
        UTM MARKET - SISTEMA DE GESTIÓN (v1.0.0 AOT)
        =============================================
        1. Consultar todos los productos
        2. Consultar producto por ID
        3. Registrar nuevo producto
        4. Registrar cliente
        5. Consultar clientes
        6. Registrar una venta (Descuenta Stock)
        7. Consultar historial de ventas
        8. Salir
        =============================================
        """);
        
        Console.Write("Seleccione una opción: ");
        var key = Console.ReadLine();

        switch (key)
        {
            case "1":
                await ListAllProductsAsync(sp, ct);
                break;
            case "2":
                await FindProductByIdAsync(sp, ct);
                break;
            case "3":
                await RegisterProductAsync(sp, ct);
                break;
            case "4":
                await RegisterCustomerAsync(sp, ct);
                break;
            case "5":
                await ListAllCustomersAsync(sp, ct);
                break;
            case "6":
                await RegisterSaleAsync(sp, ct);
                break;
            case "7":
                await ListSalesHistoryAsync(sp, ct);
                break;
            case "8":
                return;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }

        if (!ct.IsCancellationRequested)
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey(true);
        }
    }
}

static async Task ListAllProductsAsync(IServiceProvider sp, CancellationToken ct)
{
    try 
    {
        var useCase = sp.GetRequiredService<IFetchAllProductsUseCase>();
        Console.WriteLine("\n--- LISTADO DE PRODUCTOS ---");
        
        await foreach (var product in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"ID: {product.ProductID} | SKU: {product.SKU,-10} | {product.Name,-30} | Stock: {product.Stock} | ${product.Price:N2}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al listar productos: {ex.Message}");
    }
}

static async Task FindProductByIdAsync(IServiceProvider sp, CancellationToken ct)
{
    Console.Write("\nIngrese el ID del producto: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        try 
        {
            var useCase = sp.GetRequiredService<IFetchProductByIdUseCase>();
            var product = await useCase.ExecuteAsync(id, ct);
            
            if (product != null)
            {
                Console.WriteLine($"""
                
                --- DETALLE DEL PRODUCTO ---
                ID:     {product.ProductID}
                Nombre: {product.Name}
                SKU:    {product.SKU}
                Marca:  {product.Brand}
                Precio: {product.Price:C2}
                Stock:  {product.Stock}
                ----------------------------
                """);
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al buscar: {ex.Message}");
        }
    }
    else
    {
        Console.WriteLine("ID inválido.");
    }
}

static async Task RegisterProductAsync(IServiceProvider sp, CancellationToken ct)
{
    Console.WriteLine("\n--- REGISTRO DE NUEVO PRODUCTO ---");
    
    try
    {
        Console.Write("Nombre: ");
        string name = Console.ReadLine() ?? "";
        
        Console.Write("SKU: ");
        string sku = Console.ReadLine() ?? "";
        
        Console.Write("Marca (Opcional): ");
        string brand = Console.ReadLine() ?? "";
        
        Console.Write("Precio: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price)) throw new FormatException("Precio inválido.");
        
        Console.Write("Stock Inicial: ");
        if (!int.TryParse(Console.ReadLine(), out int stock)) throw new FormatException("Stock inválido.");

        var product = new Product(0, name, sku, price, stock) { Brand = brand };
        
        var useCase = sp.GetRequiredService<ICreateProductUseCase>();
        int newId = await useCase.ExecuteAsync(product, ct);
        
        Console.WriteLine($"\n¡Producto registrado exitosamente! ID: {newId}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError al registrar: {ex.Message}");
    }
}

static async Task RegisterCustomerAsync(IServiceProvider sp, CancellationToken ct)
{
    Console.WriteLine("\n--- REGISTRO DE NUEVO CLIENTE ---");
    try
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";
        Console.Write("Teléfono (Opcional): ");
        string? telefono = Console.ReadLine();

        var customer = new Customer(0, nombre, email) { Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono };
        var useCase = sp.GetRequiredService<ICreateCustomerUseCase>();
        var result = await useCase.ExecuteAsync(customer, ct);
        
        Console.WriteLine($"\n¡Cliente registrado exitosamente! ID: {result.CustomerID}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError al registrar cliente: {ex.Message}");
    }
}

static async Task ListAllCustomersAsync(IServiceProvider sp, CancellationToken ct)
{
    try
    {
        var useCase = sp.GetRequiredService<IFetchAllCustomersUseCase>();
        Console.WriteLine("\n--- LISTADO DE CLIENTES ---");
        await foreach (var customer in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"ID: {customer.CustomerID} | {customer.Nombre,-20} | {customer.Email,-25} | Tel: {customer.Telefono ?? "N/A"}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al listar clientes: {ex.Message}");
    }
}

static async Task RegisterSaleAsync(IServiceProvider sp, CancellationToken ct)
{
    Console.WriteLine("\n--- REGISTRAR VENTA (DESCUENTA STOCK) ---");
    try
    {
        var productUseCase = sp.GetRequiredService<IFetchProductByIdUseCase>();
        var saleUseCase = sp.GetRequiredService<ICreateSaleUseCase>();

        Console.Write("Ingrese Folio de la venta: ");
        string folio = Console.ReadLine() ?? $"V-{DateTime.Now.Ticks}";

        var sale = new Sale(0, folio);

        while (true)
        {
            Console.Write("\nID del Producto (o '0' para finalizar): ");
            if (!int.TryParse(Console.ReadLine(), out int productId) || productId == 0) break;

            var product = await productUseCase.ExecuteAsync(productId, ct);
            if (product == null)
            {
                Console.WriteLine("Producto no encontrado.");
                continue;
            }

            Console.WriteLine($"Producto: {product.Name} | Stock: {product.Stock} | Precio: {product.Price:C2}");
            Console.Write("Cantidad a vender: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                continue;
            }

            if (quantity > product.Stock)
            {
                Console.WriteLine("No hay stock suficiente.");
                continue;
            }

            sale.Details.Add(new SaleDetail(product, quantity));
            Console.WriteLine("Producto añadido al carrito.");
        }

        if (sale.Details.Count == 0)
        {
            Console.WriteLine("No se agregaron productos. Venta cancelada.");
            return;
        }

        Console.WriteLine($"\nTotal de artículos: {sale.TotalItems}");
        Console.WriteLine($"Total a pagar: {sale.TotalSale:C2}");
        Console.Write("¿Confirmar venta? (S/N): ");
        if (Console.ReadLine()?.ToUpper() != "S") return;

        var result = await saleUseCase.ExecuteAsync(sale, ct);
        Console.WriteLine($"\n¡Venta registrada con éxito! ID Venta: {result.SaleID}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nError al procesar la venta: {ex.Message}");
    }
}

static async Task ListSalesHistoryAsync(IServiceProvider sp, CancellationToken ct)
{
    try
    {
        var useCase = sp.GetRequiredService<IFetchAllSalesUseCase>();
        Console.WriteLine("\n--- HISTORIAL DE VENTAS ---");
        await foreach (var sale in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"ID: {sale.SaleID} | Folio: {sale.Folio,-15} | Fecha: {sale.SaleDate:G} | Items: {sale.TotalItems} | Total: {sale.TotalSale:C2} | Estatus: {sale.Status}");
            foreach (var detail in sale.Details)
            {
                Console.WriteLine($"   > {detail.ProductName,-20} x{detail.Quantity} @ {detail.UnitPrice:C2} = {detail.TotalDetail:C2}");
            }
            Console.WriteLine(new string('-', 60));
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al consultar historial: {ex.Message}");
    }
}
