using BeautySalon.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeautySalon
{
    public partial class FormClientAppointments : Form
    {
        IAppointmentRepository appointmentRepository = new AppointmentInJsonRepository();

        public FormClientAppointments()
        {
            InitializeComponent();
        }

        private void FormClientAppointments_Load(object sender, EventArgs e)
        {
            string currentClientPhone = CurrentClient.Client.PhoneNumber;
            List<Appointment> appointments = appointmentRepository.GetClientAppointmentsByPhone(currentClientPhone);
            listBoxAppointments.DataSource = appointments;
            labelClientName.Text = CurrentClient.Client.Name;
        }
    }
}
