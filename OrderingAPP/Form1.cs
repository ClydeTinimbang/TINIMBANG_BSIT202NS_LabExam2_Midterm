using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrderingAPP
{
    public partial class Form1 : Form
    {
        private Price_Item_Value item = new Price_Item_Value();
        private double total = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void UncheckOtherBoxes(System.Windows.Forms.CheckBox source)
        {
            // Optional: ensure only one selection at a time
            foreach (var cb in new[] { checkBoxPizza, checkBoxBurger, checkBoxFries, checkBoxDrink })
            {
                if (cb != source)
                    cb.Checked = false;
            }
        }

        private void checkBoxPizza_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxPizza.Checked)
            {
                priceTxtbox.Text = "500.99";
                item.SetPriceItem(checkBoxPizza.Text, priceTxtbox.Text);
                UncheckOtherBoxes(checkBoxPizza);
            }
            else
            {
                if (!checkBoxBurger.Checked && !checkBoxFries.Checked && !checkBoxDrink.Checked)
                    priceTxtbox.Clear();
            }
        }

        private void checkBoxBurger_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxBurger.Checked)
            {
                priceTxtbox.Text = "250.50";
                item.SetPriceItem(checkBoxBurger.Text, priceTxtbox.Text);
                UncheckOtherBoxes(checkBoxBurger);
            }
            else
            {
                if (!checkBoxPizza.Checked && !checkBoxFries.Checked && !checkBoxDrink.Checked)
                    priceTxtbox.Clear();
            }
        }

        private void checkBoxFries_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxFries.Checked)
            {
                priceTxtbox.Text = "120.75";
                item.SetPriceItem(checkBoxFries.Text, priceTxtbox.Text);
                UncheckOtherBoxes(checkBoxFries);
            }
            else
            {
                if (!checkBoxPizza.Checked && !checkBoxBurger.Checked && !checkBoxDrink.Checked)
                    priceTxtbox.Clear();
            }
        }

        private void checkBoxDrink_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxDrink.Checked)
            {
                priceTxtbox.Text = "60.00";
                item.SetPriceItem(checkBoxDrink.Text, priceTxtbox.Text);
                UncheckOtherBoxes(checkBoxDrink);
            }
            else
            {
                if (!checkBoxPizza.Checked && !checkBoxBurger.Checked && !checkBoxFries.Checked)
                    priceTxtbox.Clear();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(qtyTxtbox.Text))
            {
                MessageBox.Show("Enter quantity");
                return;
            }

            if (!int.TryParse(qtyTxtbox.Text, out int qty) || qty < 0)
            {
                MessageBox.Show("Enter a valid non-negative integer quantity");
                qtyTxtbox.Focus();
                return;
            }

            double price = item.GetPrice();
            double itemTotal = price * qty;

            total += itemTotal;

            displayListbox.Items.Add(item.GetItemName() + " x" + qty + " = " + itemTotal.ToString("0.00"));

            qtyTxtbox.Text = "0";
            qtyTxtbox.Focus();
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(discountAmountTxtbox.Text, out double discount) || discount < 0)
            {
                MessageBox.Show("Enter a valid non-negative discount amount");
                discountAmountTxtbox.Focus();
                return;
            }

            item.SetDiscount(discountAmountTxtbox.Text);

            double finalAmount = total - discount;

            displayListbox.Items.Add("----------------------");
            displayListbox.Items.Add("Total: " + total.ToString("0.00"));
            displayListbox.Items.Add("Discount: " + discount.ToString("0.00"));
            displayListbox.Items.Add("Final: " + finalAmount.ToString("0.00"));
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            displayListbox.Items.Clear();
            priceTxtbox.Clear();
            qtyTxtbox.Clear();
            discountAmountTxtbox.Text = "0.00";
            total = 0;
        }
    }
}
