using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseLayer
{
    public class Concept(int idBeer, int quantity, decimal unitPrice)
    {
        public int IdBeer { get; } = idBeer;
        public int Quantity { get; } = quantity;
        public decimal UnitPrice { get; } = unitPrice;
        public decimal Price => Quantity * UnitPrice;
    }
}
