using ApplicationLayer;
using ApplicationLayer.Interfaces;
using EnterpriseLayer;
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

builder.Services.AddScoped<IRepository<Beer>, Repository>();
builder.Services.AddScoped<DefaultUseCase<Beer>>();

var app = builder.Build();

static BeerResponse ToResponse(Beer beer) =>
    new(beer.Id, beer.Name, beer.Style, beer.Alcohol);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/beers", async (DefaultUseCase<Beer> useCase) =>
{
    var beers = await useCase.GetAllAsync();
    return Results.Ok(beers.Select(ToResponse));
})
.WithName("GetBeers");

app.MapGet("/beers/{id:int}", async (int id, DefaultUseCase<Beer> useCase) =>
{
    var beer = await useCase.GetByIdAsync(id);
    return beer is null
        ? Results.NotFound()
        : Results.Ok(ToResponse(beer));
})
.WithName("GetBeerById");

app.MapPost("/beers", async (CreateBeerRequest request, DefaultUseCase<Beer> useCase) =>
{
    var beer = new Beer
    {
        Name = request.Name,
        Style = request.Style,
        Alcohol = request.Alcohol
    };

    await useCase.AddAsync(beer);
    return Results.CreatedAtRoute(
        "GetBeerById",
        new { id = beer.Id },
        ToResponse(beer));
})
.WithName("AddBeer");

app.UseHttpsRedirection();

app.Run();

    