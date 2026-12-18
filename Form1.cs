using System.Globalization;
using System.Text.RegularExpressions;

namespace WinFormCalculator
{
    public partial class Form1 : Form
    {
        private double MEM = 0;

        public Form1()
        {
            InitializeComponent();
            button11.Text = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
        }

        private void Calculate()
        {
            double result = 0;
            if (Result_lable.Text != "")
            {
                result = Convert.ToDouble(Result_lable.Text);
            }
            double input = Convert.ToDouble(Input_label.Text);

            if (OP_label.Text == "/" && input == 0)
            {
                MessageBox.Show("Нельзя делить на 0", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            result = (OP_label.Text) switch
            {
                "+" => result + input,
                "-" => result - input,
                "*" => result * input,
                "/" => result / input,
            };

            Result_lable.Text = result.ToString();
            Input_label.Text = "0";
        }

        private void Number_Button(dynamic sender, EventArgs e)
        {
            if (Input_label.Text == "0")
            {
                Input_label.Text = sender.Text;
            }
            else
            {
                Input_label.Text += sender.Text;
            }
        }

        private void OP_Button(dynamic sender, EventArgs e)
        {
            OP_label.Text = sender.Text;

            if (Result_lable.Text != "")
            {
                Calculate();
            }
            else
            {
                Result_lable.Text = Input_label.Text;
                Input_label.Text = "0";
            }
        }

        private void EQ_Button(object sender, EventArgs e)
        {
            Calculate();
        }

        private void DOT_Button(object sender, EventArgs e)
        {
            if (!Input_label.Text.Contains(button11.Text))
            {
                Input_label.Text += button11.Text;
            }
        }

        private void SWITCH_Button(object sender, EventArgs e)
        {
            if (Input_label.Text != "0")
            {
                double input_number = Convert.ToDouble(Input_label.Text);
                Input_label.Text = (input_number * -1).ToString();
            }
        }

        private void DELETE_Button(object sender, EventArgs e)
        {
            if (Input_label.Text.Length == 1)
            {
                Input_label.Text = "0";
            }
            else if (Input_label.Text != "0")
            {
                Input_label.Text = Input_label.Text[..^1];
            }
        }

        private void CLEAR_Button(object sender, EventArgs e)
        {
            Result_lable.Text = "";
            Input_label.Text = "0";
        }

        private void MEM_CLEAR_Button(object sender, EventArgs e)
        {
            MEM = 0;
        }

        private void MEM_SET_Button(object sender, EventArgs e)
        {
            MEM = Convert.ToDouble(Input_label.Text);
        }

        private void MEM_READ_Button(object sender, EventArgs e)
        {
            Input_label.Text = MEM.ToString();
        }

        private void MEM_ADD_Button(object sender, EventArgs e)
        {
            MEM += Convert.ToDouble(Input_label.Text);
        }

        private void MEM_SUBTRACT_Button(object sender, EventArgs e)
        {
            MEM -= Convert.ToDouble(Input_label.Text);
        }

        private void FUNC_Button(object sender, EventArgs e)
        {

        }

        private void Pi_Button(object sender, EventArgs e)
        {
            Input_label.Text = "3.1415";
        }

        private void POWER_Button(object sender, EventArgs e)
        {

        }

        // Синхронизация 2 вкладок
        private void Change_lable(object sender, EventArgs e)
        {
            Result_label_2.Text = Result_lable.Text;
            Input_label_2.Text = Input_label.Text;
            OP_label_2.Text = OP_label.Text;
        }
    }
}