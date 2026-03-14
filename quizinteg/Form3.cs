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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text.ToLower();

            if (message.Contains("hello"))
            {
                lblResult.Text = "The message contains 'hello'.";
            }
            else
            {
                lblResult.Text = "The message does NOT contain 'hello'.";
            }
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Show();
            this.Hide();
        }
    }
}
