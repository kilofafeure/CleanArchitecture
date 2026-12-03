using ApplicationLayer;
using ApplicationLayer.Interfaces;
using InterfaceAdapters_Data;
using InterfaceAdapters_Models;
using InterfaceAdapters_Repository;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddScalarTransformers(); // Habilita las extensiones de Scalar
});

builder.Services.AddDbContext<AppDbContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IRepository<BeerModel>, Repository>();
builder.Services.AddScoped<GetBeerUseCase<BeerModel>>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/beers", async (GetBeerUseCase<BeerModel> getBeerUseCase) =>
{
    return await getBeerUseCase.GetAllAsync();
})
.WithName("GetBeers");

app.MapGet("/beers/{id:int}", async (int id, GetBeerUseCase<BeerModel> getBeerUseCase) =>
{
    try
    {
        return Results.Ok(await getBeerUseCase.GetByIdAsync(id));
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound();
    }
})
.WithName("GetBeerById");

app.MapPost("/beers", async (BeerModel beer, GetBeerUseCase<BeerModel> getBeerUseCase) =>
{
    await getBeerUseCase.AddAsync(beer);
    return Results.CreatedAtRoute("GetBeerById", new { id = beer.Id }, beer);
})
.WithName("AddBeer");

app.UseHttpsRedirection();

app.Run();

    