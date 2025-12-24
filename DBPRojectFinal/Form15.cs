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
    public partial class Form15 : Form
    {
        OracleConnection con;
        public Form15()
        {
            InitializeComponent();
        }

        private void Form15_Load(object sender, EventArgs e)
        {
            con = new OracleConnection("DATA SOURCE=localhost:1521/xe;PASSWORD=abc;USER ID=TAHIR");
            con.Open();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void DeleteRowById(int id)
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";
            con = new OracleConnection(conStr);

            try
            {
                con.Open();
                string deleteQuery = "DELETE FROM candidates WHERE C_ID = :C_ID";
                OracleCommand cmd = new OracleCommand(deleteQuery, con);
                cmd.Parameters.Add(new OracleParameter("C_ID", id));

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Row deleted successfully.");
                    
                }
                else
                {
                    MessageBox.Show("No row found with the specified ID.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(textBox4.Text, out id))
            {
                DeleteRowById(id);
            }
            else
            {
                MessageBox.Show("Please enter a valid ID.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }
    }
}
