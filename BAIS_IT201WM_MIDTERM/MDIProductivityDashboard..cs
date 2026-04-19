using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BAIS_IT201WM_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void OpenChild(Form childForm)
        {
            foreach (Form frm in this.MdiChildren)
            {
                if (frm.GetType() == childForm.GetType())
                {
                    frm.Activate();   
                    return;          
                }
            }

            childForm.MdiParent = this;
            childForm.Show();
        }   
        private void CloseAllChildren()
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }
        private void toolStripLabel1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripLabel2_Click(object sender, EventArgs e)
        {
            OpenChild(new DailyPlannerForm());
        }

        private void toolStripLabel3_Click(object sender, EventArgs e)
        {
            OpenChild(new HabitTrackerForm());
        }

        private void toolStripLabel4_Click(object sender, EventArgs e)
        {
            OpenChild(new NotesJournalForm());
        }

        private void toolStripLabel5_Click(object sender, EventArgs e)
        {
            OpenChild(new FocusTimerForm());
        }

        private void toolStripLabel6_Click(object sender, EventArgs e)
        {
            OpenChild(new AboutForm());
        }

        private void toolStripLabel7_Click(object sender, EventArgs e)
        {
            CloseAllChildren();


        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new DailyPlannerForm());
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new HabitTrackerForm());
        }

        private void notesJournalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new NotesJournalForm());
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new FocusTimerForm());
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new AboutForm());
        }

        private void toolStripLabel8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildren();
            
        }

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }
    }
}
