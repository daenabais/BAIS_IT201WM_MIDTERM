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
    public partial class NotesJournalForm : Form
    {
        public NotesJournalForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string notes = txtNotes.Text;

            if (string.IsNullOrWhiteSpace(notes))
            {
                MessageBox.Show("Note cannot be empty.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            lbSavedNotes.Items.Add(notes);

            
            txtNotes.Clear();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtNotes.Clear();
        }

        private void txtNotes_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
