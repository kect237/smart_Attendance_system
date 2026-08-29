using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net.Http;

namespace smart_Attendance_system
{
    class Syncservice
    {
        private static readonly HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        private const string SyncUrl = "http://127.0.0.1:3001/api/sessions/sync";
        private static readonly string OfflineFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "offline_queue.txt");

        public static async Task SynchroniserDonneesAsync()
        {
            if (!File.Exists(OfflineFilePath)) return;

            string[] lines = File.ReadAllLines(OfflineFilePath);
            if (lines.Length == 0) return;

            // Construction du JSON
            StringBuilder jsonArray = new StringBuilder("[");
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(';');
                if (parts.Length == 2)
                {
                    jsonArray.Append("{\"matricule\":\"" + parts[0] + "\",\"timestamp\":\"" + parts[1] + "\"}");
                    if (i < lines.Length - 1) jsonArray.Append(",");
                }
            }
            jsonArray.Append("]");

            string jsonContent = "{\"sessions\":" + jsonArray.ToString() + "}";

            try
            {
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync(SyncUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    // Vider le fichier local une fois envoyé
                    File.WriteAllText(OfflineFilePath, string.Empty);
                    Console.WriteLine("✅ Synchronisation réussie avec la BDD Web !");
                }
            }
            catch (Exception)
            {
                // Serveur hors ligne
            }
        }
    }
}
