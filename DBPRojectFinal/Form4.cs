using Oracle.ManagedDataAccess.Client;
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
    public partial class Form4 : Form
    {

        OracleConnection con;
        private Form2 form2;
        private Form1 form1;
        public Form4(Form1 formClear)
        {

            InitializeComponent();
            form1 = formClear;
            
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";
            con = new OracleConnection(conStr);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text;
            string pass = textBox2.Text;
            if ( user == "sys" && pass == "sys")
            {
                form2 = new Form2();
                this.Hide();
                form1.Hide();
                form2.Show();
            }
            else
            {
                MessageBox.Show("Credentials incorrect", "LOGIN FAILED", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
