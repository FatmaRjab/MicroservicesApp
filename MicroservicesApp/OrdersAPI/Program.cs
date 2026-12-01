
using Microsoft.EntityFrameworkCore;
using OrdersAPI.Data;
using MassTransit;
using OrdersAPI.Consumer;

var builder = WebApplication.CreateBuilder(args);

// Connexion à la base de données
var connectionString = builder.Configuration
    .GetConnectionString("OrdersAPIContext")
    ?? throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<OrdersAPIContext>(options =>
    options.UseSqlServer(connectionString));



// Ajouter les contrôleurs
builder.Services.AddControllers();

// Configuration Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ProductCreatedConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(new Uri("rabbitmq://localhost:4001"), h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ReceiveEndpoint("event-listener", e =>
        {
            e.ConfigureConsumer<ProductCreatedConsumer>(context);
        });
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
