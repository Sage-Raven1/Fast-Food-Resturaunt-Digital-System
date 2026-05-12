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
    public partial class OrderBuilder : UserControl
    {
        public OrderBuilder()
        {
            InitializeComponent();
        }

        private void CheckoutBtn_Click(object sender, EventArgs e)
        {
            POS MAIN = this.ParentForm as POS;
            if (MAIN != null)
            {
                MAIN.CheckoutClicked(new Checkout());
            }
        }
    }
}
