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
    public partial class FormCatalog : Form
    {
        ISalonServiceRepository serviceRepository = new SalonServiceInJsonRepository();
        public FormCatalog()
        {
            InitializeComponent();
        }

        private void FormCatalog_Load(object sender, EventArgs e)
        {
            var catalog = serviceRepository.GetAll();
            listBoxCatalog.DataSource = catalog;
        }

        private void buttonFormLogin_Click(object sender, EventArgs e)
        {
            if (CurrentClient.Client == null)
            {
                FormLogin formLogin = new FormLogin();
                formLogin.Show();
                Hide();
            }
            else
            {
                DialogResult result = MessageBox.Show(
                        $"{CurrentClient.Client.Name}, вы уже авторизованы\nВыйти из аккаунта?", 
                        "Подтверждение",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );
                if (result == DialogResult.Yes)
                {
                    CurrentClient.Client = null;
                }
            }
        }

        private void buttonBook_Click(object sender, EventArgs e)
        {
            if (CurrentClient.Client == null)
            {
                MessageBox.Show("Для записи на прием необходимо авторизоваться!", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // получаем выбранный объект из списка
            if (listBoxCatalog.SelectedItem is SalonService selectedService)
            {
                MessageBox.Show($"Вы выбрали: {selectedService.Name} за {selectedService.Price} руб.\nПереходим к оформлению записи...");

                FormAppointment orderForm = new FormAppointment(selectedService);
                orderForm.Show();
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите услугу из списка!");
            }
        }

        private void buttonSortByName_Click(object sender, EventArgs e)
        {
            List<SalonService> catalog = serviceRepository.GetAll();
            List<SalonService> sortedCatalog = catalog.OrderBy(service => service.Name).ToList();
            listBoxCatalog.DataSource = sortedCatalog;
        }

        private void buttonResetSort_Click(object sender, EventArgs e)
        {
            var catalog = serviceRepository.GetAll();
            listBoxCatalog.DataSource = catalog;
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string name = textBoxServiceName.Text;
            List<SalonService> catalog = serviceRepository.GetAll();
            List<SalonService> result = catalog
                .Where(service => service.Name.ToLower().Contains(name))
                .ToList();
            listBoxCatalog.DataSource = result;
        }

        private void buttonClientAppointmentsForm_Click(object sender, EventArgs e)
        {
            if (CurrentClient.Client == null)
            {
                MessageBox.Show("Для просмотра записей на прием необходимо авторизоваться!", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            FormClientAppointments formClientAppointments = new FormClientAppointments();
            formClientAppointments.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
