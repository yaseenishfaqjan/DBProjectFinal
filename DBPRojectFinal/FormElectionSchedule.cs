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
    public partial class FormElectionSchedule : Form
    {
        OracleConnection con;
        public FormElectionSchedule()
        {
            InitializeComponent();
        }

        private void FormElectionSchedule_Load(object sender, EventArgs e)
        {
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";
            con = new OracleConnection(conStr);
            LoadElectionSchedule();
        }
        private void LoadElectionSchedule()
        {
            try
            {
                DataTable dt = GetElectionSchedule();
                PopulateListView(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public DataTable GetElectionSchedule()
        {
            DataTable dt = new DataTable();
            string conStr = @"DATA SOURCE = localhost:1521/xe; USER ID =TAHIR; PASSWORD=abc";

            using (OracleConnection connection = new OracleConnection(conStr))
            {
                connection.Open();
                using (OracleCommand cmd = new OracleCommand("SELECT * FROM ElectionSchedule", connection))
                {
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        private void PopulateListView(DataTable dt)
        {
            // Clear any existing items and columns
            listViewSchedule.Items.Clear();
            listViewSchedule.Columns.Clear();

            // Add columns
            listViewSchedule.Columns.Add("ElectionID", 100, HorizontalAlignment.Left);
            listViewSchedule.Columns.Add("ElectionType", 150, HorizontalAlignment.Left);
            listViewSchedule.Columns.Add("ElectionDate", 150, HorizontalAlignment.Left);
            listViewSchedule.Columns.Add("NominationDeadline", 150, HorizontalAlignment.Left);
            listViewSchedule.Columns.Add("PollingDate", 150, HorizontalAlignment.Left);

            // Add items to the ListView
            foreach (DataRow row in dt.Rows)
            {
                ListViewItem item = new ListViewItem(row["ElectionID"].ToString());
                item.SubItems.Add(row["ElectionType"].ToString());
                item.SubItems.Add(Convert.ToDateTime(row["ElectionDate"]).ToString("yyyy-MM-dd"));
                item.SubItems.Add(Convert.ToDateTime(row["NominationDeadline"]).ToString("yyyy-MM-dd"));
                item.SubItems.Add(Convert.ToDateTime(row["PollingDate"]).ToString("yyyy-MM-dd"));
                listViewSchedule.Items.Add(item);
            }

            // Adjust column widths to fit the content
            foreach (ColumnHeader column in listViewSchedule.Columns)
            {
                column.Width = -2;
            }
        }
    }
}
