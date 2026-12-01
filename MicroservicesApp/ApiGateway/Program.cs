
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Configuration des services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Charger le fichier Ocelot.json
builder.Configuration.AddJsonFile(
    "Ocelot.json",
    optional: false,
    reloadOnChange: true
);

// Ajouter Ocelot
builder.Services.AddOcelot();

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Middleware Ocelot
await app.UseOcelot();

app.Run();
