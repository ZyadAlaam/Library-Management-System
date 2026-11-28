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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = textBox1.Text;
                long lib = long.Parse(textBox2.Text);
                float workhours = float.Parse(textBox3.Text);
                float salary = float.Parse(textBox4.Text);
                double Phone = double.Parse(textBox5.Text);
                this.Hide();
                Form1 l = new Form1();
                l.Show();
                MessageBox.Show("Librarian Added Successfully!");
            }
            catch
            {
                MessageBox.Show("Check your inputs and make sure you have filled all the text boxes");
            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 M = new Form1();
            M.Show();
           
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
