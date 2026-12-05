using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceAdapters_Presenters.ViewModels
{
    public class BeerDetailViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Alcohol { get; set; } = string.Empty;
        public string Style { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
