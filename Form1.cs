using System;
using System.Windows.Forms;

namespace CalculatorI
{
    public partial class Form1 : Form
    {
        // Calculator state
        private double firstNumber;
        private double secondNumber;
        private string operation;

        public Form1()
        {
            InitializeComponent();
            label2.Text = "Result:";

            // Window settings requested — kept in Form1.cs (best practice)
            this.Text = "Calculator";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        // ADD (+)
        private void button1_Click(object sender, EventArgs e)
        {
            if (ReadFirstNumber())
                operation = "+";
        }

        // MULTIPLY (×)
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (ReadFirstNumber())
                operation = "*";
        }

        // SUBTRACT (-)
        private void btnSubtraction_Click(object sender, EventArgs e)
        {
            if (ReadFirstNumber())
                operation = "-";
        }

        // DIVIDE (÷)
        private void btnDivision_Click(object sender, EventArgs e)
        {
            if (ReadFirstNumber())
                operation = "/";
        }

        // EQUALS (=)
        private void btnTotal_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(textBox2.Text, out secondNumber))
            {
                MessageBox.Show("Please enter a valid second number.");
                return;
            }

            double result = 0;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;

                case "-":
                    result = firstNumber - secondNumber;
                    break;

                case "*":
                    result = firstNumber * secondNumber;
                    break;

                case "/":
                    if (secondNumber == 0)
                    {
                        MessageBox.Show("Cannot divide by zero.");
                        return;
                    }
                    result = firstNumber / secondNumber;
                    break;

                default:
                    MessageBox.Show("Please select an operation first.");
                    return;
            }

            label2.Text = "Result: " + result.ToString();
        }

        // HELPER METHOD
        private bool ReadFirstNumber()
        {
            if (!double.TryParse(textBox1.Text, out firstNumber))
            {
                MessageBox.Show("Please enter a valid first number.");
                return false;
            }

            return true;
        }
    }
}
