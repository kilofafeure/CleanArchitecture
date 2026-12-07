namespace InterfaceAdapters_Data.Persistence;

public sealed class SaleRecord
{
    public int Id { get; set; }
    public DateTime CreationDate { get; set; }
    public decimal Total { get; set; }
    public List<SaleConceptRecord> Concepts { get; set; } = [];
}

public sealed class SaleConceptRecord
{
    public int Id { get; set; }
    public int IdBeer { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public int IdSale { get; set; }
}
