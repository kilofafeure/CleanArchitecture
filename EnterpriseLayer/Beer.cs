namespace EnterpriseLayer
{
    public class Beer
    {
        public int Id { get; set;}
        public string Name { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
        public decimal Alcohol { get; set; }
        public bool IsStrongBeer() => Alcohol > 4.5m;
    }
}
