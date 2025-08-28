using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventorymanagement.Model
{
    public class ItemModel
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public string? Department { get; set; }
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int Number { get; set; }
    }
}
