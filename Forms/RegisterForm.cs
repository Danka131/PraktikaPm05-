using Cinema.Data;
using Cinema.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinema.Forms
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            txtConfirmPassword.PasswordChar = '*';
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Введите логин!");
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль!");
                return;
            }
            if (password.Length < 4)
            {
                MessageBox.Show("Пароль должен быть не менее 4 символов!");
                return;
            }
            if (password != confirm)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }
            if (UserRepository.AddUser(login, password))
            {
                // Получаем хэш и соль последнего добавленного пользователя
                var (salt, hash) = PasswordHasher.CreateHash(password);
                MessageBox.Show($"Пароль: {password}\n\nСоль: {salt}\n\nХэш: {hash}");

                MessageBox.Show("Регистрация успешна!");
                this.Close();
            }

            if (UserRepository.AddUser(login, password))
            {
                MessageBox.Show("Регистрация успешна!");
                this.Close();
            }
            else
            {
                MessageBox.Show("Логин уже существует!");
            }

        }

        private void btnLoginForm_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
