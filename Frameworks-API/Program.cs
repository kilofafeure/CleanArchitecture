using ApplicationLayer.Interfaces.Mappers;
using ApplicationLayer.Interfaces.Presenters;
using ApplicationLayer.Interfaces.Repositories;
using ApplicationLayer.Interfaces.Services;
using ApplicationLayer.UseCases;
using EnterpriseLayer;
using Frameworks_API.Middlewares;
using FrameworksDrivers_ExternalService;
using InterfaceAdapters_Adapters.Dtos;
using InterfaceAdapters_Adapters.Interfaces;
using InterfaceAdapters_Adapters.Services;
using InterfaceAdapters_Data;
using InterfaceAdapters_Mappers;
using InterfaceAdapters_Models;
using InterfaceAdapters_Presenters;
using InterfaceAdapters_Presenters.ViewModels;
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

builder.Services.AddScoped<IRepository<Beer>, BeerRepository>();
builder.Services.AddScoped<IRepository<Beer>>(services =>   
    services.GetRequiredService<IBeerRepository>());
builder.Services.AddScoped<IBeerRepository, BeerRepository>();
builder.Services.AddScoped<ISaleRepository, SaleRepository>();
builder.Services.AddScoped<IMapper<SaleRequest, SaleResponse, Sale>, SaleMapper>();
builder.Services.AddScoped<GenerateSaleUseCase<SaleRequest, SaleResponse>>();
builder.Services.AddScoped<GetSalesUseCase<SaleRequest, SaleResponse>>();
builder.Services.AddScoped<IExternalServiceAdapter<Post>, PostExternalServiceAdapter>();

var uriPosts = builder.Configuration["BaseUrlPosts"] ?? throw new ArgumentNullException("BaseUrlPosts");
builder.Services.AddHttpClient<IExternalService<PostServiceDto>, PostService>(client =>
{
    client.BaseAddress = new Uri(uriPosts);
});

builder.Services.AddScoped<IMapper<CreateBeerRequest, BeerResponse, Beer>, BeerMapper>();

builder.Services.AddScoped<IPresenter<Beer, BeerViewModel>, BeerPresenter>();
builder.Services.AddScoped<IPresenter<Beer, BeerDetailViewModel>, BeerDetailPresenter>();

builder.Services.AddScoped<DefaultUseCase<Beer,BeerViewModel>>();
builder.Services.AddScoped<DefaultUseCase<Beer, BeerDetailViewModel>>();
builder.Services.AddScoped<AddBeerUseCase<CreateBeerRequest, BeerResponse>>();
builder.Services.AddScoped<GetPostUseCase>();
builder.Services.AddScoped<BeerPresenterDTOMapperUseCase<CreateBeerRequest, BeerResponse, BeerViewModel>>();

var app = builder.Build();

static BeerResponse ToResponse(Beer beer) =>
    new(beer.Id, beer.Name, beer.Style, beer.Alcohol);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

//Middleware
app.UseMiddleware<ExceptionMiddleware>();

#region "****************** Get Raw Data ******************"

app.MapGet("/beers/raw", async (DefaultUseCase<Beer, BeerViewModel> useCase) =>
{
    return Results.Ok(await useCase.GetAllEntitiesAsync());
})
.WithName("GetBeers");

app.MapGet("/beers/raw/{id:int}", async (int id, DefaultUseCase<Beer, BeerViewModel> useCase) =>
{
    var beer = await useCase.GetByIdAsync(id);
    return beer is null
        ? Results.NotFound()
        : Results.Ok(ToResponse(beer));
})
.WithName("GetBeerById");

#endregion

#region "****************** Get Presenters ******************"

app.MapGet("/beers", async (DefaultUseCase<Beer, BeerViewModel> useCase) =>
{
    var beers = await useCase.GetAllWithPresenterAsync();
    return Results.Ok(beers);
})
.WithName("GetBeersWithPresenter");

app.MapGet("/beers/{id:int}", async Task<IResult> (
    int id,
    DefaultUseCase<Beer, BeerViewModel> useCase) =>
{
    var beerViewModel = await useCase.GetByIdWithPresenterAsync(id);

    if (beerViewModel is null)
        return Results.NotFound();

    return Results.Ok(beerViewModel);
})
.WithName("GetBeerWithPresenterById");

