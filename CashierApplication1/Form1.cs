using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashierApplication1
{
    public partial class Form1 : Form
    {
        private ItemNamespace.DiscountedItem currentItem;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCompute_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItem.Text))
            {
                MessageBox.Show("Please enter an item name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtPrice.Text, out double price) || price <= 0)
            {
                MessageBox.Show("Please enter a valid positive number for the Price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (!double.TryParse(txtDiscount.Text, out double discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Please enter a valid discount percentage (0 to 100).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid whole number for the Quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentItem = new ItemNamespace.DiscountedItem(txtItem.Text, price, quantity, discount);
            double total = currentItem.getTotalPrice();
            lblTotalAmount.Text = total.ToString("F2");
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {

            if (currentItem == null)
            {
                MessageBox.Show("Please compute the total amount first before submitting payment.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (!double.TryParse(txtPayment.Text, out double payment))
            {
                MessageBox.Show("Please enter a valid payment amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (payment < currentItem.getTotalPrice())
            {
                MessageBox.Show("Insufficient payment. The payment must be greater than or equal to the total amount.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentItem.setPayment(payment);
            double change = currentItem.getChange();
            lblChange.Text = change.ToString("F2");

        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtItem.Clear();
            txtPrice.Clear();
            txtDiscount.Clear();
            txtQuantity.Clear();
            txtPayment.Clear();
            lblTotalAmount.Text = "";
            lblChange.Text = "";
            currentItem = null;

        }

        private void lblTotalAmount_Click(object sender, EventArgs e)
        {

        }
    }
}

namespace ItemNamespace
{
    public abstract class Item
    {
        protected string item_name;
        protected double item_price;
        protected int item_quantity;
        private double total_price;

        public Item(string name, double price, int quantity)
        {
            this.item_name = name;
            this.item_price = price;
            this.item_quantity = quantity;
        }

        public abstract double getTotalPrice();
        public abstract void setPayment(double amount);
    }

    public class DiscountedItem : Item
    {
        private double item_discount;
        private double discounted_price;
        private double payment_amount;
        private double change;

        public DiscountedItem(string name, double price, int quantity, double discount)
            : base(name, price, quantity)
        {
            this.item_discount = discount;
        }

        public override double getTotalPrice()
        {
            double discount_value = item_discount * 0.01;
            discounted_price = item_price - (item_price * discount_value);
            return discounted_price * item_quantity;
        }

        public override void setPayment(double amount)
        {
            this.payment_amount = amount;
        }

        public double getChange()
        {
            change = payment_amount - getTotalPrice();
            return change;
        }
    }
}