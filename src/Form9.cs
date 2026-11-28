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
    public partial class Form9 : Form
    {
        Volunteer v1 = new Volunteer("Demo Student 1", "student1@example.com", "Computer Engineering", 1001, 3, 0, (float)6.6);
        Volunteer v2 = new Volunteer("Demo Student 2", "student2@example.com", "Computer Engineering", 1002, 6, 0, (float)1);
        Volunteer v3 = new Volunteer("Demo Student 3", "student3@example.com", "Computer Engineering", 1003, 9, 0, (float)70);
        public Form9()
        {
            InitializeComponent();
            label1.Text = v1.ToString();
            label2.Text = v2.ToString();
            label3.Text = v3.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 i = new Form1();
            i.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
