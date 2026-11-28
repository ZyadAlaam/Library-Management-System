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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void addBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 b = new Form2();
            b.Show();
            this.Hide();
        }

        private void addLibrariansToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 l = new Form3();
            l.Show();
            this.Hide();
        }

        private void addStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 s = new Form4();
            s.Show();
            this.Hide();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void booksIssuedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 i = new Form5();
            i.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void viewStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 z = new Form7();
            z.Show();
            this.Hide();
        }

        private void viewBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form8 f = new Form8();
            f.Show();
            this.Hide();
        }

        private void viewLibrariansToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 m = new Form6();
            m.Show();
            this.Hide();

        }

        private void employeesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void viewLibrariansToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form6 m = new Form6();
            m.Show();
            this.Hide();

        }

        private void addLibrariansToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Form3 l = new Form3();
            l.Show();
            this.Hide();
        }

        private void volunteersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form9 z = new Form9();
            z.Show();
            this.Hide();
        }
    }
}
