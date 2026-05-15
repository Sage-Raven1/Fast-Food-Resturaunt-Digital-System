using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Fast_Food_Resturaunt_Digital_System
{
    public partial class Inventory : UserControl
    {
        /* private BindingList<Product> _inventoryList = mew BindingList<product>();
         * private BindingSource _bindingSource = new BindingSource();
         * string filePath = "./product.csv";
         * 
         */
        public Inventory()
        {
            InitializeComponent();
        }

        private void Inventory_Load(object sender, EventArgs e)
        {
        /*    var tempData = InventoryService.LoadFromCSV(filepath);
            _inventoryList.Clear();

            foreach (var item in tempData)
            {
                _inventoryList.Add(item);
            }
        */
        }
    }
}
