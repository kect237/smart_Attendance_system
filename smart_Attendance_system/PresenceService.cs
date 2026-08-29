using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;


namespace smart_Attendance_system
{
    class PresenceService
    {
       // private static readonly HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
       // private const string ApiUrl = "http://127.0.0.1:3001/api/sessions/add";
        private static readonly string OfflineFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "offline_queue.txt");

        public static async Task<bool> EnregistrerPresenceAsync(string matricule)
        {
            string currentTimestamp = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");

            try
            {
                //var jsonContent = $"{{\"matricule\":\"{matricule}\", \"timestamp\":\"{currentTimestamp}\"}}";
                //var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

               // HttpResponseMessage response = await client.PostAsync(ApiUrl, content);

               // if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            catch (Exception)
            {
                // Serveur hors ligne
            }

            // Mode Hors-ligne : Sauvegarde dans un fichier local simple
            SauvegarderEnLocal(matricule, currentTimestamp);
            return false;
        }

        private static void SauvegarderEnLocal(string matricule, string timestamp)
        {
           // string line = $"{matricule};{timestamp}{Environment.NewLine}";
          //  File.AppendAllText(OfflineFilePath, line);
        }
    }
}
