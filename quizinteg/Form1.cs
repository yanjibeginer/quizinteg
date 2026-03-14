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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            string[] classmates = { "Nick", "JB", "Jofred", "Aeirouz", "Chylou", "Lamar" };

            foreach (string name in classmates)
            {
                listBox1.Items.Add(name);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Show();
            this.Hide();
        }
    }
}
