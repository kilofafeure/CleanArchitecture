using ApplicationLayer.Interfaces.Presenters;
using ApplicationLayer.Interfaces.Repositories;
using ApplicationLayer.UseCases;
using EnterpriseLayer;
using InterfaceAdapters_Data;
using InterfaceAdapters_Presenters;
using InterfaceAdapters_Presenters.ViewModels;
using InterfaceAdapters_Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

IConfiguration configuration = builder.Build();

var container = new ServiceCollection()
    .AddDbContext<AppDbContext>(options =>
    {
        options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
    })
    .AddScoped<IRepository<Beer>, BeerRepository>()
    .AddScoped<IRepository<Beer>>(services =>
        services.GetRequiredService<IBeerRepository>())
    .AddScoped<IBeerRepository, BeerRepository>()
    .AddScoped<DefaultUseCase<Beer, BeerViewModel>>()
    .AddScoped<IPresenter<Beer, BeerViewModel>, BeerPresenter>()
    .BuildServiceProvider();

var getBeersUseCase = container.GetService<DefaultUseCase<Beer, BeerViewModel>>() ?? throw new Exception("Error occurred while fetching beers.");

var beers = await getBeersUseCase.GetAllWithPresenterAsync();

foreach (var beer in beers)
{
    Console.WriteLine($"Id: {beer.Id}, Name: {beer.Name}, Alcohol Content: {beer.Alcohol}");
}
