using BeautySalon.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeautySalon
{
    public partial class FormLogin : Form
    {
        IClientsRepository clientsService = new ClientsJsonRepository();
        public FormLogin()
        {
            InitializeComponent();
        }

        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxShowPassword.Checked)
                textBoxPassword.PasswordChar = (char)0;
            else
                textBoxPassword.PasswordChar = '*';
        }

        private void buttonRegisterForm_Click(object sender, EventArgs e)
        {
            FormRegister registerForm = new FormRegister();
            registerForm.Show();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (hasEmptyFields())
            {
                MessageBox.Show("Все поля должны быть заполнены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string phone = maskedTextBoxPhoneNumber.Text;
            string passHash = toMD5(textBoxPassword.Text);

            if(phone == "+7 (222) 222-22-22" && textBoxPassword.Text == "Aa123456")
            {
                FormAdmin formAdmin = new FormAdmin();
                formAdmin.Show();
                Hide();
            }
            else if (isCorrectClient(phone, passHash) == true)
            {
                CurrentClient.Client = clientsService.GetByPhone(phone);// находим клиента в базе
                FormCatalog formShop = new FormCatalog();
                formShop.Show();
                Hide();
            }
            else
            {
                MessageBox.Show("Неправильный номер телефона или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private bool hasEmptyFields()
        {
            return string.IsNullOrEmpty(maskedTextBoxPhoneNumber.Text) || string.IsNullOrEmpty(textBoxPassword.Text);
        }

        private string toMD5(string password)
        {
            MD5 md5 = MD5.Create();
            byte[] inputBytes = Encoding.UTF8.GetBytes(password); // Пароль в байты
            byte[] hashBytes = md5.ComputeHash(inputBytes); // Вычисляем хэш
            return Convert.ToBase64String(hashBytes); // Хэш в строку
        }

        private bool isCorrectClient(string phone, string passHash)
        {
            var client = clientsService.GetByPhone(phone);
            if (client != null && client.PasswordHash == passHash)
                return true;
            return false;
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
