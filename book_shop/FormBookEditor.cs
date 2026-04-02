using book_shop.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace book_shop
{
    public partial class FormBookEditor : Form
    {
        private int? _bookId = null; // ID книги, если редактируем

        public FormBookEditor()
        {
            InitializeComponent();
            this.Text = "Добавление книги";
            LoadComboBoxes();
        }

        // Конструктор для редактирования (принимает ID книги)
        public FormBookEditor(int bookId) : this()
        {
            _bookId = bookId;
            this.Text = "Редактирование книги";
            LoadBookData();
        }

        // Загрузка данных в выпадающие списки
        private void LoadComboBoxes()
        {
            using (var db = new BookShopContext())
            {
                // Привязываем данные к ComboBox
                // DisplayMember - что видим, ValueMember - что сохраняем в ID
                comboBoxAuthor.DataSource = db.Authors.ToList();
                comboBoxAuthor.DisplayMember = "AuthorName";
                comboBoxAuthor.ValueMember = "AuthorId";

                comboBoxGenre.DataSource = db.Genres.ToList();
                comboBoxGenre.DisplayMember = "GenreName";
                comboBoxGenre.ValueMember = "GenreId";

                comboBoxPublisher.DataSource = db.Publishers.ToList();
                comboBoxPublisher.DisplayMember = "PublisherName";
                comboBoxPublisher.ValueMember = "PublisherId";
            }
        }

        // Загрузка данных книги для редактирования
        private void LoadBookData()
        {
            using (var db = new BookShopContext())
            {
                var book = db.Books.Find(_bookId);
                if (book == null)
                {
                    MessageBox.Show("Книга не найдена!");
                    this.Close();
                    return;
                }

                textBoxISBN.Text = book.Isbn;
                textBoxTitle.Text = book.Title;
                numericYear.Value = book.PublicationYear ?? 2000;
                numericPages.Value = book.PageCount ?? 0;
                numericTotal.Value = book.TotalCopies ?? 0;
                numericAvailable.Value = book.AvailableCopies ?? 0;
                textBoxAnnotation.Text = book.Annotation;

                // Выставляем выбор в ComboBox
                comboBoxAuthor.SelectedValue = book.AuthorId;
                comboBoxGenre.SelectedValue = book.GenreId;
                comboBoxPublisher.SelectedValue = book.PublisherId;
            }
        }

        // Кнопка Сохранить
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text) || string.IsNullOrWhiteSpace(textBoxISBN.Text))
            {
                MessageBox.Show("Название и ISBN обязательны для заполнения.");
                return;
            }

            using (var db = new BookShopContext())
            {
                Book book;

                if (_bookId == null)
                {
                    // Создание новой
                    book = new Book();
                    db.Books.Add(book);
                }
                else
                {
                    // Редактирование существующей
                    book = db.Books.Find(_bookId);
                    if (book == null) return;
                }

                // Заполняем поля
                book.Isbn = textBoxISBN.Text;
                book.Title = textBoxTitle.Text;
                book.AuthorId = (int)comboBoxAuthor.SelectedValue;
                book.GenreId = (int)comboBoxGenre.SelectedValue;
                book.PublisherId = (int)comboBoxPublisher.SelectedValue;
                book.PublicationYear = (int?)numericYear.Value;
                book.PageCount = (int?)numericPages.Value;
                book.TotalCopies = (int?)numericTotal.Value;
                book.AvailableCopies = (int?)numericAvailable.Value;
                book.Annotation = textBoxAnnotation.Text;

                try
                {
                    db.SaveChanges();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}