namespace Fast_Food_Resturaunt_Digital_System
{
    partial class Inventory
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.InventoryDGV = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.UpdateBtn = new System.Windows.Forms.Button();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.DeleteGb = new System.Windows.Forms.GroupBox();
            this.DeleteTxtbox = new System.Windows.Forms.TextBox();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.AddBtn = new System.Windows.Forms.Button();
            this.ItemDetailsGb = new System.Windows.Forms.GroupBox();
            this.ClearBtn = new System.Windows.Forms.Button();
            this.QtyTxtbox = new System.Windows.Forms.TextBox();
            this.Qtylbl = new System.Windows.Forms.Label();
            this.Pricelbl = new System.Windows.Forms.Label();
            this.PriceTxtbox = new System.Windows.Forms.TextBox();
            this.NameTxtbox = new System.Windows.Forms.TextBox();
            this.Namelbl = new System.Windows.Forms.Label();
            this.IDlbl = new System.Windows.Forms.Label();
            this.IDTxtbox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.InventoryDGV)).BeginInit();
            this.panel1.SuspendLayout();
            this.DeleteGb.SuspendLayout();
            this.ItemDetailsGb.SuspendLayout();
            this.SuspendLayout();
            // 
            // InventoryDGV
            // 
            this.InventoryDGV.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.InventoryDGV.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.InventoryDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.InventoryDGV.Location = new System.Drawing.Point(200, 0);
            this.InventoryDGV.Name = "InventoryDGV";
            this.InventoryDGV.Size = new System.Drawing.Size(985, 790);
            this.InventoryDGV.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.UpdateBtn);
            this.panel1.Controls.Add(this.SaveBtn);
            this.panel1.Controls.Add(this.DeleteGb);
            this.panel1.Controls.Add(this.AddBtn);
            this.panel1.Controls.Add(this.ItemDetailsGb);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 790);
            this.panel1.TabIndex = 1;
            // 
            // UpdateBtn
            // 
            this.UpdateBtn.Location = new System.Drawing.Point(115, 170);
            this.UpdateBtn.Name = "UpdateBtn";
            this.UpdateBtn.Size = new System.Drawing.Size(75, 30);
            this.UpdateBtn.TabIndex = 5;
            this.UpdateBtn.Text = "Update";
            this.UpdateBtn.UseVisualStyleBackColor = true;
            this.UpdateBtn.Click += new System.EventHandler(this.UpdateBtn_Click);
            // 
            // SaveBtn
            // 
            this.SaveBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.SaveBtn.Location = new System.Drawing.Point(30, 740);
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Size = new System.Drawing.Size(140, 30);
            this.SaveBtn.TabIndex = 4;
            this.SaveBtn.Text = "Save Changes";
            this.SaveBtn.UseVisualStyleBackColor = true;
            this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            // 
            // DeleteGb
            // 
            this.DeleteGb.Controls.Add(this.DeleteTxtbox);
            this.DeleteGb.Controls.Add(this.DeleteBtn);
            this.DeleteGb.Location = new System.Drawing.Point(10, 205);
            this.DeleteGb.Name = "DeleteGb";
            this.DeleteGb.Size = new System.Drawing.Size(180, 100);
            this.DeleteGb.TabIndex = 3;
            this.DeleteGb.TabStop = false;
            this.DeleteGb.Text = "Delete product with ID/Name:";
            // 
            // DeleteTxtbox
            // 
            this.DeleteTxtbox.Location = new System.Drawing.Point(40, 30);
            this.DeleteTxtbox.Name = "DeleteTxtbox";
            this.DeleteTxtbox.Size = new System.Drawing.Size(100, 20);
            this.DeleteTxtbox.TabIndex = 1;
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.Location = new System.Drawing.Point(40, 60);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(100, 30);
            this.DeleteBtn.TabIndex = 0;
            this.DeleteBtn.Text = "Delete";
            this.DeleteBtn.UseVisualStyleBackColor = true;
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click);
            // 
            // AddBtn
            // 
            this.AddBtn.Location = new System.Drawing.Point(10, 170);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Size = new System.Drawing.Size(75, 30);
            this.AddBtn.TabIndex = 1;
            this.AddBtn.Text = "Add";
            this.AddBtn.UseVisualStyleBackColor = true;
            this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
            // 
            // ItemDetailsGb
            // 
            this.ItemDetailsGb.Controls.Add(this.ClearBtn);
            this.ItemDetailsGb.Controls.Add(this.QtyTxtbox);
            this.ItemDetailsGb.Controls.Add(this.Qtylbl);
            this.ItemDetailsGb.Controls.Add(this.Pricelbl);
            this.ItemDetailsGb.Controls.Add(this.PriceTxtbox);
            this.ItemDetailsGb.Controls.Add(this.NameTxtbox);
            this.ItemDetailsGb.Controls.Add(this.Namelbl);
            this.ItemDetailsGb.Controls.Add(this.IDlbl);
            this.ItemDetailsGb.Controls.Add(this.IDTxtbox);
            this.ItemDetailsGb.Location = new System.Drawing.Point(10, 10);
            this.ItemDetailsGb.Name = "ItemDetailsGb";
            this.ItemDetailsGb.Size = new System.Drawing.Size(180, 150);
            this.ItemDetailsGb.TabIndex = 0;
            this.ItemDetailsGb.TabStop = false;
            this.ItemDetailsGb.Text = "Item Details";
            // 
            // ClearBtn
            // 
            this.ClearBtn.Location = new System.Drawing.Point(25, 115);
            this.ClearBtn.Name = "ClearBtn";
            this.ClearBtn.Size = new System.Drawing.Size(130, 30);
            this.ClearBtn.TabIndex = 8;
            this.ClearBtn.Text = "Clear";
            this.ClearBtn.UseVisualStyleBackColor = true;
            this.ClearBtn.Click += new System.EventHandler(this.ClearBtn_Click);
            // 
            // QtyTxtbox
            // 
            this.QtyTxtbox.Location = new System.Drawing.Point(70, 90);
            this.QtyTxtbox.Name = "QtyTxtbox";
            this.QtyTxtbox.Size = new System.Drawing.Size(100, 20);
            this.QtyTxtbox.TabIndex = 7;
            // 
            // Qtylbl
            // 
            this.Qtylbl.AutoSize = true;
            this.Qtylbl.Location = new System.Drawing.Point(10, 92);
            this.Qtylbl.Name = "Qtylbl";
            this.Qtylbl.Size = new System.Drawing.Size(46, 13);
            this.Qtylbl.TabIndex = 6;
            this.Qtylbl.Text = "Quantity";
            // 
            // Pricelbl
            // 
            this.Pricelbl.AutoSize = true;
            this.Pricelbl.Location = new System.Drawing.Point(10, 68);
            this.Pricelbl.Name = "Pricelbl";
            this.Pricelbl.Size = new System.Drawing.Size(31, 13);
            this.Pricelbl.TabIndex = 5;
            this.Pricelbl.Text = "Price";
            // 
            // PriceTxtbox
            // 
            this.PriceTxtbox.Location = new System.Drawing.Point(70, 65);
            this.PriceTxtbox.Name = "PriceTxtbox";
            this.PriceTxtbox.Size = new System.Drawing.Size(100, 20);
            this.PriceTxtbox.TabIndex = 4;
            // 
            // NameTxtbox
            // 
            this.NameTxtbox.Location = new System.Drawing.Point(70, 40);
            this.NameTxtbox.Name = "NameTxtbox";
            this.NameTxtbox.Size = new System.Drawing.Size(100, 20);
            this.NameTxtbox.TabIndex = 3;
            // 
            // Namelbl
            // 
            this.Namelbl.AutoSize = true;
            this.Namelbl.Location = new System.Drawing.Point(10, 42);
            this.Namelbl.Name = "Namelbl";
            this.Namelbl.Size = new System.Drawing.Size(35, 13);
            this.Namelbl.TabIndex = 2;
            this.Namelbl.Text = "Name";
            // 
            // IDlbl
            // 
            this.IDlbl.AutoSize = true;
            this.IDlbl.Location = new System.Drawing.Point(10, 18);
            this.IDlbl.Name = "IDlbl";
            this.IDlbl.Size = new System.Drawing.Size(18, 13);
            this.IDlbl.TabIndex = 1;
            this.IDlbl.Text = "ID";
            // 
            // IDTxtbox
            // 
            this.IDTxtbox.Location = new System.Drawing.Point(70, 15);
            this.IDTxtbox.Name = "IDTxtbox";
            this.IDTxtbox.Size = new System.Drawing.Size(100, 20);
            this.IDTxtbox.TabIndex = 0;
            // 
            // Inventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.InventoryDGV);
            this.Name = "Inventory";
            this.Size = new System.Drawing.Size(1185, 790);
            this.Load += new System.EventHandler(this.Inventory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.InventoryDGV)).EndInit();
            this.panel1.ResumeLayout(false);
            this.DeleteGb.ResumeLayout(false);
            this.DeleteGb.PerformLayout();
            this.ItemDetailsGb.ResumeLayout(false);
            this.ItemDetailsGb.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView InventoryDGV;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.GroupBox DeleteGb;
        private System.Windows.Forms.TextBox DeleteTxtbox;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.GroupBox ItemDetailsGb;
        private System.Windows.Forms.Button ClearBtn;
        private System.Windows.Forms.TextBox QtyTxtbox;
        private System.Windows.Forms.Label Qtylbl;
        private System.Windows.Forms.Label Pricelbl;
        private System.Windows.Forms.TextBox PriceTxtbox;
        private System.Windows.Forms.TextBox NameTxtbox;
        private System.Windows.Forms.Label Namelbl;
        private System.Windows.Forms.Label IDlbl;
        private System.Windows.Forms.TextBox IDTxtbox;
        private System.Windows.Forms.Button UpdateBtn;
    }
}
