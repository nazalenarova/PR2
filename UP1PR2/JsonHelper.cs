using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;

namespace UP1PR2
{
    public static class JsonHelper
    {
        private static string path = "clients.json";

        public static void SaveClients(List<Client> clients)
        {
            string json = JsonSerializer.Serialize(clients, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(path, json);
        }

        public static List<Client> LoadClients()
        {
            if (!File.Exists(path))
                return new List<Client>();

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<Client>>(json);
        }
    }
}
