using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DBPRojectFinal
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) //insert
        {
            Form11 form11 = new Form11();
            this.Hide();
            form11.ShowDialog();
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e) //display
        {
            this.Hide();
            Form19 f = new Form19();
            f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e) //delete
        {
            Form16 form16 = new Form16();
            this.Hide();
            form16.ShowDialog();
            this.Show();
        }
    }
}
