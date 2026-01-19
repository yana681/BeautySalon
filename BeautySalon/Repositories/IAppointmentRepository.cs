using System.Collections.Generic;

namespace BeautySalon.Repositories
{
    public interface IAppointmentRepository
    {
        void Add(Appointment appointment);
        List<Appointment> GetAll();
        List<Appointment> GetClientAppointmentsByPhone(string phone);
    }
}