using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BeautySalon.Services
{
    public class ClientsJsonRepository : IClientsRepository
    {
        private readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "clients.json");

        public List<Client> GetAll()
        {
            if (!File.Exists(filePath)) return new List<Client>();

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Client>>(json) ?? new List<Client>();
        }

        private void SaveAll(List<Client> clients)
        {
            string json = JsonSerializer.Serialize(clients, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public void Add(Client client)
        {
            var clients = GetAll();
            clients.Add(client);
            SaveAll(clients);
        }

        public Client GetByPhone(string phone)
        {
            var clients = GetAll();
            return clients.FirstOrDefault(client => client.PhoneNumber == phone);
        }

        public bool IsUserExistence(string phone)
        {
            if (GetByPhone(phone) == null)
                return false;
            return true;
        }
    }
}
