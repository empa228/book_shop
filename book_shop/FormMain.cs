using book_shop.Models;
using book_shop.Properties;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace book_shop
{
    public partial class FormMain : Form
    {
        public Users CurrentUser { get; private set; }
        public bool IsGuest { get; private set; }
        public FormMain(Users user, bool guest)
        {
            InitializeComponent();

            var colPhoto = new DataGridViewImageColumn();
            colPhoto.Name = "colPhoto";
            colPhoto.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colPhoto.Width = 200;
            colPhoto.FillWeight = 30;

            var colInfo = new DataGridViewTextBoxColumn();
            colInfo.Name = "colInfo";
            colInfo.Width = 500;
            colInfo.FillWeight = 120;
            colInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            dataGridViewBooks.Columns.AddRange(
            [
                colPhoto, colInfo
            ]);

            CurrentUser = user;
            IsGuest = guest;

            labelUser.Text = IsGuest ? "Гость" : CurrentUser.FullName;

            Loadbooks();
        }

        private void Loadbooks()
        {
            try
            {
                using (var db = new BookShopContext())
                {
                    var books = db.Books
                        .Include(i => i.Author)
                        .Include(i => i.Genre)
                        .Include(i => i.Publisher)
                        .ToList();

                    dataGridViewBooks.SuspendLayout();
                    dataGridViewBooks.Rows.Clear();

                    foreach (var book in books)
                    {
                        int rowIndex = dataGridViewBooks.Rows.Add();
                        var row = dataGridViewBooks.Rows[rowIndex];

                        row.Tag = book;

                        row.Cells["colPhoto"].Value = Resources.book_placeholder;
                        row.Cells["colInfo"].Value = FormatbookInfo(book);

                        ApplyRowStyles(row, book);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyRowStyles(DataGridViewRow row, Book book)
        {
            if (book.AvailableCopies <= 0)
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFCCCC");
                /*row.DefaultCellStyle.ForeColor = Color.White;*/
            }
            if (book.AvailableCopies > 0 && book.AvailableCopies <= 2)
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FFF3CD");
            }
        }

        private string FormatbookInfo(Book book)
        {
            return $"ISBN: {book.Isbn}" + Environment.NewLine +
                $"Название: {book.Title}" + Environment.NewLine +
                $"Автор: {book.Author.AuthorName}" + Environment.NewLine +
                $"Жанр: {book.Genre.GenreName}" + Environment.NewLine +
                $"Издательство: {book.Publisher.PublisherName}" + Environment.NewLine +
                $"Год издания: {book.PublicationYear}" + Environment.NewLine +
                $"Страниц: {book.PageCount}" + Environment.NewLine +
                $"Всего экземпляров: {book.TotalCopies}" + Environment.NewLine +
                $"Доступно: {book.AvailableCopies}" + Environment.NewLine +
                $"Аннотация: {book.Annotation}";
        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // --- КНОПКА ДОБАВИТЬ ---
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // Открываем форму редактирования без передачи книги (режим создания)
            using (var form = new FormBookEditor())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    Loadbooks(); // Обновляем список
                }
            }
        }

        // --- КНОПКА РЕДАКТИРОВАТЬ ---
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            // Используем CurrentRow - это строка, где сейчас стоит курсор
            // Проверяем, что это не пустая строка (последняя строка для ввода)
            if (dataGridViewBooks.CurrentRow == null || dataGridViewBooks.CurrentRow.Index == -1)
            {
                MessageBox.Show("Выберите книгу для редактирования.");
                return;
            }

            var selectedBook = dataGridViewBooks.CurrentRow.Tag as Book;
            if (selectedBook == null) return;

            using (var form = new FormBookEditor(selectedBook.BookId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    Loadbooks();
                }
            }
        }

        // --- КНОПКА УДАЛИТЬ ---
        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.CurrentRow == null || dataGridViewBooks.CurrentRow.Index == -1)
            {
                MessageBox.Show("Выберите книгу для удаления.");
                return;
            }

            var selectedBook = dataGridViewBooks.CurrentRow.Tag as Book;
            if (selectedBook == null) return;

            var result = MessageBox.Show($"Удалить книгу '{selectedBook.Title}'?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var db = new BookShopContext())
                    {
                        var bookToDelete = db.Books.Find(selectedBook.BookId);
                        if (bookToDelete != null)
                        {
                            db.Books.Remove(bookToDelete);
                            db.SaveChanges();
                        }
                    }
                    Loadbooks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void buttonSwitch_Click(object sender, EventArgs e)
        {
            // 1. Скрываем текущую форму
            this.Hide();

            // 2. Создаем и открываем форму выдач
            using (var form = new FormLoan(CurrentUser, IsGuest))
            {
                form.ShowDialog();
            }

            // 3. Когда форму выдач закроют, снова показываем текущую
            this.Show();

            // 4. Обновляем данные, чтобы увидеть изменения 
            // (например, если количество книг изменилось из-за выдачи)
            Loadbooks();
        }
    }
}
