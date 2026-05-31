using Cinema.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Cinema.Models;

namespace Cinema.Forms
{
    public partial class FilmEditForm : Form
    {
        private Films _film;
        private TextBox txtTitle, txtGenre, txtDuration, txtAge, txtDescription;
        private NumericUpDown numRating;
        private Button btnSave, btnCancel;

        public FilmEditForm()
        {
            _film = null;
            InitializeComponents();
            this.Text = "Добавление фильма";
        }

        public FilmEditForm(Films film)
        {
            _film = film;
            InitializeComponents();
            this.Text = "Редактирование фильма";
            LoadFilmData();
        }


        private void InitializeComponents()
        {
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            int y = 20;
            int labelWidth = 120;
            int controlWidth = 250;
            int left = 30;

            // Название
            Label lblTitle = new Label() { Text = "Название:", Location = new Point(left, y), Size = new Size(labelWidth, 25) };
            txtTitle = new TextBox() { Location = new Point(left + labelWidth, y), Size = new Size(controlWidth, 25) };
            y += 40;

            // Жанр
            Label lblGenre = new Label() { Text = "Жанр:", Location = new Point(left, y), Size = new Size(labelWidth, 25) };
            txtGenre = new TextBox() { Location = new Point(left + labelWidth, y), Size = new Size(controlWidth, 25) };
            y += 40;

            // Длительность
            Label lblDuration = new Label() { Text = "Длительность (мин):", Location = new Point(left, y), Size = new Size(labelWidth, 25) };
            txtDuration = new TextBox() { Location = new Point(left + labelWidth, y), Size = new Size(controlWidth, 25) };
            y += 40;

            // Возраст
            Label lblAge = new Label() { Text = "Возраст:", Location = new Point(left, y), Size = new Size(labelWidth, 25) };
            txtAge = new TextBox() { Location = new Point(left + labelWidth, y), Size = new Size(controlWidth, 25) };
            txtAge.Text = "12+";
            y += 40;

            // Рейтинг
            Label lblRating = new Label() { Text = "Рейтинг (1-10):", Location = new Point(left, y), Size = new Size(labelWidth, 25) };
            numRating = new NumericUpDown() { Location = new Point(left + labelWidth, y), Size = new Size(controlWidth, 25), Minimum = 1, Maximum = 10, Value = 5 };
            y += 40;

            // Описание
            Label lblDescription = new Label() { Text = "Описание:", Location = new Point(left, y), Size = new Size(labelWidth, 25) };
            txtDescription = new TextBox() { Location = new Point(left + labelWidth, y), Size = new Size(controlWidth, 80), Multiline = true, Height = 80 };
            y += 100;

            // Кнопки
            btnSave = new Button() { Text = "Сохранить", Location = new Point(left + 50, y), Size = new Size(100, 35), BackColor = System.Drawing.Color.LightGreen };
            btnCancel = new Button() { Text = "Отмена", Location = new Point(left + 170, y), Size = new Size(100, 35) };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            // Добавляем всё на форму
            this.Controls.Add(lblTitle);
            this.Controls.Add(txtTitle);
            this.Controls.Add(lblGenre);
            this.Controls.Add(txtGenre);
            this.Controls.Add(lblDuration);
            this.Controls.Add(txtDuration);
            this.Controls.Add(lblAge);
            this.Controls.Add(txtAge);
            this.Controls.Add(lblRating);
            this.Controls.Add(numRating);
            this.Controls.Add(lblDescription);
            this.Controls.Add(txtDescription);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
            numRating = new NumericUpDown()
            {
                Location = new Point(left + labelWidth, y),
                Size = new Size(controlWidth, 25),
                Minimum = 1,
                Maximum = 10,
                Value = 5
            };
        }

        private void LoadFilmData()
        {
            txtTitle.Text = _film.Title;
            txtGenre.Text = _film.Genre;
            txtDuration.Text = _film.Duration.ToString();
            txtAge.Text = _film.AgeRestriction;
            txtDescription.Text = _film.Description;
            if (_film.Rating < 1)
                numRating.Value = 1;
            else
                numRating.Value = _film.Rating;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название фильма!", "Ошибка");
                return;
            }

            // Проверка длительности
            if (!int.TryParse(txtDuration.Text, out int duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность!", "Ошибка");
                return;
            }

            if (_film == null)
                _film = new Films();

            _film.Title = txtTitle.Text.Trim();
            _film.Genre = txtGenre.Text.Trim();
            _film.Duration = duration;
            _film.AgeRestriction = txtAge.Text.Trim();
            _film.Description = txtDescription.Text.Trim();
            _film.Rating = (int)numRating.Value;

            if (_film.Id == 0)
                FilmRepository.AddFilm(_film);
            else
                FilmRepository.UpdateFilm(_film);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
