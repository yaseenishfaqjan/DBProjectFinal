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
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form13 form13 = new Form13();
            this.Hide();
            form13.ShowDialog();
            this.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form20 f = new Form20();
            f.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form18 form18 = new Form18();
            this.Hide();
            form18.ShowDialog();
            this.Show();
        }

        private void Form9_Load(object sender, EventArgs e)
        {

        }
    }
}
