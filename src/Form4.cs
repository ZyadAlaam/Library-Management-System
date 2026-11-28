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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = textBox1.Text;
                int id = int.Parse(textBox2.Text);
                string department = textBox3.Text;
                string email = textBox4.Text;
                int phone = int.Parse(textBox5.Text);
                this.Hide();
                this.Hide();
                Form1 l = new Form1();
                l.Show();
                MessageBox.Show("Student Added Successfully!");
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

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
