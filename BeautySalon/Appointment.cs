using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon
{
    public class Appointment
    {
        public Client Client { get; set; }
        public Master Master { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; }

        public override string ToString()
        {
            return $"Клиент: {Client.Name}\t{Client.PhoneNumber}\tМастер:{Master.FullName}\t{Date} - {Time}";
        }
    }
}
