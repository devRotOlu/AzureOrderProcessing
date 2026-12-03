using OrderProcessing.API.Data;
using OrderProcessing.Application.Abstractions.Messaging;
using OrderProcessing.Application.Features.Orders.CreateOrder;
using OrderProcessing.Infrastructure;
using OrderProcessing.Infrastructure.Persistence;
using OrderProcessing.Infrastructure.Persistence.Outbox;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<CreateOrderService>();
builder.Services.AddScoped<IOutbox, EfOutbox>();

var app = builder.Build();

// Seed sample data in development only
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<OrderProcessingDbContext>();

    await DatabaseSeeder.SeedAsync(dbContext);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();