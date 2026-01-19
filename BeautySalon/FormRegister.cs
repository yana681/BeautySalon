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
using System.Windows.Forms.Design;

namespace BeautySalon
{
    public partial class FormRegister : Form
    {
        IClientsRepository clientsService = new ClientsJsonRepository();

        public FormRegister()
        {
            InitializeComponent();
        }

        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxShowPassword.Checked)
            {
                textBoxPassword.PasswordChar = (char)0;
                textBoxPasswordC.PasswordChar = (char)0;
            }
            else
            {
                textBoxPassword.PasswordChar = '*';
                textBoxPasswordC.PasswordChar = '*';
            }
        }

        private void buttonLoginForm_Click(object sender, EventArgs e)
        {
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            if (textBoxPassword.Text != textBoxPasswordC.Text)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (hasEmptyFields())
            {
                MessageBox.Show("Все поля должны быть заполнены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (userAlreadyExists(maskedTextBoxPhoneNumber.Text) == true)
            {
                MessageBox.Show("Пользователь с таким номером уже существует!", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                string passwordHash = toMD5(textBoxPassword.Text);
                Client newClient = new Client(textBoxUsername.Text, maskedTextBoxPhoneNumber.Text, passwordHash);
                clientsService.Add(newClient);

                CurrentClient.Client = newClient;

                MessageBox.Show("Регистрация выполнена!", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                
                FormCatalog formCatalog = new FormCatalog();
                formCatalog.Show();
                this.Hide();
            }
        }

        private bool hasEmptyFields()
        {
            return string.IsNullOrEmpty(textBoxUsername.Text) || string.IsNullOrEmpty(maskedTextBoxPhoneNumber.Text) || string.IsNullOrEmpty(textBoxPassword.Text) || string.IsNullOrEmpty(textBoxPasswordC.Text);
        }

        private bool userAlreadyExists(string phoneNumber)
        {
            return clientsService.IsUserExistence(phoneNumber);
        }

        private string toMD5(string password)
        {
            MD5 md5 = MD5.Create();
            byte[] inputBytes = Encoding.UTF8.GetBytes(password);
            byte[] hashBytes = md5.ComputeHash(inputBytes);
            return Convert.ToBase64String(hashBytes);
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {

        }
    }
}
