using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon
{
    public class SalonServiceInJsonRepository : ISalonServiceRepository
    {
        private readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "catalog.txt");

        public List<SalonService> GetAll()
        {
            var services = new List<SalonService>();

            if (!File.Exists(filePath))
                return services;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('$');
                if (parts.Length == 2 && decimal.TryParse(parts[1], out decimal price))
                {
                    services.Add(new SalonService
                    {
                        Name = parts[0],
                        Price = price
                    });
                }
            }
            return services;
        }
    }
}
