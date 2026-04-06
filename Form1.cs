using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        TextBox display;
        double num1 = 0;
        string operation = "";

        public Form1()
        {
            this.Text = "Calculator";
            this.Size = new Size(320, 450);
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Display
            display = new TextBox();
            display.ReadOnly = true;
            display.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            display.ForeColor = Color.White;
            display.BackColor = Color.Black;
            display.BorderStyle = BorderStyle.None;
            display.TextAlign = HorizontalAlignment.Right;
            display.Width = 260;
            display.Location = new Point(20, 20);
            display.Text = "0";
            this.Controls.Add(display);

            // Buttons
            string[] buttons = {
                "C","/","*","-",
                "7","8","9","+",
                "4","5","6","=",
                "1","2","3","0"
            };

            int x = 20, y = 80;

            foreach (var text in buttons)
            {
                Button btn = new Button();
                btn.Text = text;
                btn.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                btn.Size = new Size(60, 50);
                btn.Location = new Point(x, y);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                // Color styling
                if ("+-*/=".Contains(text))
                    btn.BackColor = Color.Orange;
                else if (text == "C")
                    btn.BackColor = Color.Red;
                else
                    btn.BackColor = Color.Gray;

                btn.ForeColor = Color.White;

                btn.Click += Button_Click;
                this.Controls.Add(btn);

                x += 65;
                if (x > 250)
                {
                    x = 20;
                    y += 60;
                }
            }
        }

        private void Button_Click(object? sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (display.Text == "0" && btn.Text != "C")
                display.Text = "";

            if (btn.Text == "C")
            {
                display.Text = "0";
                num1 = 0;
                operation = "";
            }
            else if (btn.Text == "=")
            {
                double num2 = Convert.ToDouble(display.Text);

                switch (operation)
                {
                    case "+": display.Text = (num1 + num2).ToString(); break;
                    case "-": display.Text = (num1 - num2).ToString(); break;
                    case "*": display.Text = (num1 * num2).ToString(); break;
                    case "/":
                        display.Text = num2 != 0 ? (num1 / num2).ToString() : "Error";
                        break;
                }
            }
            else if ("+-*/".Contains(btn.Text))
            {
                num1 = Convert.ToDouble(display.Text);
                operation = btn.Text;
                display.Text = "0";
            }
            else
            {
                display.Text += btn.Text;
            }
        }
    }
}