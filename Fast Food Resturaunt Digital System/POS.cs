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
    public partial class POS : Form
    {
        public POS()
        {
            InitializeComponent();
        }
        private void POS_Load(object sender, EventArgs e)
        {
            ShowScreen(new OrderBuilder());
        }

        public void ShowScreen(UserControl newScreen)
        {
            foreach (Control ctrl in contentPnl2.Controls)
            {
                ctrl.Dispose();
            }
            contentPnl2.Controls.Clear();
            newScreen.Dock = DockStyle.Fill;
            contentPnl2.Controls.Add(newScreen);
        }
        public void CheckoutClicked(Form newScreen)
        {
            Checkout child = new Checkout {TopLevel = false, TopMost = true};
            child.FormBorderStyle = FormBorderStyle.None;
            contentPnl2.Controls.Clear();
            contentPnl2.Controls.Add(child);
            child.Show();
        }
    }
}
