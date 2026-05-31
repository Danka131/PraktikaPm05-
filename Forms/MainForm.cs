using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cinema.Forms;
using Cinema.Data;

namespace Cinema.Forms
{
    public partial class MainForm : Form
    {
        private string _userRole;
        public MainForm(string userRole)
        {
            InitializeComponent();
            _userRole = userRole;
            LoadMenu();
            if (userRole != "admin")
            {
                btnFilms.Visible = false;  // скрываем кнопку для обычных пользователей
            }
            dropdownPanel = new Panel();
            dropdownPanel.BackColor = Color.LightGray;
            dropdownPanel.Size = new Size(150, 50);
            dropdownPanel.Location = new Point(button19.Location.X, button19.Location.Y + button19.Height);
            dropdownPanel.Visible = false;
            this.Controls.Add(dropdownPanel);

            // Кнопка "Выход" на панели
            Button btnExit = new Button();
            btnExit.Text = "🚪 Выход";
            btnExit.Size = new Size(130, 30);
            btnExit.Location = new Point(10, 10);
            btnExit.Click += BtnExit_Click;
            dropdownPanel.Controls.Add(btnExit);
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
        }
        private Panel dropdownPanel;
        private bool isMenuOpen = false;
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Environment.Exit(0);
        }
        private void button1_Click(object sender, EventArgs e)
        {
        }
        private void LoadMenu()
        {
            FlowLayoutPanel menuPanel = new FlowLayoutPanel();
            menuPanel.Dock = DockStyle.Top;
            menuPanel.Height = 60;
            menuPanel.Padding = new Padding(10);

            // Кнопка "Фильмы" (только для администратора)
            if (_userRole == "admin")
            {
                Button btnFilms = new Button();
                btnFilms.Text = "🎬 Фильмы";
                btnFilms.Size = new Size(120, 40);
                btnFilms.BackColor = System.Drawing.Color.LightBlue;
                btnFilms.Click += (s, e) =>
                {
                    FilmsForm filmsForm = new FilmsForm();
                    filmsForm.ShowDialog();
                };
                menuPanel.Controls.Add(btnFilms);
            }
            else
            {
                
            }

            // Кнопка выхода (для всех)
            Button btnExit = new Button();
            btnExit.Text = "🚪 Выход";
            btnExit.Size = new Size(120, 40);
            btnExit.Click += (s, e) => Application.Exit();
            menuPanel.Controls.Add(btnExit);

            this.Controls.Add(menuPanel);

            // Приветствие
            Label lblWelcome = new Label();
            lblWelcome.Text = $"Добро пожаловать, роль: {_userRole}";
            lblWelcome.Location = new Point(20, 80);
            lblWelcome.Size = new Size(300, 30);
            this.Controls.Add(lblWelcome);
        }

        private void button20_Click(object sender, EventArgs e)
        {
            FilmsForm filmsForm = new FilmsForm();
            filmsForm.ShowDialog();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            isMenuOpen = !isMenuOpen;
            dropdownPanel.Visible = isMenuOpen;
        }
        private void BtnExit_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}
