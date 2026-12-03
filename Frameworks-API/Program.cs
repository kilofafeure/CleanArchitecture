using ApplicationLayer;
using ApplicationLayer.Interfaces;
using EnterpriseLayer;
using InterfaceAdapters_Data;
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

builder.Services.AddScoped<IRepository, Repository>();
builder.Services.AddScoped<GetBeerUseCase>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/beers", async (GetBeerUseCase getBeerUseCase) =>
{
    return await getBeerUseCase.GetAllAsync();
})
.WithName("GetBeers");

app.UseHttpsRedirection();

app.Run();

    