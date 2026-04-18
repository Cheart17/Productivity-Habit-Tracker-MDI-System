using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Open Daily Planner child form here (implement later).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Open Habit Tracker child form here (implement later).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Open Notes/Journal child form here (implement later).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Open Focus Timer child form here (implement later).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Productivity & Habit Tracker MDI System\nDeveloper: [Your Name]\nVersion: 1.0", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Dashboard selected. Implement dashboard display here.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
