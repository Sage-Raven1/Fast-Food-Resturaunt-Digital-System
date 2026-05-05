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
    public partial class Form1 : Form
    {
        private void ShowScreen(UserControl newScreen)
        {
            foreach (Control ctrl in contentPnl.Controls)
            {
                ctrl.Dispose();
            }
            contentPnl.Controls.Clear();
            newScreen.Dock = DockStyle.Fill;
            contentPnl.Controls.Add(newScreen);
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ShowScreen(new Home());
        }

        private void pnlNav_Paint(object sender, PaintEventArgs e)
        {

        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            ShowScreen(new Home());
        }

        private void posBtn_Click(object sender, EventArgs e)
        {
            ShowScreen(new POS());
        }

        private void trsnBtn_Click(object sender, EventArgs e)
        {

        }

        private void anlyBtn_Click(object sender, EventArgs e)
        {

        }

        private void invBtn_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void SettingsBtn_Click(object sender, EventArgs e)
        {

        }

        private void NotifsBtn_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
