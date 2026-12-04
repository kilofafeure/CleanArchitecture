namespace InterfaceAdapters_Mappers.Dto
{
    public class BeerRequestDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
        public decimal Alcohol { get; set; }
    }
}
