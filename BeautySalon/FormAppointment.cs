using BeautySalon.Repositories;
using BeautySalon.Services;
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
    public partial class FormAppointment : Form
    {
        IMastersRepository mastersRepository = new MastersInJsonRepository();
        IAppointmentRepository appointmentRepository = new AppointmentInJsonRepository();
        SalonService selectedService; /*услуга клиента из пред формы*/

        public FormAppointment(SalonService selectedService)
        {
            InitializeComponent();
            this.selectedService = selectedService;
        }

        private void FormAppointment_Load(object sender, EventArgs e)
        {
            List<Master> masters = mastersRepository.GetAll();
            List<Master> specMasters = masters
                .Where(master => master.Specialization == selectedService.Name)  /*сортируем по выбранной услуге*/
                .ToList();
            comboBoxMasters.DataSource = specMasters;
            labelSelectedService.Text = $"- {selectedService.Name}";

            textBoxUsername.Text = CurrentClient.Client.Name;
            maskedTextBoxPhoneNumber.Text = CurrentClient.Client.PhoneNumber;
        }

        private void buttonBook_Click(object sender, EventArgs e)
        {
            Master master = (Master)comboBoxMasters.SelectedItem;
            Client client = CurrentClient.Client;

            Appointment appointment = new Appointment
            {
                Master = master,
                Client = client,
                Date = dateTimePicker1.Value.Date,
                Time = comboBoxTime.SelectedItem.ToString()
            };
            appointmentRepository.Add(appointment);
            MessageBox.Show("Запись создана", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }
}
