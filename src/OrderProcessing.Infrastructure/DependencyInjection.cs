
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderProcessing.Application.Abstractions.Persistence;
using OrderProcessing.Infrastructure.Persistence;
using OrderProcessing.Infrastructure.Persistence.Repositories;
using Azure.Messaging.ServiceBus;
using OrderProcessing.Infrastructure.Messaging;

namespace OrderProcessing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("OrderProcessing");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "OrderProcessing connection string is missing.");
        }

        services.AddDbContext<OrderProcessingDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddScoped<IUnitOfWork>(provider =>
            provider.GetRequiredService<OrderProcessingDbContext>());

        var serviceBusSection = configuration
            .GetSection(ServiceBusOptions.SectionName);

        services.Configure<ServiceBusOptions>(serviceBusSection);

        var serviceBusConnectionString = serviceBusSection.Get<ServiceBusOptions>()?.ConnectionString;

        if (!string.IsNullOrWhiteSpace(serviceBusConnectionString))
        {
            services.AddSingleton(
                _ => new ServiceBusClient(serviceBusConnectionString));

            services.AddHostedService<OutboxPublisherService>();
        }

        return services;
    }
}
