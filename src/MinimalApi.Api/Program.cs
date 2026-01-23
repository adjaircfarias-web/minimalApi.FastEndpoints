using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;
using MinimalApi.Infrastructure;
using MinimalApi.Infrastructure.Data;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// FastEndpoints
builder.Services.AddFastEndpoints();

// Swagger
builder.Services.SwaggerDocument(o =>
{
    o.DocumentSettings = s =>
    {
        s.Title = "MinimalApi FastEndpoints";
        s.Version = "v1";
        s.Description = "API com FastEndpoints, DDD e Clean Architecture";
    };
});

// Infrastructure (DbContext, Repositories, Services)
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// FastEndpoints Middleware
app.UseFastEndpoints();

// Swagger UI (Development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerGen();
}

// Auto-migration
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();
