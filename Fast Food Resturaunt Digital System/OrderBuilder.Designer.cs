namespace Fast_Food_Resturaunt_Digital_System
{
    partial class OrderBuilder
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.itemsDGV = new System.Windows.Forms.DataGridView();
            this.orderDGV = new System.Windows.Forms.DataGridView();
            this.CheckoutBtn = new System.Windows.Forms.Button();
            this.DiscountBtn = new System.Windows.Forms.Button();
            this.ClearBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.itemsDGV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderDGV)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(885, 40);
            this.panel1.TabIndex = 6;
            // 
            // itemsDGV
            // 
            this.itemsDGV.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.itemsDGV.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.itemsDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemsDGV.Location = new System.Drawing.Point(0, 0);
            this.itemsDGV.Name = "itemsDGV";
            this.itemsDGV.Size = new System.Drawing.Size(885, 790);
            this.itemsDGV.TabIndex = 8;
            this.itemsDGV.MouseDown += new System.Windows.Forms.MouseEventHandler(this.itemsDGV_MouseDown);
            // 
            // orderDGV
            // 
            this.orderDGV.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.orderDGV.BackgroundColor = System.Drawing.SystemColors.Menu;
            this.orderDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderDGV.Location = new System.Drawing.Point(885, 46);
            this.orderDGV.Name = "orderDGV";
            this.orderDGV.Size = new System.Drawing.Size(300, 750);
            this.orderDGV.TabIndex = 9;
            this.orderDGV.DragDrop += new System.Windows.Forms.DragEventHandler(this.orderDGV_DragDrop);
            this.orderDGV.DragEnter += new System.Windows.Forms.DragEventHandler(this.orderDGV_DragEnter);
            // 
            // CheckoutBtn
            // 
            this.CheckoutBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.CheckoutBtn.Location = new System.Drawing.Point(890, 735);
            this.CheckoutBtn.Name = "CheckoutBtn";
            this.CheckoutBtn.Size = new System.Drawing.Size(291, 51);
            this.CheckoutBtn.TabIndex = 10;
            this.CheckoutBtn.Text = "Checkout: Nothing selected";
            this.CheckoutBtn.UseVisualStyleBackColor = true;
            this.CheckoutBtn.Click += new System.EventHandler(this.CheckoutBtn_Click);
            // 
            // DiscountBtn
            // 
            this.DiscountBtn.Location = new System.Drawing.Point(890, 5);
            this.DiscountBtn.Name = "DiscountBtn";
            this.DiscountBtn.Size = new System.Drawing.Size(140, 35);
            this.DiscountBtn.TabIndex = 11;
            this.DiscountBtn.Text = "Add Discount";
            this.DiscountBtn.UseVisualStyleBackColor = true;
            this.DiscountBtn.Click += new System.EventHandler(this.DiscountBtn_Click);
            // 
            // ClearBtn
            // 
            this.ClearBtn.Location = new System.Drawing.Point(1040, 5);
            this.ClearBtn.Name = "ClearBtn";
            this.ClearBtn.Size = new System.Drawing.Size(140, 35);
            this.ClearBtn.TabIndex = 12;
            this.ClearBtn.Text = "Clear Order";
            this.ClearBtn.UseVisualStyleBackColor = true;
            this.ClearBtn.Click += new System.EventHandler(this.ClearBtn_Click);
            // 
            // OrderBuilder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ClearBtn);
            this.Controls.Add(this.DiscountBtn);
            this.Controls.Add(this.CheckoutBtn);
            this.Controls.Add(this.orderDGV);
            this.Controls.Add(this.itemsDGV);
            this.Controls.Add(this.panel1);
            this.Name = "OrderBuilder";
            this.Size = new System.Drawing.Size(1185, 790);
            ((System.ComponentModel.ISupportInitialize)(this.itemsDGV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderDGV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView itemsDGV;
        private System.Windows.Forms.DataGridView orderDGV;
        private System.Windows.Forms.Button CheckoutBtn;
        private System.Windows.Forms.Button DiscountBtn;
        private System.Windows.Forms.Button ClearBtn;
    }
}
