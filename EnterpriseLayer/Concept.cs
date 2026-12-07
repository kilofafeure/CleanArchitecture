namespace EnterpriseLayer
{
    public class Concept
    {
        private Concept() { }

        public int IdBeer { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal Price => Quantity * UnitPrice;

        public Concept(int idBeer, int quantity, decimal unitPrice)
        {
            IdBeer = idBeer;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
    }
}
