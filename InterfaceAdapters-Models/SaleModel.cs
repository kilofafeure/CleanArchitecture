namespace InterfaceAdapters_Models;

public sealed record SaleRequest(IReadOnlyList<SaleConceptRequest> Concepts);

public sealed record SaleConceptRequest(int IdBeer, int Quantity, decimal UnitPrice);

public sealed record SaleResponse(
    int Id,
    DateTime Date,
    decimal Total,
    IReadOnlyList<SaleConceptResponse> Concepts);

public sealed record SaleConceptResponse(int IdBeer, int Quantity, decimal UnitPrice);

