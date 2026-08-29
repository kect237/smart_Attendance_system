using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing;
using System.Drawing;


namespace smart_Attendance_system
{
    public partial class Pointer : UserControl
    {
        public Pointer()
        {
            InitializeComponent();
            this.Load += Pointer_Load;
            this.Disposed += (s, e) => StopCamera();
        }
        private HttpClient client = new HttpClient();
        private FilterInfoCollection cameras;
        private VideoCaptureDevice videoSource;
        private BarcodeReader barcodeReader = new BarcodeReader();

        private void PointageForm_Load(object sender, EventArgs e)
        {

        }
        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {

            if (pictureBoxCamera == null || pictureBoxCamera.IsDisposed || !pictureBoxCamera.IsHandleCreated)
                return; // le contrôle n'est pas encore prêt à recevoir une image : on attend la frame suivante

            try
            {
                Bitmap newFrame = (Bitmap)eventArgs.Frame.Clone();

                pictureBoxCamera.BeginInvoke(new Action(() =>
                {
                    Bitmap oldFrame = pictureBoxCamera.Image as Bitmap;
                    pictureBoxCamera.Image = newFrame;
                    if (oldFrame != null) oldFrame.Dispose();
                }));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erreur affichage frame caméra : " + ex.Message);
            }
        }
        private void btnReactiver_Click(object sender, EventArgs e)
        {
            if (videoSource != null)
            {
                if (videoSource.IsRunning) videoSource.Stop();
                videoSource.Start();
            }
        }
        private void PointageForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
                videoSource.NewFrame -= VideoSource_NewFrame;
                videoSource = null;
            }
            if (pictureBoxCamera.Image != null)
            {
                pictureBoxCamera.Image.Dispose();
                pictureBoxCamera.Image = null;
            }
        }
        private async Task EnvoyerPointage(string matricule)
        {
            string json = "{\"matricule\":\"" + matricule + "\"}";
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PostAsync("http://localhost:3001/api/sessions/add", content);
            MessageBox.Show("Pointé : " + matricule);
        }
        public void TesterQR()
        {
            // On fait comme si la caméra avait lu un QR
            string fauxQR = "{\"matricule\":\"USR8106\",\"nom\":\"charles\"}";

            var data = JsonConvert.DeserializeObject<PassPresence>(fauxQR);
            EnvoyerPointage(data.matricule);
        }
        public void TraiterQR(string texteQR)
        {
            try
            {
                PassPresence data = JsonConvert.DeserializeObject<PassPresence>(texteQR);
                string matricule = data.matricule;

                // --- Ici on enregistre dans ta BDD ---
                string connStr = "Server=.;Database=smart_attendance;Trusted_Connection=True;"; // Mets ton nom de BDD
                using (var con = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    con.Open();
                    // On cherche l'utilisateur
                    var cmd = new System.Data.SqlClient.SqlCommand("SELECT Id FROM dbo.Utilisateurs WHERE Matricule=@mat", con);
                    cmd.Parameters.AddWithValue("@mat", matricule);
                    object userId = cmd.ExecuteScalar();

                    if (userId == null)
                    {
                        MessageBox.Show("Matricule inconnu: " + matricule);
                        return;
                    }

                    // On insère la présence avec date/heure automatique
                    var cmd2 = new System.Data.SqlClient.SqlCommand(
                        "INSERT INTO dbo.Presences (Id, UserId, Matricule, Timestamp, Statut, SourceApp, Synchro) VALUES (NEWID(), @uid, @mat, GETDATE(), 'Present', 'Desktop', 0)", con);
                    cmd2.Parameters.AddWithValue("@uid", userId);
                    cmd2.Parameters.AddWithValue("@mat", matricule);
                    cmd2.ExecuteNonQuery();

                    MessageBox.Show(data.nom + " pointé à " + DateTime.Now.ToString("HH:mm:ss"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }
        }

        public class PassPresence
        {
            public string matricule { get; set; }
            public string nom { get; set; }
            public string prenom { get; set; }
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(comboBoxSession.Text))
            {
                MessageBox.Show("Choisis une session d'abord !");
                return;
            }

            // Si tu as chargé les sessions depuis la BDD avec _id, on récupère l'ID
            string sessionId = "";
            if (comboBoxSession.SelectedValue != null)
            {
                sessionId = comboBoxSession.SelectedValue.ToString();
            }
            else
            {
                // Sinon tu as mis juste les noms, on prend le nom
                sessionId = comboBoxSession.Text;
               //pour l'instant on envoie le nom, après on mettra le vrai _id
            }
            pointage_manuel form = new pointage_manuel();
            form.SessionIdSelectionnee = comboBoxSession.Text;
            form.ShowDialog();
            
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            TesterQR();
        }

        private void gunaComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Pointer_Load(object sender, EventArgs e)
        {
            try
            {
                cameras = new FilterInfoCollection(FilterCategory.VideoInputDevice);

                if (cameras.Count == 0)
                {
                    MessageBox.Show(
                        "Aucune caméra détectée.\n\n" +
                        "Vérifie que :\n" +
                        "- une webcam est bien branchée\n" +
                        "- aucun autre programme (navigateur, Teams, etc.) ne l'utilise déjà\n" +
                        "- l'accès caméra est autorisé pour les applications de bureau (Paramètres Windows → Confidentialité → Caméra)",
                        "Caméra introuvable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                videoSource = new VideoCaptureDevice(cameras[0].MonikerString);
                videoSource.NewFrame += VideoSource_NewFrame;
                videoSource.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossible de démarrer la caméra : " + ex.Message,
                    "Erreur caméra", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void StopCamera()
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.WaitForStop();
                videoSource.NewFrame -= VideoSource_NewFrame;
            }
            if (pictureBoxCamera.Image != null)
            {
                pictureBoxCamera.Image.Dispose();
                pictureBoxCamera.Image = null;
            }
        }
        }
    }
