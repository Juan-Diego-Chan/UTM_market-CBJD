using Microsoft.Extensions.DependencyInjection;
using UTMmarket.Application.UseCases;
using UTMmarket.Core.UseCases;

namespace UTMmarket.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Product Use Cases
        services.AddScoped<IFetchAllProductsUseCase, FetchAllProductsUseCaseImpl>();
        services.AddScoped<IFetchProductByIdUseCase, FetchProductByIdUseCaseImpl>();
        services.AddScoped<IFetchProductsByFilterUseCase, FetchProductsByFilterUseCaseImpl>();
        services.AddScoped<ICreateProductUseCase, CreateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductStockUseCase, UpdateProductStockUseCaseImpl>();

        // Sale Use Cases
        services.AddScoped<IFetchAllSalesUseCase, FetchAllSalesUseCaseImpl>();
        services.AddScoped<IFetchSaleByIdUseCase, FetchSaleByIdUseCaseImpl>();
        services.AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCaseImpl>();
        services.AddScoped<ICreateSaleUseCase, CreateSaleUseCaseImpl>();
        services.AddScoped<IUpdateSaleStatusUseCase, UpdateSaleStatusUseCaseImpl>();

        // Customer Use Cases
        services.AddScoped<IFetchAllCustomersUseCase, FetchAllCustomersUseCaseImpl>();
        services.AddScoped<ICreateCustomerUseCase, CreateCustomerUseCaseImpl>();

        return services;
    }
}
