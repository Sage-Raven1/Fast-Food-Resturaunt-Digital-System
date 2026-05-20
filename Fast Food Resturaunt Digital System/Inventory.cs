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
         private BindingList<Item> _inventoryList = new BindingList<Item>();
         private BindingSource _bindingSource = new BindingSource();
         string filePath = "./ProductCatalogue.csv";
         
         
        public Inventory()
        {
            InitializeComponent();
            SetupInv();
        }

        private BindingList<Item> _InventoryDGV = new BindingList<Item>();

        private void SetupInv()
        {
            InventoryDGV.ReadOnly = true;
            InventoryDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            InventoryDGV.MultiSelect = false;

            InventoryDGV.AutoGenerateColumns = true;
        }

        private void Inventory_Load(object sender, EventArgs e)
        {
            var tempData = InventoryService.LoadFromCSV(filePath);
            _inventoryList.Clear();

            foreach (var item in tempData)
            {
                _inventoryList.Add(item);
            }
        
        }

    }
}
