using System;
using System.Collections.Generic;
using System.Text;

namespace StockManager.Core.Models
{
    public class StockItem
    {
        //Public so other classes can access these methods
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
