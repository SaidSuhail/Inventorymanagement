using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventorymanagement.Model
{
    public class Purchase
    {
        public int PurchaseId { get; set; }     
        public int ItemId { get; set; }         
        public string ItemName { get; set; }    
        public int Quantity { get; set; }       
        public decimal PurchasePrice { get; set; } 
        public string Supplier { get; set; }    
        public DateTime PurchaseDate { get; set; } 
        public decimal TotalPrice
        {
            get { return Quantity * PurchasePrice; }
        }
    }
}
