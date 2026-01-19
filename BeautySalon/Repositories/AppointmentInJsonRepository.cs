using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace BeautySalon.Repositories
{
    public class AppointmentInJsonRepository : IAppointmentRepository
    {
        private readonly string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appointments.json");

        public List<Appointment> GetAll()
        {
            if (!File.Exists(filePath)) return new List<Appointment>();

            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<Appointment>>(json) ?? new List<Appointment>();
        }

        private void SaveAll(List<Appointment> appointments)
        {
            string json = JsonSerializer.Serialize(appointments, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }

        public void Add(Appointment appointment)
        {
            var appointments = GetAll();
            appointments.Add(appointment);
            SaveAll(appointments);
        }

        public List<Appointment> GetClientAppointmentsByPhone(string phone) //возвращает все записи конкретного клиента по телефону
        {
            var appointments = GetAll();
            return appointments
                .Where(appointment => appointment.Client.PhoneNumber == phone)
                .ToList();
        }
    }
}
