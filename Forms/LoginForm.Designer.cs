namespace Cinema.Forms
{
    partial class LoginForm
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
            this.pictureCaptcha = new System.Windows.Forms.PictureBox();
            this.textCaptcha = new System.Windows.Forms.TextBox();
            this.buttonMainForm = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textPassword = new System.Windows.Forms.TextBox();
            this.textLogin = new System.Windows.Forms.TextBox();
            this.buttonRegisterForm = new System.Windows.Forms.Button();
            this.labelPassword = new System.Windows.Forms.Label();
            this.labelLogin = new System.Windows.Forms.Label();
            this.labelBlockWarning = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureCaptcha)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureCaptcha
            // 
            this.pictureCaptcha.Location = new System.Drawing.Point(282, 142);
            this.pictureCaptcha.Name = "pictureCaptcha";
            this.pictureCaptcha.Size = new System.Drawing.Size(257, 83);
            this.pictureCaptcha.TabIndex = 0;
            this.pictureCaptcha.TabStop = false;
            // 
            // textCaptcha
            // 
            this.textCaptcha.Location = new System.Drawing.Point(248, 254);
            this.textCaptcha.Multiline = true;
            this.textCaptcha.Name = "textCaptcha";
            this.textCaptcha.Size = new System.Drawing.Size(313, 31);
            this.textCaptcha.TabIndex = 1;
            // 
            // buttonMainForm
            // 
            this.buttonMainForm.Location = new System.Drawing.Point(361, 312);
            this.buttonMainForm.Name = "buttonMainForm";
            this.buttonMainForm.Size = new System.Drawing.Size(75, 23);
            this.buttonMainForm.TabIndex = 2;
            this.buttonMainForm.Text = "Вход";
            this.buttonMainForm.UseVisualStyleBackColor = true;
            this.buttonMainForm.Click += new System.EventHandler(this.buttonMainForm_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(137, 269);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Код с картинки";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // textPassword
            // 
            this.textPassword.Location = new System.Drawing.Point(295, 105);
            this.textPassword.Name = "textPassword";
            this.textPassword.Size = new System.Drawing.Size(244, 22);
            this.textPassword.TabIndex = 4;
            this.textPassword.TextChanged += new System.EventHandler(this.textPassword_TextChanged);
            // 
            // textLogin
            // 
            this.textLogin.Location = new System.Drawing.Point(295, 48);
            this.textLogin.Name = "textLogin";
            this.textLogin.Size = new System.Drawing.Size(244, 22);
            this.textLogin.TabIndex = 5;
            this.textLogin.TextChanged += new System.EventHandler(this.textLogin_TextChanged);
            // 
            // buttonRegisterForm
            // 
            this.buttonRegisterForm.Location = new System.Drawing.Point(698, 2);
            this.buttonRegisterForm.Name = "buttonRegisterForm";
            this.buttonRegisterForm.Size = new System.Drawing.Size(102, 26);
            this.buttonRegisterForm.TabIndex = 6;
            this.buttonRegisterForm.Text = "Регистрация";
            this.buttonRegisterForm.UseVisualStyleBackColor = true;
            this.buttonRegisterForm.Click += new System.EventHandler(this.buttonRegisterForm_Click);
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Location = new System.Drawing.Point(233, 111);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(56, 16);
            this.labelPassword.TabIndex = 7;
            this.labelPassword.Text = "Пароль";
            // 
            // labelLogin
            // 
            this.labelLogin.AutoSize = true;
            this.labelLogin.Location = new System.Drawing.Point(245, 54);
            this.labelLogin.Name = "labelLogin";
            this.labelLogin.Size = new System.Drawing.Size(46, 16);
            this.labelLogin.TabIndex = 8;
            this.labelLogin.Text = "Логин";
            this.labelLogin.Click += new System.EventHandler(this.labelLogin_Click);
            // 
            // labelBlockWarning
            // 
            this.labelBlockWarning.AutoSize = true;
            this.labelBlockWarning.ForeColor = System.Drawing.Color.Red;
            this.labelBlockWarning.Location = new System.Drawing.Point(292, 359);
            this.labelBlockWarning.Name = "labelBlockWarning";
            this.labelBlockWarning.Size = new System.Drawing.Size(44, 16);
            this.labelBlockWarning.TabIndex = 9;
            this.labelBlockWarning.Text = "label2";
            this.labelBlockWarning.Visible = false;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelBlockWarning);
            this.Controls.Add(this.labelLogin);
            this.Controls.Add(this.labelPassword);
            this.Controls.Add(this.buttonRegisterForm);
            this.Controls.Add(this.textLogin);
            this.Controls.Add(this.textPassword);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonMainForm);
            this.Controls.Add(this.textCaptcha);
            this.Controls.Add(this.pictureCaptcha);
            this.Name = "LoginForm";
            this.Text = "LoginForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LoginForm_FormClosing);
            this.Load += new System.EventHandler(this.LoginForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureCaptcha)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureCaptcha;
        private System.Windows.Forms.TextBox textCaptcha;
        private System.Windows.Forms.Button buttonMainForm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textPassword;
        private System.Windows.Forms.TextBox textLogin;
        private System.Windows.Forms.Button buttonRegisterForm;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Label labelLogin;
        private System.Windows.Forms.Label labelBlockWarning;
    }
}