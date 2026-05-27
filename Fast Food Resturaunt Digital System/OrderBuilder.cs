using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace Fast_Food_Resturaunt_Digital_System
{
    public partial class OrderBuilder : UserControl
    {
        public OrderBuilder()
        {
            InitializeComponent();
            SetupPOS();
        }

        private BindingList<Item> _itemsDGV = new BindingList<Item>();
        private BindingList<OrderItem> _orderDGV = new BindingList<OrderItem>();
        private string csvPath = "./ProductCatalogue.csv";

        private void SetupPOS() //I'd like to change this system to make a gallery style view instead of a table, maybe only for the itemsDGV and not the orderDGV, but only if I have time
                                //My thought is "have something that works first" then I can iterate on that
        {
            string path = csvPath;

            var tempData = InventoryService.LoadFromCSV(path);
            _itemsDGV.Clear();

            foreach (var item in tempData)
            {
                _itemsDGV.Add(item);
            }
            itemsDGV.DataSource = _itemsDGV;


            itemsDGV.ReadOnly = true;
            itemsDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            itemsDGV.MultiSelect = false;

            orderDGV.ReadOnly = true;
            orderDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            orderDGV.MultiSelect = false;
            
            itemsDGV.AutoGenerateColumns = false;
            itemsDGV.Columns.Clear();
            itemsDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductID", HeaderText = "ID", Name = "IDCol", Width = 50});
            itemsDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Name", Name = "NameCol", Width = 100 });

            orderDGV.AutoGenerateColumns = false;
            orderDGV.Columns.Clear();
            orderDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductID", HeaderText = "ID", Width = 50});
            orderDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProdutName", HeaderText = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill});
            orderDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Price", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            orderDGV.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ItemQuantity", HeaderText = "Qty", Width = 50});

            orderDGV.DataSource = _orderDGV;
            orderDGV.AllowDrop = true;
        }

        private void CheckoutBtn_Click(object sender, EventArgs e)
        {
            decimal total = _orderDGV.Sum(i => i.SubTotal);
            if (total > 0)
            {
                POS MAIN = this.ParentForm as POS;
                if (MAIN != null)
                {
                    MAIN.CheckoutClicked(new Checkout());
                }
            }
            else
            {
                MessageBox.Show("Items must be present in the order to checkout");
            }
            
        }

        private void itemsDGV_MouseDown(object sender, MouseEventArgs e)
        {
            if (itemsDGV.SelectedRows.Count > 0)
            {
                try
                {
                    var item =
                    (Item)itemsDGV.SelectedRows[0].DataBoundItem;
                    itemsDGV.DoDragDrop(item, DragDropEffects.Copy);
                }
                catch(Exception ex)
                {
                    MessageBox.Show($"Error orccured: {ex.Message}");
                    return;
                }
            }
        }

        private void orderDGV_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(typeof(Item)))
                e.Effect = DragDropEffects.Copy;
        }

        private void orderDGV_DragDrop(object sender, DragEventArgs e)
        {
            Item droppedItem =
                (Item)e.Data.GetData(typeof(Item));
            AddItemToOrder(droppedItem);
            UpdateDiscount();
        }

        private void AddItemToOrder(Item item)
        {
            var existingItem = _orderDGV.FirstOrDefault(i =>
            i.ProductID == item.ProductID);
            if (existingItem != null)
            {
                    existingItem.ItemQuantity++;
            }
            else
            {
                _orderDGV.Add(new OrderItem{
                    ProductID = item.ProductID,
                    ProductName = item.ProductName,
                    UnitPrice = item.UnitPrice,
                    ItemQuantity = item.UnitQuantity + 1,
    

                });
            }

            _orderDGV.ResetBindings();

            UpdateTotal();
        }
        public void UpdateTotal()
        {
            decimal total = _orderDGV.Sum(i => i.SubTotal);
            CheckoutBtn.Text = $"Checkout: ${total:F2}";
        }

        public void DiscountBtn_Click(object sender, EventArgs e)
        {
            /* var discountPopup = new DiscountPopup();
            discountPopup.FormBorderStyle = FormBorderStyle.None;
            discountPopup.Show(this); */

            DiscountPopup.Visible = true;
        }

        private void ClearBtn_Click(object sender, EventArgs e)
        {
            _orderDGV.Clear();
            UpdateTotal();
        }

        private void DiscountPopupClose(object sender, EventArgs e)
        {
            DiscountPopup.Visible = false;
        }

        private void DiscountConfirm_Click(object sender, EventArgs e)
        {
            var discountToChange = _orderDGV.FirstOrDefault(p => p.ProductID == 9999);
            int amount = 0;
            int.TryParse(DiscountAmount.Text, out amount);
            DiscountPopup.Visible = false;

            {   if (Regex.IsMatch(DiscountAmount.Text, @"^[0-9 ]+$"))
                {
                    amount = Math.Min(Math.Max(amount, 100), 100);
                if (discountToChange != null)
                    {
                        _orderDGV.Remove(discountToChange);
                        _orderDGV.Add(new OrderItem
                        {
                            ProductID = 9999,
                            ProductName = $"{amount}% Discount",
                            ItemQuantity = 1,
                            UnitPrice = _orderDGV.Sum(i => i.SubTotal) * -amount / 100
                        });
                        UpdateTotal();
                    }
                    else
                    {
                        amount = Math.Min(Math.Max(amount, 100), 100);
                        _orderDGV.Add(new OrderItem
                        {
                            ProductID = 9999,
                            ProductName = $"{amount}% Discount",
                            ItemQuantity = 1,
                            UnitPrice = _orderDGV.Sum(i => i.SubTotal) * -amount / 100
                        });
                        UpdateTotal();
                    }
                }
                else
                {
                    if (discountToChange == null)
                    {
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Discount percentage must be a valid positive number, with no special characters");
                    }
                }
            }
        }

        private void UpdateDiscount()
        {
            var discountToChange = _orderDGV.FirstOrDefault(p => p.ProductID == 9999);
            int amount = 0;
            int.TryParse(DiscountAmount.Text, out amount);
            DiscountPopup.Visible = false;

            {
                if (discountToChange != null && Regex.IsMatch(DiscountAmount.Text, @"^[0-9 ]+$"))
                {
                    amount = Math.Min(Math.Max(amount, 100), 100);
                    _orderDGV.Remove(discountToChange);
                    _orderDGV.Add(new OrderItem
                    {
                        ProductID = 9999,
                        ProductName = $"{amount}% Discount",
                        ItemQuantity = 1,
                        UnitPrice = _orderDGV.Sum(i => i.SubTotal) * -amount / 100
                    });
                    UpdateTotal();
                }
                else
                {
                    if (discountToChange == null)
                    {
                        return;
                    }
                    else
                    {
                        MessageBox.Show("Discount percentage must be a valid positive number, with no special characters");
                    }
                }
                

            }
        }

        private void orderDGV_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ContextMenu m = new ContextMenu();
                m.MenuItems.Add(new MenuItem("Delete"));
            }
        }
        private void orderDGVrclickDelete_MouseDown(object sender, MouseEventArgs e)
        {
            var rows = orderDGV.SelectedRows;
            if (rows.Count > 0)
            {
                orderDGV.Rows.Remove(orderDGV.SelectedRows[rows.Count]);
                _orderDGV.ResetBindings();
                UpdateTotal();
                UpdateDiscount();
            }
            else
            {
                MessageBox.Show("Please select rows to delete");
            }

        }
        private void orderDGVrclickChangeQty_MouseDown(object sender, MouseEventArgs e)
        {

        }
    }
}
