#nullable disable
using System;
using System.Data;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class LibraryForm : Form
    {
        private LibraryDB db;

        public LibraryForm()
        {
            InitializeComponent();
            db = new LibraryDB();
        }

        private void LibraryForm_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void LoadBooks()
        {
            dataGridView1.DataSource = db.GetAllBooks();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
                dataGridView1.DataSource = db.GetAllBooks();
            else
                dataGridView1.DataSource = db.SearchBooks(keyword);
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
                string status = dataGridView1.SelectedRows[0].Cells["Статус"].Value.ToString();

                if (status == "Арендована")
                {
                    MessageBox.Show("Эта книга уже арендована!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    db.RentBook(id);
                    MessageBox.Show("Книга успешно арендована!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                }
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Id"].Value);
                string status = dataGridView1.SelectedRows[0].Cells["Статус"].Value.ToString();

                if (status == "Доступна")
                {
                    MessageBox.Show("Эта книга и так свободна!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    db.ReturnBook(id);
                    MessageBox.Show("Книга возвращена в библиотеку!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                }
            }
        }
    }
}