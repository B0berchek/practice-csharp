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
                "^" => Math.Pow(result, input),
            };

            Result_lable.Text = Math.Round(result, 14).ToString();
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
            OP_label.Text = sender.Tag;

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
            double input = Convert.ToDouble(Input_label.Text);
            double result = 0;

            Button function = ((Button)sender);

            switch (function.Tag)
            {
                case "power2":
                    result = Math.Pow(input, 2);
                    break;
                case "sin":
                    result = Math.Sin(input * Math.PI / 180);
                    break;
                case "cos":
                    result = Math.Cos(input * Math.PI / 180);
                    break;
                case "tg":
                    double eps = 1e-9;
                    if (Math.Abs(Math.Cos(input * Math.PI / 180)) < eps)
                    {
                        MessageBox.Show($"Нельзя посчитать тангенс от {input} градусов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    result = Math.Tan(input * Math.PI / 180);
                    break;
                case "fact":
                    int n = Convert.ToInt32(Input_label.Text);

                    result = 1;

                    for (int i = 1; i <= n; i++)
                    {
                        result *= i;
                    }

                    if (Double.IsInfinity(result))
                    {
                        MessageBox.Show($"Факториал от {n} не поддерживается", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    break;
                case "ln":
                    if (input == 0)
                    {
                        MessageBox.Show("Нельзя посчитать натуральный логарифм от 0", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    result = Math.Log(input);
                    break;
                case "lg":
                    if (input == 0)
                    {
                        MessageBox.Show("Нельзя посчитать десятичный логарифм от 0", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    result = Math.Log10(input);
                    break;
                case "sqrt":
                    if (input < 0)
                    {
                        MessageBox.Show("Нельзя посчитать корень из отрицательного числа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    result = Math.Sqrt(input);
                    break;
            }

            Result_lable.Text = Math.Round(result, 14).ToString();
            Input_label.Text = "0";
        }

        private void Pi_Button(object sender, EventArgs e)
        {
            Input_label.Text = 3.1415.ToString();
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