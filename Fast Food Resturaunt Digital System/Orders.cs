using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fast_Food_Resturaunt_Digital_System
{
    public class OrderItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public int ItemQuantity { get; set; }
        public decimal SubTotal => UnitPrice * ItemQuantity;
    }
    public class Order
    {
        public string OrderNumber { get; set; }
        public string Description { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderItem> OrderItem { get; set; } = new List<OrderItem>();
        public decimal TotalAmount { get; set; }
    }
}
