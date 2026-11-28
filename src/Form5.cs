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
    public partial class Form5 : Form
    {
        BooksIssued b1 = new BooksIssued("Demo Student 1", "student1@example.com", "computer engineering", 1001, 5, 0, 9781101569184, 1, 14, "The Fault in our Stars", "John Green");
        BooksIssued b2 = new BooksIssued("Demo Student 2", "student2@example.com", "Electronics", 1002, 6, 0, 9781406387162, 2, 5, "The Hate U give", "Angie Thomas");
        BooksIssued b3 = new BooksIssued("Demo Student 3", "student3@example.com", "computer engineering", 1003, 4, 0, 9789777861267, 10, 30, "قلقاس بن فرناس", "Amr al badaly");
        public Form5()
        {
            InitializeComponent();
            label2.Text = b1.ToString();
            label3.Text = b2.ToString();
            label4.Text = b3.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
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
    }
}
