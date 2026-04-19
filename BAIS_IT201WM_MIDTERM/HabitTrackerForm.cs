using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BAIS_IT201WM_MIDTERM
{
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHabitName.Text))
            {
                MessageBox.Show("Please enter a habit.");
                return;
            }
            lbHabits.Items.Add(txtHabitName.Text);
            txtHabitName.Clear();
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            if (lbHabits.SelectedItem != null)
            {
                lbDone.Items.Add(lbHabits.SelectedItem);
                lbHabits.Items.Remove(lbHabits.SelectedItem);
            }
            else
            {
                MessageBox.Show("Select a habit to mark as done.");
            }
        }
    }
    }

