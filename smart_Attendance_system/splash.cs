using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_Attendance_system
{
    public partial class splash : Form
    {
        public splash()
        {
            InitializeComponent();
        }

        private void splash_Load(object sender, EventArgs e)
        {

        }

        private void gunaLinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            gunaProgressBar1.Increment(10);
            if (gunaProgressBar1.Value == 100) {
                timer1.Stop();
            }
            login log = new login();
            log.Show();
            this.Hide();

        }

        private void gunaProgressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}
