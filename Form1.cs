using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormPizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            double summaOrder = 0;

            if (radioButtonPurplePizza.Checked)
            {
                summaOrder += 300;
            }
            if (radioButtonRemnantPizza.Checked)
            {
                summaOrder += 1983;
            }
            if (radioButtonAllegory.Checked)
            {
                summaOrder += 1987;
            }
            if (radioButtonNPizza.Checked)
            {
                summaOrder += 451;
            }


            if (radioButtonSmall.Checked)
            {
                summaOrder *= 1;
            }
            if (radioButtonMiddle.Checked)
            {
                summaOrder *= 1.25;
            }
            if (radioButtonBig.Checked)
            {
                summaOrder *= 1.75;
            }
            if (radioButtonHuge.Checked)
            {
                summaOrder *= 2;
            }


            if (checkBoxFrontalLobe.Checked)
            {
                summaOrder += 300;
            }
            if (checkBoxFriedNails.Checked)
            {
                summaOrder += 15;
            }
            if (checkBoxCockroaches.Checked)
            {
                summaOrder += 67;
            }
            if (checkBoxKIDS.Checked)
            {
                summaOrder += 4;
            }

            if (textBoxDiscount.Text == "GOLDEN1983")
            {
                summaOrder *= 1 - 0.2;
            }

            if (textBoxDiscount.Text != "" && textBoxDiscount.Text != "GOLDEN1983")
            {
                MessageBox.Show("Такого промокода не существует", "Ошибка", MessageBoxButtons.OK);
            }

            labelPrice.Text = summaOrder.ToString();
        }
    }
}
