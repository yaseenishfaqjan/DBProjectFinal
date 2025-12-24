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
    public partial class Form23 : Form
    {
        OracleConnection con;
        public Form23()
        {
            InitializeComponent();
        }

        private void Form23_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";
            con = new OracleConnection(conStr);
            LoadCandidateVoteCounts();
        }

        private void LoadCandidateVoteCounts()
        {
            try
            {
                // Get the data
                DataTable dt = GetCandidateVoteCounts();

                // Bind the data to the DataGridView
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public DataTable GetCandidateVoteCounts()
        {
            DataTable dt = new DataTable();
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";

            using (OracleConnection connection = new OracleConnection(conStr))
            {
                connection.Open();
                using (OracleCommand cmd = new OracleCommand("SELECT * FROM candidate_vote_counts", connection))
                {
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

    }
}