app.MapGet("/beerDetail/{id:int}", async (int id, DefaultUseCase<Beer, BeerDetailViewModel> useCase) =>
{
    var beerViewModel = await useCase.GetByIdWithPresenterAsync(id);
    if (beerViewModel is null)
        return Results.NotFound();

    return Results.Ok(beerViewModel);
})
.WithName("GetBeerDetail");

app.MapGet("/beersDetails", async (DefaultUseCase<Beer, BeerDetailViewModel> useCase) =>
{
    var beers = await useCase.GetAllWithPresenterAsync();
    return Results.Ok(beers);
})
.WithName("GetBeersDetails");

#endregion

#region "****************** Post Raw ******************"

app.MapPost("/beers", async Task<IResult> (CreateBeerRequest request, DefaultUseCase<Beer, BeerViewModel> useCase) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            [nameof(request.Name)] = ["El nombre de la cerveza es obligatorio."]
        });
    }

    var beer = new Beer
    {
        Name = request.Name.Trim(),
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

#endregion

#region "****************** Presenter & DTO & Mapper ******************"

app.MapGet(
    "/beers/presenter-dto",
    async (BeerPresenterDTOMapperUseCase<
        CreateBeerRequest,
        BeerResponse,
        BeerViewModel> useCase) =>
    {
        var beers = await useCase.GetBeersAsync();
        return Results.Ok(beers);
    })
    .WithName("GetBeersWithPresenterDto");

app.MapPost(
    "/beers/presenter-dto",
    async (
        CreateBeerRequest request,
        BeerPresenterDTOMapperUseCase<
            CreateBeerRequest,
            BeerResponse,
            BeerViewModel> useCase) =>
    {
        var createdBeer = await useCase.AddBeerAsync(request);

        return Results.CreatedAtRoute(
            "GetBeerById",
            new { id = createdBeer.Id },
            createdBeer);
    })
    .WithName("AddBeerWithPresenterDto");

#endregion

#region "****************** Post Mapper ******************"

app.MapPost("/beers/mapper/", async (CreateBeerRequest request, AddBeerUseCase<CreateBeerRequest, BeerResponse> useCase) =>
{
    var createdBeer = await useCase.ExecuteAsync(request);
    return Results.CreatedAtRoute(
        "GetBeerById",
        new { id = createdBeer.Id },
        createdBeer);
})
.WithName("AddBeerWithMapper");

#endregion

#region "****************** Sales ******************"

app.MapPost("/sales", async (SaleRequest request, GenerateSaleUseCase<SaleRequest, SaleResponse> useCase) =>
{
    var createdSale = await useCase.ExecuteAsync(request);
    return Results.CreatedAtRoute("GetSaleById", new { id = createdSale.Id }, createdSale);
})
.WithName("AddSale");

app.MapGet("/sales/{id:int}", async (int id, GetSalesUseCase<SaleRequest, SaleResponse> useCase) =>
{
    var sale = await useCase.GetByIdAsync(id);
    return sale is null ? Results.NotFound() : Results.Ok(sale);
})
.WithName("GetSaleById");

app.MapGet("/sales", async (GetSalesUseCase<SaleRequest, SaleResponse> useCase) =>
{
    return Results.Ok(await useCase.GetAllAsync());
})
.WithName("GetAllSales");

app.MapGet("/sales/date-range", async (
    DateTime startDate,
    DateTime endDate,
    GetSalesUseCase<SaleRequest, SaleResponse> useCase) =>
{
    if (startDate > endDate)
    {
        return Results.BadRequest(new { message = "startDate must be earlier than or equal to endDate." });
    }

    return Results.Ok(await useCase.GetByDateRangeAsync(startDate, endDate));
})
.WithName("GetSalesByDateRange");

app.MapGet("/sales/total-greater-than", async (
    decimal total,
    GetSalesUseCase<SaleRequest, SaleResponse> useCase) =>
{
    return Results.Ok(await useCase.ExecuteAsync(sale => sale.Total > total));
})
.WithName("GetSalesWithTotalGreaterThan");

#endregion

#region "****************** External Services ******************"

app.MapGet("/posts", async (GetPostUseCase useCase) =>
{
    return await useCase.ExecuteAsync();
})
.WithName("GetPosts");

#endregion

app.UseHttpsRedirection();

app.Run(); 