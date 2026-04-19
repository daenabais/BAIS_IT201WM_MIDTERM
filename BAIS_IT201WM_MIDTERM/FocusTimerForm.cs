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
    public partial class FocusTimerForm : Form
    {
        private Timer timer;             
        private int remainingSeconds;     
        public FocusTimerForm()
        {
            InitializeComponent();
            timer = new Timer();
            timer.Interval = 1000; 
            timer.Tick += Timer_Tick;
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (remainingSeconds > 0)
            {
                remainingSeconds--;
                lblTimer.Text = $"{remainingSeconds / 60:D2}:{remainingSeconds % 60:D2}";
            }
            else
            {
                timer.Stop();
                lblTimer.Text = "00:00";
                MessageBox.Show("Time's up!");
            }
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMinutes.Text, out int minutes) || minutes <= 0)
            {
                MessageBox.Show("Enter a valid number of minutes.");
                return;
            }

            // set countdown
            remainingSeconds = minutes * 60;
            lblTimer.Text = $"{minutes:D2}:00";
            timer.Start();
        }

        private void FocusTimerForm_Load(object sender, EventArgs e)
        {

        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer.Stop();
            lblTimer.Text = "Stopped";
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtMinutes_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
