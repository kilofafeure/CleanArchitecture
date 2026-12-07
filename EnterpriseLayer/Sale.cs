namespace EnterpriseLayer
{
    public class Sale
    {
        private Sale() { }

        public int Id { get; private set; }
        public DateTime Date { get; private set; }
        public decimal Total { get; private set; }
        public List<Concept> Concepts { get; private set; } = [];

        public Sale(DateTime date, List<Concept> concepts)
        {
            Date = date;
            Concepts = concepts;
            Total = GetTotal();
        }

        public Sale(int id, DateTime date, List<Concept> concepts)
            : this(date, concepts)
        {
            Id = id;
        }

        private decimal GetTotal()
            => Concepts.Sum(concept => concept.Price);
    }
}
