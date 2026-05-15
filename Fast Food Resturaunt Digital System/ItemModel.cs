using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fast_Food_Resturaunt_Digital_System
{
    public class Item
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitQuantity { get; set; }
        public decimal SubTotal => UnitPrice * UnitQuantity;
    }

    public class Order
    {
        public string OrderNumber { get; set; }
        public string Description { get; set; }
        public DateTime OrderDate { get; set; }
        public List<Item> Items { get; set; } = new List<Item>();
        public decimal TotalAmount { get; set; }
    }

    internal class ItemModel
    {

    }
}
