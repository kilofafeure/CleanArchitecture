namespace InterfaceAdapters_Models;

public sealed record CreateBeerRequest(string Name, string Style, decimal Alcohol);

public sealed record BeerResponse(int Id, string Name, string Style, decimal Alcohol);
