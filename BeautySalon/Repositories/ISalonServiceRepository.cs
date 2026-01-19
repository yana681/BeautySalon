using System.Collections.Generic;

namespace BeautySalon
{
    public interface ISalonServiceRepository
    {
        List<SalonService> GetAll();
    }
}