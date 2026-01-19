using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BeautySalon
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public string PasswordHash { get; set; }
        private static int idCounter = 0;
        
        public Client(string name, string phoneNumber, string passwordHash)
        {
            Name = name;
            PhoneNumber = phoneNumber;
            PasswordHash = passwordHash;
            idCounter++;
            Id = idCounter;
        }
    }
}
