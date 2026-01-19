using System.Collections.Generic;

namespace BeautySalon.Services
{
    public interface IClientsRepository
    {
        void Add(Client client);
        List<Client> GetAll();
        Client GetByPhone(string phone);
        bool IsUserExistence(string phone);
    }
}