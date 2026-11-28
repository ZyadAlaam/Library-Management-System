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
    public partial class Form7 : Form
    {
        Student s1 = new Student("Demo Student 1", "student1@example.com", "Computer Engineering", 1001, 9, 0);
        Student s2 = new Student("Demo Student 2", "student2@example.com", "Computer Engineering", 1002, 3, 0);
        Student s3 = new Student("Demo Student 3", "student3@example.com", "Computer Engineering", 1003, 7, 0);
        public Form7()
        {
            InitializeComponent();
            label1.Text = s1.ToString();
            label2.Text = s2.ToString();
            label3.Text = s3.ToString();
        }

        private void Form7_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 i = new Form1();
            i.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
