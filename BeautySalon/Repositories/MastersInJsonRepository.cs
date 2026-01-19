using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon.Repositories
{
    public class MastersInJsonRepository : IMastersRepository 
    {
        private readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data", "masters.txt");

        public List<Master> GetAll()
        {
            var masters = new List<Master>();

            if (!File.Exists(filePath))
                return masters;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split('$');
                if (parts.Length == 2)
                {
                    masters.Add(new Master
                    {
                        FullName = parts[0],
                        Specialization = parts[1]
                    });
                }
            }
            return masters;
        }
    }
}
