using System.Reflection.PortableExecutable;

namespace PresentationLayer
{
    partial class Login
    {
        private Panel pnlHeader;
        private Panel pnlLogin;
        private Panel pnlButtons;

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
            statusStrip1 = new StatusStrip();
            lblLogin = new Label();
            txtUserName = new TextBox();
            lblLoginEmail = new Label();
            lblLoginPassword = new Label();
            txtPassword = new TextBox();
            btnSubmit = new Button();
            btnClearForm = new Button();
            btnReturn = new Button();
            btnResetPassword = new Button();
            pnlHeader = new Panel();
            pnlLogin = new Panel();
            pnlButtons = new Panel();
            pnlHeader.SuspendLayout();
            pnlLogin.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Location = new Point(0, 458);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblLogin
            // 
            lblLogin.AutoSize = true;
            lblLogin.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogin.Location = new Point(218, 20);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(382, 50);
            lblLogin.TabIndex = 0;
            lblLogin.Text = "Patriot Thanks Login";
            lblLogin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtUserName
            // 
            txtUserName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserName.Location = new Point(260, 40);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(290, 34);
            txtUserName.TabIndex = 1;
            // 
            // lblLoginEmail
            // 
            lblLoginEmail.AutoSize = true;
            lblLoginEmail.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoginEmail.Location = new Point(20, 40);
            lblLoginEmail.Name = "lblLoginEmail";
            lblLoginEmail.Size = new Size(273, 28);
            lblLoginEmail.TabIndex = 0;
            lblLoginEmail.Text = "Username (email)";
            lblLoginEmail.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLoginPassword
            // 
            lblLoginPassword.AutoSize = true;
            lblLoginPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLoginPassword.Location = new Point(20, 90);
            lblLoginPassword.Name = "lblLoginPassword";
            lblLoginPassword.Size = new Size(206, 28);
            lblLoginPassword.TabIndex = 2;
            lblLoginPassword.Text = "Password";
            lblLoginPassword.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(260, 90);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(290, 34);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(20, 20);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(126, 79);
            btnSubmit.TabIndex = 0;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearForm.Location = new Point(156, 20);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(126, 79);
            btnClearForm.TabIndex = 1;
            btnClearForm.Text = "Clear Form";
            btnClearForm.UseVisualStyleBackColor = true;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // btnReturn
            // 
            btnReturn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.Location = new Point(428, 20);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(126, 79);
            btnReturn.TabIndex = 3;
            btnReturn.Text = "Return to\r\nPrevious Menu";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnResetPassword
            // 
            btnResetPassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResetPassword.Location = new Point(292, 20);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(126, 79);
            btnResetPassword.TabIndex = 2;
            btnResetPassword.Text = "Reset Password";
            btnResetPassword.UseVisualStyleBackColor = true;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblLogin);
            pnlHeader.Location = new Point(32, 20);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(736, 80);
            pnlHeader.TabIndex = 0;
            // 
            // pnlLogin
            // 
            pnlLogin.BorderStyle = BorderStyle.FixedSingle;
            pnlLogin.Controls.Add(lblLoginEmail);
            pnlLogin.Controls.Add(txtUserName);
            pnlLogin.Controls.Add(lblLoginPassword);
            pnlLogin.Controls.Add(txtPassword);
            pnlLogin.Location = new Point(114, 120);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(572, 160);
            pnlLogin.TabIndex = 1;
            // 
            // pnlButtons
            // 
            pnlButtons.BorderStyle = BorderStyle.FixedSingle;
            pnlButtons.Controls.Add(btnSubmit);
            pnlButtons.Controls.Add(btnClearForm);
            pnlButtons.Controls.Add(btnResetPassword);
            pnlButtons.Controls.Add(btnReturn);
            pnlButtons.Location = new Point(114, 300);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(572, 120);
            pnlButtons.TabIndex = 2;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 480);
            Controls.Add(pnlHeader);
            Controls.Add(pnlLogin);
            Controls.Add(pnlButtons);
            Controls.Add(statusStrip1);
            Name = "Login";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Login";
            this.AcceptButton = btnSubmit;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private Label lblLogin;
        private TextBox txtUserName;
        private Label lblLoginEmail;
        private Label lblLoginPassword;
        private TextBox txtPassword;
        private Button btnSubmit;
        private Button btnClearForm;
        private Button btnReturn;
        private Button btnResetPassword;
    }
}