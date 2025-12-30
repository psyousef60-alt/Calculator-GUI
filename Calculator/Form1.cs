using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        private double firstNumber = 0;
        private double secondNumber = 0;
        private string operation = "";
        private bool operationPressed = false;

        public Form1()
        {
            InitializeComponent();
        }

        // Hover Effects للأزرار الرقمية
        private void button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(70, 70, 70);
        }

        private void button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(50, 50, 50);
        }

        // Hover Effects لأزرار العمليات
        private void operator_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(0, 180, 0);
        }

        private void operator_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(0, 150, 0);
        }

        // Hover Effect لزرار يساوي
        private void equal_MouseEnter(object sender, EventArgs e)
        {
            btnEqual.BackColor = Color.FromArgb(255, 160, 20);
        }

        private void equal_MouseLeave(object sender, EventArgs e)
        {
            btnEqual.BackColor = Color.FromArgb(255, 140, 0);
        }

        // Hover Effect لأزرار المسح
        private void clear_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(240, 70, 70);
        }

        private void clear_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(220, 50, 50);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "1";
            else
                txtBox.Text = txtBox.Text + "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "2";
            else
                txtBox.Text = txtBox.Text + "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "3";
            else
                txtBox.Text = txtBox.Text + "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "4";
            else
                txtBox.Text = txtBox.Text + "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "5";
            else
                txtBox.Text = txtBox.Text + "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "6";
            else
                txtBox.Text = txtBox.Text + "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "7";
            else
                txtBox.Text = txtBox.Text + "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "8";
            else
                txtBox.Text = txtBox.Text + "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "9";
            else
                txtBox.Text = txtBox.Text + "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "";
                operationPressed = false;
            }
            if (txtBox.Text == "0" || txtBox.Text == "Error")
                txtBox.Text = "0";
            else
                txtBox.Text = txtBox.Text + "0";
        }

        private void btnPoint_Click(object sender, EventArgs e)
        {
            if (operationPressed)
            {
                txtBox.Text = "0";
                operationPressed = false;
            }

            if (txtBox.Text == "Error")
                txtBox.Text = "0.";
            else if (!txtBox.Text.Contains("."))
            {
                txtBox.Text = txtBox.Text + ".";
            }
        }

        private void btnSum_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBox.Text) && txtBox.Text != "Error")
                {
                    firstNumber = Convert.ToDouble(txtBox.Text);
                    operation = "+";
                    operationPressed = true;
                }
            }
            catch
            {
                txtBox.Text = "Error";
            }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBox.Text) && txtBox.Text != "Error")
                {
                    firstNumber = Convert.ToDouble(txtBox.Text);
                    operation = "-";
                    operationPressed = true;
                }
            }
            catch
            {
                txtBox.Text = "Error";
            }
        }

        private void btnMult_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBox.Text) && txtBox.Text != "Error")
                {
                    firstNumber = Convert.ToDouble(txtBox.Text);
                    operation = "*";
                    operationPressed = true;
                }
            }
            catch
            {
                txtBox.Text = "Error";
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBox.Text) && txtBox.Text != "Error")
                {
                    firstNumber = Convert.ToDouble(txtBox.Text);
                    operation = "÷";
                    operationPressed = true;
                }
            }
            catch
            {
                txtBox.Text = "Error";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBox.Text = "0";
            firstNumber = 0;
            secondNumber = 0;
            operation = "";
            operationPressed = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtBox.Text.Length > 0 && txtBox.Text != "Error")
            {
                txtBox.Text = txtBox.Text.Remove(txtBox.Text.Length - 1);
                if (txtBox.Text.Length == 0)
                    txtBox.Text = "0";
            }
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtBox.Text) && !string.IsNullOrEmpty(operation) && txtBox.Text != "Error")
                {
                    secondNumber = Convert.ToDouble(txtBox.Text);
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
                        case "÷":
                            if (secondNumber == 0)
                            {
                                txtBox.Text = "Error";
                                firstNumber = 0;
                                secondNumber = 0;
                                operation = "";
                                return;
                            }
                            result = firstNumber / secondNumber;
                            break;
                    }

                    txtBox.Text = result.ToString();
                    firstNumber = result;
                    operation = "";
                    operationPressed = true;
                }
            }
            catch
            {
                txtBox.Text = "Error";
                firstNumber = 0;
                secondNumber = 0;
                operation = "";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}