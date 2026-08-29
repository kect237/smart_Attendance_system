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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void gunaLinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            dashbord1.Visible = false;
            utilisateur1.Visible = false;
            session1.Visible = false;
            rapports1.Visible = false;
            parametre1.Visible = false;

            // Tentative de synchronisation immédiate au lancement
            await Syncservice.SynchroniserDonneesAsync();

            // Timer pour re-tester automatiquement toutes les 30 secondes
            System.Windows.Forms.Timer timerSync = new System.Windows.Forms.Timer();
            timerSync.Interval = 30000; // 30 000 ms = 30 secondes
            timerSync.Tick += async (s, ev) => await Syncservice.SynchroniserDonneesAsync();
            timerSync.Start();
        }

        private void gunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gunaLabel1_Click(object sender, EventArgs e)
        {

        }

        private void gunaShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gunaPictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
         
        }

        private void gunaButton8_Click(object sender, EventArgs e)
        {
            dashbord1.Visible = true;
            dashbord1.BringToFront();
            utilisateur1.Visible = false;
            session1.Visible = false;
            rapports1.Visible = false;
            parametre1.Visible = false;
           
        }

        private void gunaPictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void gunaButton4_Click(object sender, EventArgs e)
        {
            utilisateur1.Visible = true;
            utilisateur1.BringToFront();
            dashbord1.Visible = false;
            session1.Visible = false; 
            rapports1.Visible = false;
            parametre1.Visible = false;

        }

        private void gunaButton3_Click(object sender, EventArgs e)
        {
            session1.Visible = true;
            session1.BringToFront();
            dashbord1.Visible = false;
            utilisateur1.Visible = false;
            rapports1.Visible = false;
            parametre1.Visible = false;

            
           
        }

        private void rapports1_Load(object sender, EventArgs e)
        {
            
        }

        private void gunaButton7_Click(object sender, EventArgs e)
        {
            rapports1.Visible = true;
            rapports1.BringToFront();
            dashbord1.Visible = false;
            utilisateur1.Visible = false;
            session1.Visible = false;
            parametre1.Visible = false;
        }

        private void parametre1_Load(object sender, EventArgs e)
        {

        }

        private void parametre1_Load_1(object sender, EventArgs e)
        {
           
        }

        private void gunaButton6_Click(object sender, EventArgs e)
        {
            parametre1.Visible = true;
            parametre1.BringToFront();
            dashbord1.Visible = false;
            utilisateur1.Visible = false;
            session1.Visible = false;
            rapports1.Visible = false;

        }

        private void parametre1_Load_2(object sender, EventArgs e)
        {
            
        }

        private void rapports1_Load_1(object sender, EventArgs e)
        {

        }

        private void session1_Load(object sender, EventArgs e)
        {
            
        }

        private void utilisateur1_Load(object sender, EventArgs e)
        {
            
        }

        private void dashbord1_Load(object sender, EventArgs e)
        {

        }

        private void rapports1_Load_2(object sender, EventArgs e)
        {
            
        }

        private void dashbord1_Load_1(object sender, EventArgs e)
        {
            dashbord1.Visible = false;
        }

        private void utilisateur1_Load_1(object sender, EventArgs e)
        {
            utilisateur1.Visible = false;
        }

        private void session1_Load_1(object sender, EventArgs e)
        {
            session1.Visible = false;
        }

        private void rapports1_Load_3(object sender, EventArgs e)
        {
            rapports1.Visible = false;
        }

        private void parametre1_Load_3(object sender, EventArgs e)
        {
            parametre1.Visible = false;
        }

        private void gunaLabel6_Click(object sender, EventArgs e)
        {

        }

        private void btnPointer_Click(object sender, EventArgs e)
        {
            
            dashbord1.Visible = false;
            utilisateur1.Visible = false;
            session1.Visible = false;
            rapports1.Visible = false;
            parametre1.Visible = false;

            // Afficher la vue de pointage
            //pointer1.Visible = true;
           // pointer1.BringToFront();
        }

        private void pointer1_Load(object sender, EventArgs e)
        {
           // pointer1. Visible = false;

        }

        private void gunaPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
