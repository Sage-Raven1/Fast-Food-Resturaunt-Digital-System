using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

            InventoryDGV.AutoGenerateColumns = false;
            InventoryDGV.Columns.Clear();
            InventoryDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductID", HeaderText = "ID", Name = "IDCol", Width = 100 });
            InventoryDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Name", Name  = "NameCol", Width = 200 });
            InventoryDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Price", Name = "PriceCol", Width = 50 });
            InventoryDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitQuantity", HeaderText = "Quantity", Name = "QtyCol", Width = 100 });
            InventoryDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SubTotal", HeaderText = "SubTotal", Name = "SubTotalCol", Width = 75 });
        }

        private void Inventory_Load(object sender, EventArgs e)
        {
            string path = filePath;

            var tempData = InventoryService.LoadFromCSV(path);
            _inventoryList.Clear();

            foreach (var item in tempData)
            {
                _inventoryList.Add(item);
            }

            InventoryDGV.DataSource = _inventoryList;
        
        }

        private bool ValidateInputs()
        {
            if (!Regex.IsMatch(NameTxtbox.Text, @"^[a-zA-Z0-9 ]+$"))
            {
                MessageBox.Show("Name contains invalid characters.");
                return false;
            }

            if (!decimal.TryParse(PriceTxtbox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Price must be a valid positive number");
                return false;
            }

            if (!int.TryParse(QtyTxtbox.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Quantity must be a valid positive number");
            }

            return true;
        }

        private void ClearFields()
        {
            IDTxtbox.Clear();
            NameTxtbox.Clear();
            PriceTxtbox.Clear();
            QtyTxtbox.Clear();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            int newID = _inventoryList.Count + 10000;
            string name = NameTxtbox.Text;
            decimal price = decimal.Parse(PriceTxtbox.Text);
            int quantity = int.Parse(QtyTxtbox.Text);

            Item newItem = new Item(newID, name, price, quantity);
            _inventoryList.Add(newItem);
            _bindingSource.ResetBindings(false);
            ClearFields();
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(IDTxtbox.Text, out int targetID))
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }

            var itemToUpdate = _inventoryList.FirstOrDefault(p => p.ProductID == targetID);

            if (targetID != null)
            {
                if (ValidateInputs())
                {
                    itemToUpdate.ProductName = NameTxtbox.Text;
                    itemToUpdate.UnitPrice = decimal.Parse(PriceTxtbox.Text);
                    itemToUpdate.UnitQuantity = int.Parse(QtyTxtbox.Text);

                    _bindingSource.ResetBindings(false);
                    InventoryDGV.Refresh();

                    ClearFields();
                    MessageBox.Show("Item updated successfully");
                }
            }
            else
            {
                MessageBox.Show("Item ID not found");
            }
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            string searchTerm = DeleteTxtbox.Text.Trim();
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                MessageBox.Show("Please enter a valid ID or Name to delete");
                return;
            }

            Item itemToDelete = _inventoryList.FirstOrDefault(p =>
            p.ProductID.ToString() == searchTerm ||
            p.ProductName.Equals(searchTerm, StringComparison.OrdinalIgnoreCase));

            if (itemToDelete != null)
            {
                DialogResult result = MessageBox.Show($"Are you sure you want to delete {itemToDelete.ProductName}?", "Confirm Delete", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    _inventoryList.Remove(itemToDelete);
                    DeleteTxtbox.Clear();
                    MessageBox.Show("Product Deleted Successfully");
                }
            }
            else
            {
                MessageBox.Show("No product found");
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string path = filePath;
                List<Item> listToSave = _inventoryList.ToList();
                InventoryService.SaveToCSV(path, listToSave);
                MessageBox.Show("Changes saved successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
    }
}
