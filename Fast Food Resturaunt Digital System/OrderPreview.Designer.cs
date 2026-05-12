namespace Fast_Food_Resturaunt_Digital_System
{
    partial class OrderPreview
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
            this.cashBtn = new System.Windows.Forms.Button();
            this.cardBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cashBtn
            // 
            this.cashBtn.Location = new System.Drawing.Point(478, 682);
            this.cashBtn.Name = "cashBtn";
            this.cashBtn.Size = new System.Drawing.Size(75, 23);
            this.cashBtn.TabIndex = 0;
            this.cashBtn.Text = "button1";
            this.cashBtn.UseVisualStyleBackColor = true;
            this.cashBtn.Click += new System.EventHandler(this.cashBtn_Click);
            // 
            // cardBtn
            // 
            this.cardBtn.Location = new System.Drawing.Point(346, 682);
            this.cardBtn.Name = "cardBtn";
            this.cardBtn.Size = new System.Drawing.Size(75, 23);
            this.cardBtn.TabIndex = 1;
            this.cardBtn.Text = "button2";
            this.cardBtn.UseVisualStyleBackColor = true;
            this.cardBtn.Click += new System.EventHandler(this.cardBtn_Click);
            // 
            // OrderPreview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cardBtn);
            this.Controls.Add(this.cashBtn);
            this.Name = "OrderPreview";
            this.Size = new System.Drawing.Size(904, 790);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button cashBtn;
        private System.Windows.Forms.Button cardBtn;
    }
}
