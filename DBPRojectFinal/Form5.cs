using System;
using System.Data;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace DBPRojectFinal
{
    public partial class Form5 : Form
    {
        OracleConnection con;
        public Form5()
        {
            InitializeComponent();
            LoadConstituencies();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";
            con = new OracleConnection(conStr);
        }

        private void LoadConstituencies()
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";
            con = new OracleConnection(conStr);
            try
            {
                con.Open();

                string query = "SELECT const_id, const_name FROM constituencies";
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "const_name";
                comboBox1.ValueMember = "const_id";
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
            try
            {
                con.Open();

                using (OracleCommand cmd = new OracleCommand("insert_voter", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    cmd.Parameters.Add("p_v_name", OracleDbType.Varchar2).Value = textBox3.Text;
                    cmd.Parameters.Add("p_father_name", OracleDbType.Varchar2).Value = textBox2.Text;
                    cmd.Parameters.Add("p_CNIC", OracleDbType.Varchar2).Value = textBox1.Text;
                    cmd.Parameters.Add("p_const_id", OracleDbType.Int32).Value = Convert.ToInt32(comboBox1.SelectedValue);
                    cmd.Parameters.Add("p_city", OracleDbType.Varchar2).Value = textBox4.Text;
                    cmd.Parameters.Add("p_religion", OracleDbType.Varchar2).Value = textBox8.Text;
                    cmd.Parameters.Add("p_nationality", OracleDbType.Varchar2).Value = textBox6.Text;
                    cmd.Parameters.Add("p_occupation", OracleDbType.Varchar2).Value = textBox7.Text;
                    cmd.Parameters.Add("p_dob", OracleDbType.Date).Value = dateTimePicker1.Value;

                    // Output parameter to get the generated V_id
                    cmd.Parameters.Add("p_v_id", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    // Execute the command
                    cmd.ExecuteNonQuery();

                    // Get the generated V_id
                    int v_id = Convert.ToInt32(cmd.Parameters["p_v_id"].Value.ToString());

                    // Display the V_id as a notification
                    MessageBox.Show("Voter Account Created successfully.\n Voter ID: " + v_id);
                    Hide();
                    Form24 f = new Form24();
                    f.ShowDialog();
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

        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void textBox9_TextChanged(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
    }
}
