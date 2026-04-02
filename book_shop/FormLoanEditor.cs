using book_shop.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace book_shop
{
    public partial class FormLoanEditor : Form
    {
        private int? _loanId = null;

        public FormLoanEditor()
        {
            InitializeComponent();
            this.Text = "Новая выдача";
            LoadComboBoxes();
            // Устанавливаем даты по умолчанию
            dateLoan.Value = DateTime.Today;
            dateDue.Value = DateTime.Today.AddDays(14);
        }

        public FormLoanEditor(int loanId) : this()
        {
            _loanId = loanId;
            this.Text = "Редактирование выдачи";
            LoadLoanData();
        }

        private void LoadComboBoxes()
        {
            using (var db = new BookShopContext())
            {
                // Загружаем пользователей
                comboUser.DataSource = db.Users.ToList();
                comboUser.DisplayMember = "FullName"; // Что показываем
                comboUser.ValueMember = "UserId";     // Что сохраняем

                // Загружаем книги
                comboBook.DataSource = db.Books.Include(b => b.Author).ToList();
                comboBook.DisplayMember = "Title";    // Показываем название
                comboBook.ValueMember = "BookId";

                // Загружаем статусы
                comboStatus.DataSource = db.LoanStatuses.ToList();
                comboStatus.DisplayMember = "StatusName";
                comboStatus.ValueMember = "StatusId";
            }
        }

        private void LoadLoanData()
        {
            using (var db = new BookShopContext())
            {
                var loan = db.BookLoans.Find(_loanId);
                if (loan == null)
                {
                    MessageBox.Show("Запись не найдена!");
                    this.Close();
                    return;
                }

                comboUser.SelectedValue = loan.UserId;
                comboBook.SelectedValue = loan.BookId;
                comboStatus.SelectedValue = loan.StatusId;

                // Конвертация DateOnly в DateTime для DateTimePicker
                dateLoan.Value = loan.LoanDate.ToDateTime(TimeOnly.MinValue);
                dateDue.Value = loan.DueDate.ToDateTime(TimeOnly.MinValue);

                if (loan.ReturnDate.HasValue)
                {
                    checkReturned.Checked = true;
                    dateReturn.Value = loan.ReturnDate.Value.ToDateTime(TimeOnly.MinValue);
                }
                else
                {
                    checkReturned.Checked = false;
                    dateReturn.Enabled = false;
                }
            }
        }

        private void checkReturned_CheckedChanged(object sender, EventArgs e)
        {
            dateReturn.Enabled = checkReturned.Checked;
            if (!checkReturned.Checked)
            {
                // Если галочка снята, можно сбросить дату возврата
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using (var db = new BookShopContext())
            {
                BookLoan loan;
                if (_loanId == null)
                {
                    loan = new BookLoan();
                    db.BookLoans.Add(loan);
                }
                else
                {
                    loan = db.BookLoans.Find(_loanId);
                    if (loan == null) return;
                }

                loan.UserId = (int)comboUser.SelectedValue;
                loan.BookId = (int)comboBook.SelectedValue;
                loan.StatusId = (int)comboStatus.SelectedValue;

                // Конвертация DateTime из пикеров в DateOnly для БД
                loan.LoanDate = DateOnly.FromDateTime(dateLoan.Value);
                loan.DueDate = DateOnly.FromDateTime(dateDue.Value);

                if (checkReturned.Checked)
                {
                    loan.ReturnDate = DateOnly.FromDateTime(dateReturn.Value);
                }
                else
                {
                    loan.ReturnDate = null;
                }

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