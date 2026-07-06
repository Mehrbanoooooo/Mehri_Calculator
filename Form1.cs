using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mehri_Calculator
{
    public partial class Form1 : Form
    {
        Double Number1 = 0;
        Double Number2 = 0;
        string Operation = "";

        public Form1()
        {
            InitializeComponent();


            foreach (Control item in tableLayoutPanel1.Controls)
            {
                if (item is Button)
                {
                    Button btn = (Button)item;

                    if (btn.Tag.ToString() == "Number")
                    {
                      btn.Click += ReadByClick;
                    }
                    else if (btn.Tag.ToString() == "Operation")
                            {
                                btn.Click += OperationClick;
                            }
                    else if (btn.Tag.ToString() == "Equal")
                            {
                                btn.Click += EqualClick;
                    }
                    else if (btn.Tag.ToString() == "Clear")
                    {
                        btn.Click += ClearClick;
                    }


                }

            }
            

        }
        public void ReadByClick(Object Sender, EventArgs e)
        {
            Button btn = (Button)Sender;
            textBox1.Text += btn.Text;

        }

        public void OperationClick(Object Sender, EventArgs e)
        {
            Number1=Convert.ToDouble(textBox1.Text);
            
            Button btn = (Button)Sender;
            Operation = btn.Text;
            textBox1.Text = "";

        }

        public void EqualClick(Object Sender, EventArgs e)
        {
            Number2 = Convert.ToDouble(textBox1.Text);

            switch (Operation)
            {
                case "+":
                    textBox1.Text = (Number1 + Number2).ToString();
                    break;

                case "-":
                    textBox1.Text = (Number1 - Number2).ToString();
                    break;

                case "*":
                    textBox1.Text = (Number1 * Number2).ToString();
                    break;

                case "/":
                    if (Number2 == 0)
                    {
                        MessageBox.Show("Errrrrrrrrrrrrrrrror");
                        return;
                    }
                    textBox1.Text = (Number1 / Number2).ToString();
                    break;
            }

        }

        public void ClearClick(Object Sender, EventArgs e)
        {
            Button btn = (Button)Sender;
            textBox1.Text = "";

            Number1 = 0;
            Number2 = 0;
            Operation = "";

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }

}




