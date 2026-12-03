using EnterpriseLayer;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddScalarTransformers(); // Habilita las extensiones de Scalar
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/beer", () =>
{
    return new List<Beer>
    {
        new() { Id = 1, Name = "Cerveza 1", Style = "Lager", Alcohol = 5.0m },
        new() { Id = 2, Name = "Cerveza 2", Style = "Ale", Alcohol = 6.5m },
        new() { Id = 3, Name = "Cerveza 3", Style = "Stout", Alcohol = 7.0m }
    };
})
.WithName("GetBeers");

app.UseHttpsRedirection();

app.Run();

    