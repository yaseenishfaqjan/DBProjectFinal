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
    public partial class Form24 : Form
    {
        public Form24()
        {
            InitializeComponent();
        }

        private void votesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hide();
            Form24 form = new Form24();
            form.ShowDialog();
        }

        private void resultsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void resultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form23 form23 = new Form23();
            this.Hide();
            form23.ShowDialog();
        }

        private void onlineVotingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form12 form23 = new Form12();
            this.Hide();
            form23.ShowDialog();
        }

        private void ProfileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
        }

        private void electionScheduleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormElectionSchedule form25 = new FormElectionSchedule();
            this.Hide();
            form25.ShowDialog();
        }

        private void complainToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form25 form25 = new Form25();
            this.Hide();
            form25.ShowDialog();
        }

        private void helplineToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form25 form25 = new Form25();
            this.Hide();
            form25.ShowDialog();
        }

        private void votesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            /*Form12 form23 = new Form12();
            this.Hide();
            form23.ShowDialog();*/
        }
    }
}
