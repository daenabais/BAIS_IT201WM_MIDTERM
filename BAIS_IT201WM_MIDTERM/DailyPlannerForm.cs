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
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
            cmbPriority.Items.AddRange(new string[] { "High", "Medium", "Low" });

        }

        private void cmbPriority_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaskName.Text) || cmbPriority.SelectedIndex == -1)
            {
                MessageBox.Show("Please enter a task name and select a priority.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

       
            listBox1.Items.Add($"{txtTaskName.Text} - {cmbPriority.SelectedItem}");

            txtTaskName.Clear();
            cmbPriority.SelectedIndex = -1;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
      
            cmbPriority.SelectedIndex = -1;
            txtTaskName.Clear();
            txtTaskName.Focus();
        }

        private void txtTaskName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
