using Microsoft.Extensions.DependencyInjection;
using UTMmarket.Core.Entities;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application;

public static class SomeeConnectivityTester
{
    public static async Task RunCheckAsync(IServiceProvider sp)
    {
        Console.WriteLine("[CLOUD-TEST] Iniciando verificacion en Somee.com...");
        
        try 
        {
            var createUseCase = sp.GetRequiredService<ICreateProductUseCase>();
            var findUseCase = sp.GetRequiredService<IFetchProductByIdUseCase>();

            var testProduct = new Product(0, "Somee Cloud Test Product", "AOT-TEST-001", 149.99m, 25) 
            { 
                Brand = "UTM-Architect-NET10" 
            };

            Console.WriteLine("[CLOUD-TEST] Enviando comando de insercion (INSERT)...");
            int newId = await createUseCase.ExecuteAsync(testProduct);
            Console.WriteLine($"[CLOUD-TEST] EXITO. Producto persistido con ID: {newId}");

            Console.WriteLine("[CLOUD-TEST] Validando persistencia (SELECT)...");
            var verifiedProduct = await findUseCase.ExecuteAsync(newId);
            
            if (verifiedProduct != null)
            {
                Console.WriteLine($"[CLOUD-TEST] Verificacion completada: {verifiedProduct.Name} recuperado.");
                Console.WriteLine("-------------------------------------------------------------");
                Console.WriteLine("ESTADO: CONEXION ESTABLE Y SEGURA CON EL SERVIDOR DE SOMEE");
                Console.WriteLine("-------------------------------------------------------------");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[CLOUD-TEST] ERROR DE CONEXION: {ex.Message}");
            if (ex.InnerException != null)
                Console.Error.WriteLine($"[DETALLE]: {ex.InnerException.Message}");
        }
    }
}
