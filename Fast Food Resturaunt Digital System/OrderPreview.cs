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
    public partial class OrderPreview : UserControl
    {
        public OrderPreview()
        {
            InitializeComponent();
        }

        private void cardBtn_Click(object sender, EventArgs e)
        {
            Checkout MAIN = this.ParentForm as Checkout;
            if (MAIN != null)
            {
                MAIN.ShowScreen(new Cardpay());
            }
        }

        private void cashBtn_Click(object sender, EventArgs e)
        {
            Checkout MAIN = this.ParentForm as Checkout;
            if (MAIN != null)
            {
                MAIN.ShowScreen(new Cashpay());
            }
        }
    }
}
