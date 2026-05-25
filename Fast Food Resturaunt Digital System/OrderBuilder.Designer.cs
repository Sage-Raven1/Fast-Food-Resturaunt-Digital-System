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
            this.components = new System.ComponentModel.Container();
            this.itemsDGV = new System.Windows.Forms.DataGridView();
            this.orderDGV = new System.Windows.Forms.DataGridView();
            this.CheckoutBtn = new System.Windows.Forms.Button();
            this.DiscountBtn = new System.Windows.Forms.Button();
            this.ClearBtn = new System.Windows.Forms.Button();
            this.DiscountPopup = new System.Windows.Forms.ToolStripContainer();
            this.DiscountMenu1 = new System.Windows.Forms.ToolStrip();
            this.DiscountAmount = new System.Windows.Forms.ToolStripComboBox();
            this.DiscountConfirm = new System.Windows.Forms.ToolStripButton();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.orderDGVrclickMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.orderDGVrclickDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.orderDGVrclickChangeQty = new System.Windows.Forms.ToolStripMenuItem();
            this.orderDGVrclickQtyBox = new System.Windows.Forms.ToolStripTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.itemsDGV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderDGV)).BeginInit();
            this.DiscountPopup.ContentPanel.SuspendLayout();
            this.DiscountPopup.SuspendLayout();
            this.DiscountMenu1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.orderDGVrclickMenu.SuspendLayout();
            this.SuspendLayout();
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
            this.orderDGV.ContextMenuStrip = this.orderDGVrclickMenu;
            this.orderDGV.Location = new System.Drawing.Point(885, 46);
            this.orderDGV.Name = "orderDGV";
            this.orderDGV.Size = new System.Drawing.Size(300, 750);
            this.orderDGV.TabIndex = 9;
            this.orderDGV.DragDrop += new System.Windows.Forms.DragEventHandler(this.orderDGV_DragDrop);
            this.orderDGV.DragEnter += new System.Windows.Forms.DragEventHandler(this.orderDGV_DragEnter);
            this.orderDGV.MouseClick += new System.Windows.Forms.MouseEventHandler(this.orderDGV_MouseDown);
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
            // DiscountPopup
            // 
            this.DiscountPopup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // DiscountPopup.ContentPanel
            // 
            this.DiscountPopup.ContentPanel.Controls.Add(this.DiscountMenu1);
            this.DiscountPopup.ContentPanel.Cursor = System.Windows.Forms.Cursors.Default;
            this.DiscountPopup.ContentPanel.Size = new System.Drawing.Size(150, 25);
            this.DiscountPopup.Location = new System.Drawing.Point(890, 5);
            this.DiscountPopup.Name = "DiscountPopup";
            this.DiscountPopup.Size = new System.Drawing.Size(150, 50);
            this.DiscountPopup.TabIndex = 13;
            this.DiscountPopup.Text = "toolStripContainer1";
            // 
            // DiscountPopup.TopToolStripPanel
            // 
            this.DiscountPopup.TopToolStripPanel.RendererChanged += new System.EventHandler(this.DiscountBtn_Click);
            this.DiscountPopup.Visible = false;
            this.DiscountPopup.Leave += new System.EventHandler(this.DiscountPopupClose);
            // 
            // DiscountMenu1
            // 
            this.DiscountMenu1.Dock = System.Windows.Forms.DockStyle.None;
            this.DiscountMenu1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.DiscountMenu1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DiscountAmount,
            this.DiscountConfirm});
            this.DiscountMenu1.Location = new System.Drawing.Point(0, 0);
            this.DiscountMenu1.Name = "DiscountMenu1";
            this.DiscountMenu1.Size = new System.Drawing.Size(149, 25);
            this.DiscountMenu1.TabIndex = 0;
            this.DiscountMenu1.Text = "toolStrip1";
            // 
            // DiscountAmount
            // 
            this.DiscountAmount.Items.AddRange(new object[] {
            "5",
            "10",
            "25",
            "50",
            "75"});
            this.DiscountAmount.Name = "DiscountAmount";
            this.DiscountAmount.Size = new System.Drawing.Size(121, 25);
            // 
            // DiscountConfirm
            // 
            this.DiscountConfirm.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.DiscountConfirm.Image = global::Fast_Food_Resturaunt_Digital_System.Properties.Resources.check_4787_32;
            this.DiscountConfirm.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.DiscountConfirm.Name = "DiscountConfirm";
            this.DiscountConfirm.Size = new System.Drawing.Size(23, 22);
            this.DiscountConfirm.Text = "toolStripButton1";
            this.DiscountConfirm.Click += new System.EventHandler(this.DiscountConfirm_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBox1});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(161, 29);
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(100, 23);
            // 
            // orderDGVrclickMenu
            // 
            this.orderDGVrclickMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.orderDGVrclickDelete,
            this.toolStripSeparator1,
            this.orderDGVrclickChangeQty,
            this.orderDGVrclickQtyBox});
            this.orderDGVrclickMenu.Name = "orderDGVrclickMenu";
            this.orderDGVrclickMenu.Size = new System.Drawing.Size(165, 79);
            // 
            // orderDGVrclickDelete
            // 
            this.orderDGVrclickDelete.Name = "orderDGVrclickDelete";
            this.orderDGVrclickDelete.Size = new System.Drawing.Size(180, 22);
            this.orderDGVrclickDelete.Text = "Delete";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // orderDGVrclickChangeQty
            // 
            this.orderDGVrclickChangeQty.Name = "orderDGVrclickChangeQty";
            this.orderDGVrclickChangeQty.Size = new System.Drawing.Size(180, 22);
            this.orderDGVrclickChangeQty.Text = "Change Quantity";
            // 
            // orderDGVrclickQtyBox
            // 
            this.orderDGVrclickQtyBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.orderDGVrclickQtyBox.Name = "orderDGVrclickQtyBox";
            this.orderDGVrclickQtyBox.Size = new System.Drawing.Size(100, 23);
            // 
            // OrderBuilder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.DiscountPopup);
            this.Controls.Add(this.ClearBtn);
            this.Controls.Add(this.DiscountBtn);
            this.Controls.Add(this.CheckoutBtn);
            this.Controls.Add(this.itemsDGV);
            this.Controls.Add(this.orderDGV);
            this.Name = "OrderBuilder";
            this.Size = new System.Drawing.Size(1185, 790);
            ((System.ComponentModel.ISupportInitialize)(this.itemsDGV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderDGV)).EndInit();
            this.DiscountPopup.ContentPanel.ResumeLayout(false);
            this.DiscountPopup.ContentPanel.PerformLayout();
            this.DiscountPopup.ResumeLayout(false);
            this.DiscountPopup.PerformLayout();
            this.DiscountMenu1.ResumeLayout(false);
            this.DiscountMenu1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.contextMenuStrip1.PerformLayout();
            this.orderDGVrclickMenu.ResumeLayout(false);
            this.orderDGVrclickMenu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView itemsDGV;
        private System.Windows.Forms.DataGridView orderDGV;
        private System.Windows.Forms.Button CheckoutBtn;
        private System.Windows.Forms.Button DiscountBtn;
        private System.Windows.Forms.Button ClearBtn;
        private System.Windows.Forms.ToolStripContainer DiscountPopup;
        private System.Windows.Forms.ToolStrip DiscountMenu1;
        private System.Windows.Forms.ToolStripButton DiscountConfirm;
        private System.Windows.Forms.ToolStripComboBox DiscountAmount;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
        private System.Windows.Forms.ContextMenuStrip orderDGVrclickMenu;
        private System.Windows.Forms.ToolStripMenuItem orderDGVrclickDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem orderDGVrclickChangeQty;
        private System.Windows.Forms.ToolStripTextBox orderDGVrclickQtyBox;
    }
}
