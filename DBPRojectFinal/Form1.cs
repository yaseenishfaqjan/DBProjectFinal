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
   
    public partial class Form1 : Form
    {

        OracleConnection con;
        private Form4 form4;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD =abc";
            con = new OracleConnection(conStr);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM voters WHERE CNIC = :CNIC AND v_id = :v_id";
                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add(":CNIC", OracleDbType.Varchar2).Value = textBox1.Text; // Assuming there's a TextBox named "cnicTextBox" for entering CNIC
                cmd.Parameters.Add(":v_id", OracleDbType.Varchar2).Value = textBox2.Text; // Assuming there's a TextBox named "passwordTextBox" for entering passwords

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count > 0)
                {
                    MessageBox.Show("CNIC and password matched!");
                    Form24 f = new Form24(); //create new stuff
                    f.Show();
                }
                else
                {
                    MessageBox.Show("CNIC and password do not match!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.ShowDialog();
        }


        private void button3_Click_1(object sender, EventArgs e)
        {
            form4 = new Form4(this);
            form4.ShowDialog();
            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

            Form25 form25 = new Form25();
            this.Hide();
            form25.ShowDialog();
        }
    }
}
