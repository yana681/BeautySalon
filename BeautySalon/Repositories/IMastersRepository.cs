using System.Collections.Generic;

namespace BeautySalon.Repositories
{
    public interface IMastersRepository
    {
        List<Master> GetAll();
    }
}