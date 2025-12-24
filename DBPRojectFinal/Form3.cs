using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
namespace DBPRojectFinal
{
    public partial class Form3 : Form
    {

        OracleConnection con;
        
        public Form3()
        {
   
            InitializeComponent();         
            
        }

        private void button1_Click(object sender, EventArgs e)//insert
        {
            Form5 form5 = new Form5();
            this.Hide();
            form5.ShowDialog();
            this.Show();
        }


        private void button2_Click(object sender, EventArgs e) //display
        {
            Form22 form22 = new Form22();
            this.Hide();
            form22.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e) //delete
        {
            Form14 form14 = new Form14();
            this.Hide();
            form14.ShowDialog();
            this.Show();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";
            con = new OracleConnection(conStr);
        }

        private void button4_Click(object sender, EventArgs e) //FAKE
        {

        }
    }
}
