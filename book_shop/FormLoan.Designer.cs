namespace book_shop
{
    partial class FormLoan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTop = new Panel();
            label1 = new Label();
            button1 = new Button();
            buttonSwitch = new Button();
            buttonExit = new Button();
            labelUser = new Label();
            buttonDel = new Button();
            buttonEdit = new Button();
            buttonAdd = new Button();
            panelFill = new Panel();
            dataGridViewLoans = new DataGridView();
            panelTop.SuspendLayout();
            panelFill.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLoans).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(label1);
            panelTop.Controls.Add(button1);
            panelTop.Controls.Add(buttonSwitch);
            panelTop.Controls.Add(buttonExit);
            panelTop.Controls.Add(labelUser);
            panelTop.Controls.Add(buttonDel);
            panelTop.Controls.Add(buttonEdit);
            panelTop.Controls.Add(buttonAdd);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(937, 56);
            panelTop.TabIndex = 2;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(720, 24);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 7;
            label1.Text = "Пользователь";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(74, 111, 165);
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(810, 12);
            button1.Name = "button1";
            button1.Size = new Size(115, 34);
            button1.TabIndex = 6;
            button1.Text = "Выйти";
            button1.UseVisualStyleBackColor = false;
            // 
            // buttonSwitch
            // 
            buttonSwitch.BackColor = Color.FromArgb(74, 111, 165);
            buttonSwitch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSwitch.Location = new Point(375, 12);
            buttonSwitch.Name = "buttonSwitch";
            buttonSwitch.Size = new Size(166, 34);
            buttonSwitch.TabIndex = 5;
            buttonSwitch.Text = "Сменить таблицу";
            buttonSwitch.UseVisualStyleBackColor = false;
            buttonSwitch.Click += buttonSwitch_Click;
            // 
            // buttonExit
            // 
            buttonExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonExit.BackColor = Color.FromArgb(74, 111, 165);
            buttonExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonExit.Location = new Point(1547, 12);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(115, 34);
            buttonExit.TabIndex = 4;
            buttonExit.Text = "Выйти";
            buttonExit.UseVisualStyleBackColor = false;
            // 
            // labelUser
            // 
            labelUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelUser.AutoSize = true;
            labelUser.Location = new Point(1457, 24);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(84, 15);
            labelUser.TabIndex = 3;
            labelUser.Text = "Пользователь";
            // 
            // buttonDel
            // 
            buttonDel.BackColor = Color.FromArgb(74, 111, 165);
            buttonDel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDel.Location = new Point(254, 12);
            buttonDel.Name = "buttonDel";
            buttonDel.Size = new Size(115, 34);
            buttonDel.TabIndex = 2;
            buttonDel.Text = "Удалить";
            buttonDel.UseVisualStyleBackColor = false;
            // 
            // buttonEdit
            // 
            buttonEdit.BackColor = Color.FromArgb(74, 111, 165);
            buttonEdit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonEdit.Location = new Point(133, 12);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Size = new Size(115, 34);
            buttonEdit.TabIndex = 1;
            buttonEdit.Text = "Изменить";
            buttonEdit.UseVisualStyleBackColor = false;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.FromArgb(74, 111, 165);
            buttonAdd.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonAdd.Location = new Point(12, 12);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(115, 34);
            buttonAdd.TabIndex = 0;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = false;
            // 
            // panelFill
            // 
            panelFill.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelFill.AutoSize = true;
            panelFill.Controls.Add(dataGridViewLoans);
            panelFill.Location = new Point(0, 56);
            panelFill.Name = "panelFill";
            panelFill.Padding = new Padding(10);
            panelFill.Size = new Size(937, 447);
            panelFill.TabIndex = 3;
            // 
            // dataGridViewLoans
            // 
            dataGridViewLoans.AllowUserToAddRows = false;
            dataGridViewLoans.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewLoans.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewLoans.BackgroundColor = Color.White;
            dataGridViewLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLoans.Location = new Point(20, 20);
            dataGridViewLoans.Name = "dataGridViewLoans";
            dataGridViewLoans.Size = new Size(1634, 754);
            dataGridViewLoans.TabIndex = 0;
            // 
            // FormLoan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(937, 503);
            Controls.Add(panelTop);
            Controls.Add(panelFill);
            Name = "FormLoan";
            Text = "FormLoan";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelFill.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewLoans).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTop;
        private Button buttonSwitch;
        private Button buttonExit;
        private Label labelUser;
        private Button buttonDel;
        private Button buttonEdit;
        private Button buttonAdd;
        private Panel panelFill;
        private DataGridView dataGridViewLoans;
        private Button button1;
        private Label label1;
    }
}