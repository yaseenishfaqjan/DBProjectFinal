using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace DBPRojectFinal
{
    public partial class Form2 : Form
    {
        OracleConnection con;
            
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) //voters
        {
            Form3 form3 = new Form3();
            this.Hide();
            form3.ShowDialog();
            this.Show();
        
        }

        private void button2_Click(object sender, EventArgs e) //canditat
        {
            Form6 form6 = new Form6();
            this.Hide();
            form6.ShowDialog();
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e) //consti
        {
            Form7 form7 = new Form7();
            this.Hide();
            form7.ShowDialog();
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e) //votes
        {
            Form8 form8 = new Form8();
            this.Hide();
            form8.ShowDialog();
            this.Show();
        }


        private void button5_Click(object sender, EventArgs e) //poll stat
        {
            Form9 form9 = new Form9();
            this.Hide();
            form9.ShowDialog();
            this.Show();
        }

        private void button6_Click(object sender, EventArgs e) //result
        {
            Form23 form23 = new Form23();
            this.Hide();
            form23.ShowDialog();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";
            con = new OracleConnection(conStr);
        }
    }
}
