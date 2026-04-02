namespace book_shop
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelLogin = new Label();
            textBoxLogin = new TextBox();
            buttonEnter = new Button();
            buttonGuest = new Button();
            textBoxPassword = new TextBox();
            labelPassword = new Label();
            SuspendLayout();
            // 
            // labelLogin
            // 
            labelLogin.AutoSize = true;
            labelLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelLogin.Location = new Point(140, 79);
            labelLogin.Name = "labelLogin";
            labelLogin.Size = new Size(116, 21);
            labelLogin.TabIndex = 0;
            labelLogin.Text = "Введите логин:";
            // 
            // textBoxLogin
            // 
            textBoxLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxLogin.Location = new Point(148, 103);
            textBoxLogin.Name = "textBoxLogin";
            textBoxLogin.Size = new Size(100, 29);
            textBoxLogin.TabIndex = 1;
            // 
            // buttonEnter
            // 
            buttonEnter.BackColor = Color.FromArgb(74, 111, 165);
            buttonEnter.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonEnter.Location = new Point(154, 232);
            buttonEnter.Name = "buttonEnter";
            buttonEnter.Size = new Size(88, 30);
            buttonEnter.TabIndex = 2;
            buttonEnter.Text = "Войти";
            buttonEnter.UseVisualStyleBackColor = false;
            buttonEnter.Click += buttonEnter_Click;
            // 
            // buttonGuest
            // 
            buttonGuest.BackColor = Color.FromArgb(74, 111, 165);
            buttonGuest.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonGuest.Location = new Point(125, 268);
            buttonGuest.Name = "buttonGuest";
            buttonGuest.Size = new Size(147, 31);
            buttonGuest.TabIndex = 3;
            buttonGuest.Text = "Войти как гость";
            buttonGuest.UseVisualStyleBackColor = false;
            buttonGuest.Click += buttonGuest_Click;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxPassword.Location = new Point(148, 172);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '*';
            textBoxPassword.Size = new Size(100, 29);
            textBoxPassword.TabIndex = 5;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelPassword.Location = new Point(134, 148);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(128, 21);
            labelPassword.TabIndex = 4;
            labelPassword.Text = "Введите Пароль:";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(392, 355);
            Controls.Add(textBoxPassword);
            Controls.Add(labelPassword);
            Controls.Add(buttonGuest);
            Controls.Add(buttonEnter);
            Controls.Add(textBoxLogin);
            Controls.Add(labelLogin);
            Name = "FormLogin";
            Text = "FormLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelLogin;
        private TextBox textBoxLogin;
        private Button buttonEnter;
        private Button buttonGuest;
        private TextBox textBoxPassword;
        private Label labelPassword;
    }
}
