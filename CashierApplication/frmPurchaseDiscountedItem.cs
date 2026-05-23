using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ItemNamespace;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace CashierApplication
{
    public partial class CashierApplication : Form
    {
        public CashierApplication()
        {
            InitializeComponent();
        }

        private void Discount_Click(object sender, EventArgs e)
        {

        }

        private void CashierApplication_Load(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void btnpasa_Click(object sender, EventArgs e)
        {
            string itemName = txtBagay.Text;

            double price = Convert.ToDouble(txtPresyo.Text);

            int quantity = Convert.ToInt32(txtpiraso.Text);

            double discount = Convert.ToDouble(txtBawas.Text);

            double payment = Convert.ToDouble(txtbayad.Text);

            DiscountedItem item = new DiscountedItem(
                itemName,
                price,
                quantity,
                discount
            );

            item.getTotalPrice();

            item.setPayment(payment);

            lblChange.Text = item.getChange().ToString("0.00");
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

            private void btnCompute_Click(object sender, EventArgs e)
        {
            string itemName = txtBagay.Text;

            double price = Convert.ToDouble(txtPresyo.Text);

            int quantity = Convert.ToInt32(txtpiraso.Text);

            double discount = Convert.ToDouble(txtBawas.Text);

            DiscountedItem item = new DiscountedItem(
                itemName,
                price,
                quantity,
                discount
            );

            lblTotal.Text = item.getTotalPrice().ToString("0.00");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void logoutToolStripMenuItem_Click(object sender,
    EventArgs e)
        {
            frmLoginAccount login =
                new frmLoginAccount();

            login.Show();

            this.Hide();
        }

        private void exitApplicationToolStripMenuItem_Click(object sender,
    EventArgs e)
        {
            Application.Exit();
        }
    }
}
