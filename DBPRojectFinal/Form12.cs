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
    public partial class Form12 : Form
    {
        OracleConnection con;

        // Connection string defined once for reuse
        string dbConnectionString = @"DATA SOURCE = localhost:1521/xe; USER ID = TAHIR; PASSWORD = abc";

        public Form12()
        {
            InitializeComponent();
            comboBox1.Enabled = false;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // --- FORM LOAD: Loads CANDIDATES (Not Constituencies) ---
        private void Form12_Load(object sender, EventArgs e)
        {
            con = new OracleConnection(dbConnectionString);
            try
            {
                con.Open();

                // FIX 1: Load CANDIDATES, not Constituencies
                // This ensures comboBox1.SelectedValue returns a valid Candidate ID (C_ID)
                string query = "SELECT C_ID, C_NAME FROM candidates";

                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "C_NAME"; // Show Candidate Name
                comboBox1.ValueMember = "C_ID";     // Store Candidate ID
                comboBox1.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading candidates: " + ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open) con.Close();
            }
        }

        // --- SUBMIT BUTTON: Casts Vote THEN Shows Results ---
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate Inputs
                if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox4.Text))
                {
                    MessageBox.Show("Please enter both Voter ID and Polling Station ID.");
                    return;
                }

                int voterId = Convert.ToInt32(textBox1.Text);
                int polId = Convert.ToInt32(textBox4.Text);

                // This now gets the correct C_ID because we fixed Form_Load
                int candidateId = Convert.ToInt32(comboBox1.SelectedValue);
                DateTime voteTime = dateTimePicker1.Value;

                // 1. Attempt to Cast Vote FIRST
                bool voteSuccess = CastVote(voterId, candidateId, polId, voteTime);

                // 2. Only if vote was successful, show the results screen
                if (voteSuccess)
                {
                    MessageBox.Show("Vote Cast Successfully!");
                    this.Hide();
                    Form23 f = new Form23();
                    f.ShowDialog();
                    this.Close(); // Optional: Close this form after results
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for Voter ID and Polling Station ID.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected Error: " + ex.Message);
            }
        }

        // --- DATABASE METHOD: Calls the Stored Procedure ---
        public bool CastVote(int voterId, int candidateId, int polId, DateTime voteTime)
        {
            using (OracleConnection connection = new OracleConnection(dbConnectionString))
            {
                try
                {
                    connection.Open();
                    using (OracleCommand cmd = new OracleCommand("cast_vote", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // FIX 2: BindByName = true
                        // This prevents Oracle from mixing up parameters if they aren't in perfect order
                        cmd.BindByName = true;

                        // Add Parameters
                        cmd.Parameters.Add("p_voter_id", OracleDbType.Int32).Value = voterId;
                        cmd.Parameters.Add("p_candidate_id", OracleDbType.Int32).Value = candidateId;
                        cmd.Parameters.Add("p_pol_id", OracleDbType.Int32).Value = polId;
                        cmd.Parameters.Add("p_vote_time", OracleDbType.TimeStamp).Value = voteTime;

                        cmd.ExecuteNonQuery();
                        return true; // Success
                    }
                }
                catch (OracleException ex)
                {
                    // Catch Specific Database Errors
                    if (ex.Number == 2291) // Integrity Constraint Violated (Foreign Key)
                    {
                        MessageBox.Show("Failed: One of the IDs provided does not exist.\n\n" +
                                        "- Check if Voter ID exists in Voters table.\n" +
                                        "- Check if Polling Station ID exists in PollingStation table.");
                    }
                    else if (ex.Number == 20001) // Custom trigger error (if you added one for duplicate votes)
                    {
                        MessageBox.Show("This voter has already voted!");
                    }
                    else
                    {
                        MessageBox.Show("Database Error: " + ex.Message);
                    }
                    return false; // Failed
                }
            }
        }

        // --- NAVIGATION: Back Button ---
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        // Unused events can be kept empty or removed
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}