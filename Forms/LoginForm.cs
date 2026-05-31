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
    
    public partial class LoginForm : Form

    {
        private string _captchaCode = "";
        private int _failedAttempts = 0;
        private DateTime? _blockedUntil = null;
        private const int MaxAttempts = 3;
        private const int BlockMinutes = 2;

        private Timer blockTimer;

        public LoginForm()
        {
            InitializeComponent();
            GenerateCaptcha();
            textPassword.PasswordChar = '*';
        }

        private void GenerateCaptcha()
        {
            Random rand = new Random();
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ0123456789";
            _captchaCode = "";

            for (int i = 0; i < 5; i++)
            {
                _captchaCode += chars[rand.Next(chars.Length)];
            }

            Bitmap bmp = new Bitmap(150, 45);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.WhiteSmoke);
                g.DrawRectangle(Pens.Gray, 0, 0, 149, 44);
                g.DrawString(_captchaCode, new Font("Arial", 16, FontStyle.Bold), Brushes.Black, 25, 12);
            }
            pictureCaptcha.Image = bmp;
            textCaptcha.Clear();
        }

        private void buttonMainForm_Click(object sender, EventArgs e)
        {
            // Проверка блокировки
            if (_blockedUntil.HasValue && DateTime.Now < _blockedUntil.Value)
            {
                MessageBox.Show("Доступ заблокирован! Подождите " + (int)(_blockedUntil.Value - DateTime.Now).TotalSeconds + " секунд.", "Блокировка");
                return;
            }

            // Проверка капчи
            if (string.Equals(textCaptcha.Text.Trim(), _captchaCode, StringComparison.OrdinalIgnoreCase) == false)
            {
                MessageBox.Show("Неверный код с картинки!", "Ошибка");
                GenerateCaptcha();
                return;
            }

            string login = textLogin.Text.Trim();
            string password = textPassword.Text;

            if (UserRepository.CheckUser(login, password))
            {
                // Успешный вход — сбрасываем счётчик попыток
                _failedAttempts = 0;
                _blockedUntil = null;
                MessageBox.Show("Вход выполнен!", "Успех");
                string role = UserRepository.GetUserRole(login);
                MainForm mainForm = new MainForm(role);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                // Неудачная попытка
                _failedAttempts++;
                int remainingAttempts = MaxAttempts - _failedAttempts;

                if (_failedAttempts >= MaxAttempts)
                {
                    _blockedUntil = DateTime.Now.AddMinutes(BlockMinutes);
                    UpdateBlockStatus();
                    MessageBox.Show($"Слишком много неудачных попыток! Доступ заблокирован на {BlockMinutes} минуты.", "Блокировка");
                }
                else
                {
                    MessageBox.Show($"Неверный логин или пароль! Осталось попыток: {remainingAttempts}", "Ошибка");
                }

                textPassword.Clear();
                GenerateCaptcha();
            }
        }

        private void buttonRegisterForm_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Environment.Exit(0);
        }

        // Пустые методы для дизайнера
        private void label1_Click(object sender, EventArgs e) { }
        private void textPassword_TextChanged(object sender, EventArgs e) { }
        private void textLogin_TextChanged(object sender, EventArgs e) { }
        private void labelLogin_Click(object sender, EventArgs e) { }
        private void LoginForm_Load(object sender, EventArgs e) { }
        private void UpdateBlockStatus()
        {
            if (_blockedUntil.HasValue && DateTime.Now < _blockedUntil.Value)
            {
                // Пользователь заблокирован
                buttonMainForm.Enabled = false;
                textLogin.Enabled = false;
                textPassword.Enabled = false;
                textCaptcha.Enabled = false;

                TimeSpan remaining = _blockedUntil.Value - DateTime.Now;
                labelBlockWarning.Text = $"Слишком много попыток! Блокировка на {remaining.Minutes} мин {remaining.Seconds} сек";
                labelBlockWarning.Visible = true;

                if (blockTimer == null)
                {
                    blockTimer = new Timer();
                    blockTimer.Interval = 1000;
                    blockTimer.Tick += (s, e) => UpdateBlockStatus();
                    blockTimer.Start();
                }
            }
            else
            {
                // Блокировка снята
                buttonMainForm.Enabled = true;
                textLogin.Enabled = true;
                textPassword.Enabled = true;
                textCaptcha.Enabled = true;
                labelBlockWarning.Visible = false;
                _failedAttempts = 0;
                _blockedUntil = null;

                if (blockTimer != null)
                {
                    blockTimer.Stop();
                    blockTimer = null;
                }
            }
        }
    }
}
