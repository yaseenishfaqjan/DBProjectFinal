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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e) //delete
        {
            Form15 form15 = new Form15();
            this.Hide();
            form15.ShowDialog();
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e) //FAKE
        {

        }

        private void button2_Click(object sender, EventArgs e) //display
        {
            this.Hide();
            Form21 f = new Form21();
            f.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e) //isnert
        {
            Form10 form10 = new Form10();
            this.Hide();
            form10.ShowDialog();
            this.Show();

        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }
    }
}
