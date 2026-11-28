using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LIBRARYFinalll
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string BookName = textBox1.Text;
                string Author = textBox2.Text;
                double ISBN = double.Parse(textBox3.Text);
                int Quantity = int.Parse(textBox4.Text);
                this.Hide();
                Form1 l = new Form1();
                l.Show();
                MessageBox.Show("Book Added Successfully!");
            }
            catch
            {
                MessageBox.Show("Check your inputs and make sure you have filled all the text boxes");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 M = new Form1();
            M.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
