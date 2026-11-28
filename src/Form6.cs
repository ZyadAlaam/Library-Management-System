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
    public partial class Form6 : Form
    {
        Librarians l1 = new Librarians("Librarian 1", 2001, 0, (float)6.6);
        Librarians l2 = new Librarians("Librarian 2", 2002, 0, (float)5);
        Librarians l3 = new Librarians("Librarian 3", 2003, 0, (float)3.4);
        public Form6()
        {
            InitializeComponent();
            l1.GetSalary();
            label1.Text = l1.ToString();
            l2.GetSalary();
            label2.Text = l2.ToString();
            l3.GetSalary();
            label3.Text = l3.ToString();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 i = new Form1();
            i.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }
    }
}
