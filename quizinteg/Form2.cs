using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace quizinteg
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private void btnShow_Click(object sender, EventArgs e)
        {
          listBox1.Items.Clear();
            char[,] letters =
            {

                { 'A','B','C' },
                { 'D','E','F' }
            };
            for (int i = 0; i < 2; i++)
            {
              for (int j = 0; j < 3; j++)
                {
                listBox1.Items.Add(letters[i, j]);
            }
          }
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.Show();
            this.Hide();
        }
    }
}
