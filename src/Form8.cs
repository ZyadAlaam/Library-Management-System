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
    public partial class Form8 : Form
    {   Books b1 = new Books("Demo Student 1", "student1@example.com", "comp", 1001, 5, 0, 9780241425442, 9, 12, "The Thursday Murder Club", "Richard Osman");
        Books b2 = new Books("Demo Student 2", "student2@example.com", "comp", 1002, 5, 0, 9780525567141, 15, 12, "The Power of Habit", "Charles Duhigg");
        Books b3 = new Books("Demo Student 3", "student3@example.com", "comp", 1003, 5, 0, 9780062641540, 7, 12, "فن اللامبالاة", "Mark Manson");
        Books b4 = new Books("Demo Student 4", "student4@example.com", "comp", 1004, 5, 0, 9780316010665, 12, 12, "Blink: The Power of Thinking Without Thinking", "Malcolm Gladwell");
        public Form8()
        {
            InitializeComponent();
            label1.Text = b1.ToString();
            label2.Text = b2.ToString();
            label3.Text = b3.ToString();
            label5.Text = b4.ToString();

        }

        private void Form8_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 i = new Form1();
            i.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
    }
}
