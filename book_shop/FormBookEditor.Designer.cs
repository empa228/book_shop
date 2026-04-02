namespace book_shop
{
    partial class FormBookEditor
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            textBoxISBN = new TextBox();
            label2 = new Label();
            textBoxTitle = new TextBox();
            label3 = new Label();
            comboBoxAuthor = new ComboBox();
            label4 = new Label();
            comboBoxGenre = new ComboBox();
            label5 = new Label();
            comboBoxPublisher = new ComboBox();
            label6 = new Label();
            numericYear = new NumericUpDown();
            label7 = new Label();
            numericPages = new NumericUpDown();
            label8 = new Label();
            numericTotal = new NumericUpDown();
            label9 = new Label();
            numericAvailable = new NumericUpDown();
            label10 = new Label();
            textBoxAnnotation = new TextBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numericYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPages).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericTotal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericAvailable).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(35, 15);
            label1.TabIndex = 0;
            label1.Text = "ISBN:";
            // 
            // textBoxISBN
            // 
            textBoxISBN.Location = new Point(100, 12);
            textBoxISBN.Name = "textBoxISBN";
            textBoxISBN.Size = new Size(200, 23);
            textBoxISBN.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 44);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 2;
            label2.Text = "Название:";
            // 
            // textBoxTitle
            // 
            textBoxTitle.Location = new Point(100, 41);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(200, 23);
            textBoxTitle.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 73);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 4;
            label3.Text = "Автор:";
            // 
            // comboBoxAuthor
            // 
            comboBoxAuthor.FormattingEnabled = true;
            comboBoxAuthor.Location = new Point(100, 70);
            comboBoxAuthor.Name = "comboBoxAuthor";
            comboBoxAuthor.Size = new Size(200, 23);
            comboBoxAuthor.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 102);
            label4.Name = "label4";
            label4.Size = new Size(41, 15);
            label4.TabIndex = 6;
            label4.Text = "Жанр:";
            // 
            // comboBoxGenre
            // 
            comboBoxGenre.FormattingEnabled = true;
            comboBoxGenre.Location = new Point(100, 99);
            comboBoxGenre.Name = "comboBoxGenre";
            comboBoxGenre.Size = new Size(200, 23);
            comboBoxGenre.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 131);
            label5.Name = "label5";
            label5.Size = new Size(84, 15);
            label5.TabIndex = 8;
            label5.Text = "Издательство:";
            // 
            // comboBoxPublisher
            // 
            comboBoxPublisher.FormattingEnabled = true;
            comboBoxPublisher.Location = new Point(100, 128);
            comboBoxPublisher.Name = "comboBoxPublisher";
            comboBoxPublisher.Size = new Size(200, 23);
            comboBoxPublisher.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 160);
            label6.Name = "label6";
            label6.Size = new Size(29, 15);
            label6.TabIndex = 10;
            label6.Text = "Год:";
            // 
            // numericYear
            // 
            numericYear.Location = new Point(100, 157);
            numericYear.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numericYear.Minimum = new decimal(new int[] { 1800, 0, 0, 0 });
            numericYear.Name = "numericYear";
            numericYear.Size = new Size(100, 23);
            numericYear.TabIndex = 11;
            numericYear.Value = new decimal(new int[] { 2023, 0, 0, 0 });
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 189);
            label7.Name = "label7";
            label7.Size = new Size(57, 15);
            label7.TabIndex = 12;
            label7.Text = "Страниц:";
            // 
            // numericPages
            // 
            numericPages.Location = new Point(100, 186);
            numericPages.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericPages.Name = "numericPages";
            numericPages.Size = new Size(100, 23);
            numericPages.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 218);
            label8.Name = "label8";
            label8.Size = new Size(64, 15);
            label8.TabIndex = 14;
            label8.Text = "Всего экз.:";
            // 
            // numericTotal
            // 
            numericTotal.Location = new Point(100, 215);
            numericTotal.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericTotal.Name = "numericTotal";
            numericTotal.Size = new Size(100, 23);
            numericTotal.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(12, 247);
            label9.Name = "label9";
            label9.Size = new Size(63, 15);
            label9.TabIndex = 16;
            label9.Text = "Доступно:";
            // 
            // numericAvailable
            // 
            numericAvailable.Location = new Point(100, 244);
            numericAvailable.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericAvailable.Name = "numericAvailable";
            numericAvailable.Size = new Size(100, 23);
            numericAvailable.TabIndex = 17;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(330, 15);
            label10.Name = "label10";
            label10.Size = new Size(70, 15);
            label10.TabIndex = 18;
            label10.Text = "Аннотация:";
            // 
            // textBoxAnnotation
            // 
            textBoxAnnotation.Location = new Point(330, 41);
            textBoxAnnotation.Multiline = true;
            textBoxAnnotation.Name = "textBoxAnnotation";
            textBoxAnnotation.ScrollBars = ScrollBars.Vertical;
            textBoxAnnotation.Size = new Size(300, 200);
            textBoxAnnotation.TabIndex = 19;
            // 
            // buttonSave
            // 
            buttonSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonSave.Location = new Point(460, 280);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 30);
            buttonSave.TabIndex = 20;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonCancel.Location = new Point(555, 280);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(75, 30);
            buttonCancel.TabIndex = 21;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormBookEditor
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(652, 322);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxAnnotation);
            Controls.Add(label10);
            Controls.Add(numericAvailable);
            Controls.Add(label9);
            Controls.Add(numericTotal);
            Controls.Add(label8);
            Controls.Add(numericPages);
            Controls.Add(label7);
            Controls.Add(numericYear);
            Controls.Add(label6);
            Controls.Add(comboBoxPublisher);
            Controls.Add(label5);
            Controls.Add(comboBoxGenre);
            Controls.Add(label4);
            Controls.Add(comboBoxAuthor);
            Controls.Add(label3);
            Controls.Add(textBoxTitle);
            Controls.Add(label2);
            Controls.Add(textBoxISBN);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBookEditor";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Редактор книги";
            ((System.ComponentModel.ISupportInitialize)numericYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPages).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericTotal).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericAvailable).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxISBN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxTitle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox comboBoxAuthor;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBoxGenre;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox comboBoxPublisher;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericYear;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericPages;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericTotal;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numericAvailable;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBoxAnnotation;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancel;
    }
}