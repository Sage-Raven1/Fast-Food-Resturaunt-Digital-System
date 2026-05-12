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
    public partial class Checkout: Form
    {
        public Checkout()
        {
            InitializeComponent();
        }

        public void ShowScreen(UserControl newScreen)
        {
            foreach (Control ctrl in payPnl.Controls)
            {
                ctrl.Dispose();
            }
            payPnl.Controls.Clear();
            newScreen.Dock = DockStyle.Fill;
            payPnl.Controls.Add(newScreen);
        }

        private void Checkout_Load(object sender, EventArgs e)
        {
            ShowScreen(new OrderPreview());
        }
    }
}
