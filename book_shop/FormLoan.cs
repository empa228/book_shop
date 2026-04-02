using book_shop.Models;
using book_shop.Properties;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace book_shop
{
    public partial class FormLoan : Form
    {
        public Users CurrentUser { get; private set; }
        public bool IsGuest { get; private set; }

        public FormLoan(Users user, bool guest)
        {
            InitializeComponent();

            // --- ВАЖНО: Подписываем кнопку на событие клика ---
            // Если в Designer этого нет, добавьте эту строку вручную здесь:
            this.buttonSwitch.Click += new System.EventHandler(this.buttonSwitch_Click);
            // --------------------------------------------------

            var colPhoto = new DataGridViewImageColumn();
            colPhoto.Name = "colPhoto";
            colPhoto.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colPhoto.Width = 100;

            var colInfo = new DataGridViewTextBoxColumn();
            colInfo.Name = "colInfo";
            colInfo.HeaderText = "Информация о выдаче";
            colInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colInfo.FillWeight = 150;

            // Используем явную типизацию массива
            dataGridViewLoans.Columns.AddRange(new DataGridViewColumn[] { colPhoto, colInfo });

            CurrentUser = user;
            IsGuest = guest;
            labelUser.Text = IsGuest ? "Гость" : CurrentUser.FullName;

            LoadLoans(); // Убедитесь, что метод называется LoadLoans
        }

        private void LoadLoans()
        {
            try
            {
                using (var db = new BookShopContext())
                {
                    // Загружаем выдачи вместе с Книгой, Пользователем и Статусом
                    var loans = db.BookLoans
                        .Include(l => l.Book)
                            .ThenInclude(b => b.Author) // Подгружаем автора книги
                        .Include(l => l.User)
                        .Include(l => l.Status)
                        .ToList();

                    dataGridViewLoans.Rows.Clear();

                    foreach (var loan in loans)
                    {
                        int rowIndex = dataGridViewLoans.Rows.Add();
                        var row = dataGridViewLoans.Rows[rowIndex];

                        row.Tag = loan; // Сохраняем объект выдачи

                        // Фото книги (если есть) или заглушка
                        row.Cells["colPhoto"].Value = Resources.book_placeholder;

                        row.Cells["colInfo"].Value = FormatLoanInfo(loan);

                        ApplyRowStyles(row, loan);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRowStyles(DataGridViewRow row, BookLoan loan)
        {
            // Подсветка просроченных книг (если статус "На руках" и дата прошла)
            if (loan.Status.StatusName == "На руках" && loan.DueDate < DateOnly.FromDateTime(DateTime.Today))
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFCCCC"); // Красный
            }
            else if (loan.Status.StatusName == "Возвращена")
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#D4EDDA"); // Зеленый
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
            }
        }

        private string FormatLoanInfo(BookLoan loan)
        {
            // Формируем красивый текст
            return $"ID Выдачи: {loan.Id}" + Environment.NewLine +
                   $"Читатель: {loan.User.FullName} (ЛБ-{loan.User.LibraryCardNumber})" + Environment.NewLine +
                   $"Книга: {loan.Book.Title} ({loan.Book.Author?.AuthorName})" + Environment.NewLine +
                   $"Дата выдачи: {loan.LoanDate:dd.MM.yyyy}" + Environment.NewLine +
                   $"Вернуть до: {loan.DueDate:dd.MM.yyyy}" + Environment.NewLine +
                   $"Фактический возврат: {(loan.ReturnDate.HasValue ? loan.ReturnDate.Value.ToString("dd.MM.yyyy") : "-")}" + Environment.NewLine +
                   $"Статус: {loan.Status.StatusName}";
        }

        // --- КНОПКА ДОБАВИТЬ ---
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (var form = new FormLoanEditor())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadLoans();
                }
            }
        }

        // --- КНОПКА РЕДАКТИРОВАТЬ ---
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewLoans.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования.");
                return;
            }

            var selectedLoan = dataGridViewLoans.CurrentRow.Tag as BookLoan;
            if (selectedLoan == null) return;

            using (var form = new FormLoanEditor(selectedLoan.Id))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadLoans();
                }
            }
        }

        // --- КНОПКА УДАЛИТЬ ---
        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (dataGridViewLoans.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления.");
                return;
            }

            var selectedLoan = dataGridViewLoans.CurrentRow.Tag as BookLoan;
            if (selectedLoan == null) return;

            var result = MessageBox.Show($"Удалить запись о выдаче #{selectedLoan.Id}?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var db = new BookShopContext())
                    {
                        var loanToDelete = db.BookLoans.Find(selectedLoan.Id);
                        if (loanToDelete != null)
                        {
                            db.BookLoans.Remove(loanToDelete);
                            db.SaveChanges();
                        }
                    }
                    LoadLoans();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void buttonSwitch_Click(object sender, EventArgs e)
        {
            // 1. Скрываем текущую форму
            this.Hide();

            // 2. Создаем и открываем форму книг
            using (var form = new FormMain(CurrentUser, IsGuest))
            {
                form.ShowDialog();
            }

            // 3. Показываем текущую форму снова
            this.Show();

            // 4. Обновляем данные о выдачах
            LoadLoans();
        }
    }
}