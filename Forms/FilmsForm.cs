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

namespace Cinema.Forms
{
    public partial class FilmsForm : Form
    {
        private DataGridView dgvFilms;
        private Button btnAdd, btnEdit, btnDelete, btnRefresh;

        public FilmsForm()
        {
            this.Text = "Управление фильмами";
            this.Size = new Size(750, 500);
            this.StartPosition = FormStartPosition.CenterParent;

            dgvFilms = new DataGridView();
            dgvFilms.Dock = DockStyle.Fill;
            dgvFilms.ReadOnly = true;
            dgvFilms.AllowUserToAddRows = false;
            dgvFilms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFilms.MultiSelect = false;

            Panel panel = new Panel();
            panel.Height = 50;
            panel.Dock = DockStyle.Top;

            btnAdd = new Button() { Text = "➕ Добавить", Location = new Point(10, 10), Size = new Size(100, 30) };
            btnEdit = new Button() { Text = "✏️ Изменить", Location = new Point(120, 10), Size = new Size(100, 30) };
            btnDelete = new Button() { Text = "🗑️ Удалить", Location = new Point(230, 10), Size = new Size(100, 30) };
            btnRefresh = new Button() { Text = "🔄 Обновить", Location = new Point(340, 10), Size = new Size(100, 30) };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadFilms();

            panel.Controls.Add(btnAdd);
            panel.Controls.Add(btnEdit);
            panel.Controls.Add(btnDelete);
            panel.Controls.Add(btnRefresh);

            this.Controls.Add(dgvFilms);
            this.Controls.Add(panel);

            LoadFilms();
        }

        private void LoadFilms()
        {
            var films = FilmRepository.GetAllFilms();
            dgvFilms.DataSource = null;
            dgvFilms.DataSource = films;

            if (dgvFilms.Columns["Id"] != null)
                dgvFilms.Columns["Id"].HeaderText = "ID";
            if (dgvFilms.Columns["Title"] != null)
                dgvFilms.Columns["Title"].HeaderText = "Название";
            if (dgvFilms.Columns["Genre"] != null)
                dgvFilms.Columns["Genre"].HeaderText = "Жанр";
            if (dgvFilms.Columns["Duration"] != null)
                dgvFilms.Columns["Duration"].HeaderText = "Длительность (мин)";
            if (dgvFilms.Columns["AgeRestriction"] != null)
                dgvFilms.Columns["AgeRestriction"].HeaderText = "Возраст";
            if (dgvFilms.Columns["Description"] != null)
                dgvFilms.Columns["Description"].HeaderText = "Описание";
            if (dgvFilms.Columns["Rating"] != null)
                dgvFilms.Columns["Rating"].HeaderText = "Рейтинг";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var editForm = new FilmEditForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadFilms();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvFilms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите фильм!", "Внимание");
                return;
            }

            int id = (int)dgvFilms.SelectedRows[0].Cells["Id"].Value;
            var film = FilmRepository.GetFilmById(id);

            var editForm = new FilmEditForm(film);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadFilms();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFilms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите фильм!", "Внимание");
                return;
            }

            string title = dgvFilms.SelectedRows[0].Cells["Title"].Value.ToString();
            var result = MessageBox.Show($"Удалить \"{title}\"?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int id = (int)dgvFilms.SelectedRows[0].Cells["Id"].Value;
                FilmRepository.DeleteFilm(id);
                LoadFilms();
            }
        }
    }
}
