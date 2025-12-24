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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DBPRojectFinal
{
    public partial class Form11 : Form
    {
        OracleConnection con;
        public Form11()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        private void Form11_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";
            con = new OracleConnection(conStr);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = "INSERT INTO constituencies (const_id, const_name, province, district) " +
                               "VALUES (:const_id, :const_name, :province, :district)";
                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add(":const_id", OracleDbType.Int32).Value = int.Parse(textBox1.Text);
                cmd.Parameters.Add(":const_name", OracleDbType.Varchar2).Value = textBox3.Text;
                cmd.Parameters.Add(":province", OracleDbType.Varchar2).Value = textBox2.Text;
                cmd.Parameters.Add(":district", OracleDbType.Varchar2).Value = textBox1.Text;

                int rowsInserted = cmd.ExecuteNonQuery();
                if (rowsInserted > 0)
                {
                    MessageBox.Show("Data inserted successfully!");
                }
                else
                {
                    MessageBox.Show("Failed to insert data!");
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
            Hide();
        }
    }
}
