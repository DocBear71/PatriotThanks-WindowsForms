namespace PresentationLayer
{
    partial class PasswordReset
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
            this.lblInstructions = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblToken = new System.Windows.Forms.Label();
            this.txtToken = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlPasswordRequirements = new System.Windows.Forms.Panel();
            this.lblPasswordRequirements = new System.Windows.Forms.Label();
            this.lblLengthRequirement = new System.Windows.Forms.Label();
            this.lblUppercaseRequirement = new System.Windows.Forms.Label();
            this.lblLowercaseRequirement = new System.Windows.Forms.Label();
            this.lblDigitRequirement = new System.Windows.Forms.Label();
            this.lblSpecialCharRequirement = new System.Windows.Forms.Label();
            this.pnlPasswordRequirements.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.Location = new System.Drawing.Point(12, 9);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(382, 17);
            this.lblInstructions.TabIndex = 0;
            this.lblInstructions.Text = "Please enter your email address to reset your password:";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(12, 50);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(82, 13);
            this.lblEmail.TabIndex = 1;
            this.lblEmail.Text = "Email Address:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(150, 47);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(250, 20);
            this.txtEmail.TabIndex = 2;
            // 
            // lblToken
            // 
            this.lblToken.AutoSize = true;
            this.lblToken.Location = new System.Drawing.Point(12, 50);
            this.lblToken.Name = "lblToken";
            this.lblToken.Size = new System.Drawing.Size(76, 13);
            this.lblToken.TabIndex = 3;
            this.lblToken.Text = "Reset Token:";
            this.lblToken.Visible = false;
            // 
            // txtToken
            // 
            this.txtToken.Location = new System.Drawing.Point(150, 47);
            this.txtToken.Name = "txtToken";
            this.txtToken.Size = new System.Drawing.Size(250, 20);
            this.txtToken.TabIndex = 4;
            this.txtToken.Visible = false;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Location = new System.Drawing.Point(12, 50);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(84, 13);
            this.lblNewPassword.TabIndex = 5;
            this.lblNewPassword.Text = "New Password:";
            this.lblNewPassword.Visible = false;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Location = new System.Drawing.Point(150, 47);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '*';
            this.txtNewPassword.Size = new System.Drawing.Size(250, 20);
            this.txtNewPassword.TabIndex = 6;
            this.txtNewPassword.Visible = false;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Location = new System.Drawing.Point(12, 80);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(104, 13);
            this.lblConfirmPassword.TabIndex = 7;
            this.lblConfirmPassword.Text = "Confirm Password:";
            this.lblConfirmPassword.Visible = false;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Location = new System.Drawing.Point(150, 77);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '*';
            this.txtConfirmPassword.Size = new System.Drawing.Size(250, 20);
            this.txtConfirmPassword.TabIndex = 8;
            this.txtConfirmPassword.Visible = false;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(150, 270);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(120, 23);
            this.btnSubmit.TabIndex = 9;
            this.btnSubmit.Text = "Request Reset Token";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(280, 270);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 23);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Return to Login";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // pnlPasswordRequirements
            // 
            this.pnlPasswordRequirements.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPasswordRequirements.Controls.Add(this.lblSpecialCharRequirement);
            this.pnlPasswordRequirements.Controls.Add(this.lblDigitRequirement);
            this.pnlPasswordRequirements.Controls.Add(this.lblLowercaseRequirement);
            this.pnlPasswordRequirements.Controls.Add(this.lblUppercaseRequirement);
            this.pnlPasswordRequirements.Controls.Add(this.lblLengthRequirement);
            this.pnlPasswordRequirements.Controls.Add(this.lblPasswordRequirements);
            this.pnlPasswordRequirements.Location = new System.Drawing.Point(150, 110);
            this.pnlPasswordRequirements.Name = "pnlPasswordRequirements";
            this.pnlPasswordRequirements.Size = new System.Drawing.Size(250, 150);
            this.pnlPasswordRequirements.TabIndex = 11;
            this.pnlPasswordRequirements.Visible = false;
            // 
            // lblPasswordRequirements
            // 
            this.lblPasswordRequirements.AutoSize = true;
            this.lblPasswordRequirements.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasswordRequirements.Location = new System.Drawing.Point(3, 5);
            this.lblPasswordRequirements.Name = "lblPasswordRequirements";
            this.lblPasswordRequirements.Size = new System.Drawing.Size(146, 13);
            this.lblPasswordRequirements.TabIndex = 0;
            this.lblPasswordRequirements.Text = "Password Requirements:";
            // 
            // lblLengthRequirement
            // 
            this.lblLengthRequirement.AutoSize = true;
            this.lblLengthRequirement.Location = new System.Drawing.Point(3, 30);
            this.lblLengthRequirement.Name = "lblLengthRequirement";
            this.lblLengthRequirement.Size = new System.Drawing.Size(126, 13);
            this.lblLengthRequirement.TabIndex = 1;
            this.lblLengthRequirement.Text = "✗ At least 8 characters";
            // 
            // lblUppercaseRequirement
            // 
            this.lblUppercaseRequirement.AutoSize = true;
            this.lblUppercaseRequirement.Location = new System.Drawing.Point(3, 50);
            this.lblUppercaseRequirement.Name = "lblUppercaseRequirement";
            this.lblUppercaseRequirement.Size = new System.Drawing.Size(155, 13);
            this.lblUppercaseRequirement.TabIndex = 2;
            this.lblUppercaseRequirement.Text = "✗ At least one uppercase letter";
            // 
            // lblLowercaseRequirement
            // 
            this.lblLowercaseRequirement.AutoSize = true;
            this.lblLowercaseRequirement.Location = new System.Drawing.Point(3, 70);
            this.lblLowercaseRequirement.Name = "lblLowercaseRequirement";
            this.lblLowercaseRequirement.Size = new System.Drawing.Size(153, 13);
            this.lblLowercaseRequirement.TabIndex = 3;
            this.lblLowercaseRequirement.Text = "✗ At least one lowercase letter";
            // 
            // lblDigitRequirement
            // 
            this.lblDigitRequirement.AutoSize = true;
            this.lblDigitRequirement.Location = new System.Drawing.Point(3, 90);
            this.lblDigitRequirement.Name = "lblDigitRequirement";
            this.lblDigitRequirement.Size = new System.Drawing.Size(118, 13);
            this.lblDigitRequirement.TabIndex = 4;
            this.lblDigitRequirement.Text = "✗ At least one number";
            // 
            // lblSpecialCharRequirement
            // 
            this.lblSpecialCharRequirement.AutoSize = true;
            this.lblSpecialCharRequirement.Location = new System.Drawing.Point(3, 110);
            this.lblSpecialCharRequirement.Name = "lblSpecialCharRequirement";
            this.lblSpecialCharRequirement.Size = new System.Drawing.Size(162, 13);
            this.lblSpecialCharRequirement.TabIndex = 5;
            this.lblSpecialCharRequirement.Text = "✗ At least one special character";
            // 
            // PasswordReset
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 311);
            this.Controls.Add(this.pnlPasswordRequirements);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.txtNewPassword);
            this.Controls.Add(this.lblNewPassword);
            this.Controls.Add(this.txtToken);
            this.Controls.Add(this.lblToken);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblInstructions);
            this.Name = "PasswordReset";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Password Reset";
            this.pnlPasswordRequirements.ResumeLayout(false);
            this.pnlPasswordRequirements.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblToken;
        private System.Windows.Forms.TextBox txtToken;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlPasswordRequirements;
        private System.Windows.Forms.Label lblPasswordRequirements;
        private System.Windows.Forms.Label lblLengthRequirement;
        private System.Windows.Forms.Label lblUppercaseRequirement;
        private System.Windows.Forms.Label lblLowercaseRequirement;
        private System.Windows.Forms.Label lblDigitRequirement;
        private System.Windows.Forms.Label lblSpecialCharRequirement;
    }
}