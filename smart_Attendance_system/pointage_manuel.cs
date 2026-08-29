using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_Attendance_system
{
    public partial class pointage_manuel : Form
    {
        public string SessionIdSelectionnee = "";

        private static readonly HttpClient client = new HttpClient();

        public pointage_manuel()
        {
            InitializeComponent();
        }

        private void pointage_manuel_Load(object sender, EventArgs e)
        {

        }

        private void txtMatricule_TextChanged(object sender, EventArgs e)
        {

        }

        private async void btnValider_Click(object sender, EventArgs e)
        {
            string matricule = txtMatricule.Text.Trim();

            if (string.IsNullOrEmpty(matricule))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Veuillez saisir un matricule !";
                return;
            }

            // 1. Création manuelle du JSON sans aucune dépendance
            string json = "{\"matricule\":\"" + matricule + "\", \"sessionId\":\"" + SessionIdSelectionnee + "\", \"timestamp\":\"" + DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss") + "\"}";
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                // 2. Envoi au serveur Node.js
                HttpResponseMessage response = await client.PostAsync("http://localhost:3001/api/sessions/add", content);

                if (response.IsSuccessStatusCode)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "✅ Pointage envoyé au serveur !";
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Text = "❌ Erreur serveur : " + response.StatusCode;
                }
            }
            catch (Exception)
            {
                lblMessage.ForeColor = System.Drawing.Color.Orange;
                lblMessage.Text = "⚠️ Impossible de contacter le serveur (Hors-ligne).";
            }

            txtMatricule.Clear();
            txtMatricule.Focus();
        }

        private void lblMessage_Click(object sender, EventArgs e)
        {

        }
    }
}
