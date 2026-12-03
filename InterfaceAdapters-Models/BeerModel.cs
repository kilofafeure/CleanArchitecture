namespace InterfaceAdapters_Models
{
    public class BeerModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
        public decimal Alcohol { get; set; }
    }
}
