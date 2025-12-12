namespace PresentationLayer
{
    partial class userRegistration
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
            btnReturn = new Button();
            btnClear = new Button();
            btnSubmit = new Button();
            txtConfirmPassword = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            txtZip = new TextBox();
            txtCity = new TextBox();
            txtAddress2 = new TextBox();
            txtAddress1 = new TextBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            cboChooseTitle = new ComboBox();
            cboChooseAccess = new ComboBox();
            cboChooseStatus = new ComboBox();
            lblAccess = new Label();
            lblConfirmPassword = new Label();
            lblPassword = new Label();
            lblEmail = new Label();
            lblStatus = new Label();
            lblZipCode = new Label();
            lblState = new Label();
            cboChooseState = new ComboBox();
            lblCity = new Label();
            lblAddress2 = new Label();
            lblAddress1 = new Label();
            lblLastName = new Label();
            lblFirstName = new Label();
            lblTitle = new Label();
            lblRegistration = new Label();
            gbPasswordRequirements = new GroupBox();
            lblSpecialCharRequirement = new Label();
            lblDigitRequirement = new Label();
            lblLowercaseRequirement = new Label();
            lblUppercaseRequirement = new Label();
            lblLengthRequirement = new Label();
            statusStrip1 = new StatusStrip();
            lblStatusMessage = new ToolStripStatusLabel();
            pnlPersonalInfo = new Panel();
            pnlAddressInfo = new Panel();
            pnlAccountInfo = new Panel();
            picSupport = new PictureBox();
            lblAdminSecurityCode = new Label();
            txtAdminSecurityCode = new TextBox();
            gbPasswordRequirements.SuspendLayout();
            statusStrip1.SuspendLayout();
            pnlPersonalInfo.SuspendLayout();
            pnlAddressInfo.SuspendLayout();
            pnlAccountInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSupport).BeginInit();
            SuspendLayout();
            // 
            // btnReturn
            // 
            btnReturn.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReturn.Location = new Point(309, 638);
            btnReturn.Margin = new Padding(4, 5, 4, 5);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(117, 40);
            btnReturn.TabIndex = 15;
            btnReturn.Text = "Cancel";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(184, 638);
            btnClear.Margin = new Padding(4, 5, 4, 5);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(117, 40);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear Form";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(59, 638);
            btnSubmit.Margin = new Padding(4, 5, 4, 5);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(117, 40);
            btnSubmit.TabIndex = 13;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.Location = new Point(198, 90);
            txtConfirmPassword.Margin = new Padding(4, 5, 4, 5);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(244, 22);
            txtConfirmPassword.TabIndex = 11;
            txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(198, 52);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(244, 22);
            txtPassword.TabIndex = 10;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(198, 15);
            txtEmail.Margin = new Padding(4, 5, 4, 5);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(244, 22);
            txtEmail.TabIndex = 9;
            // 
            // txtZip
            // 
            txtZip.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtZip.Location = new Point(163, 161);
            txtZip.Margin = new Padding(4, 5, 4, 5);
            txtZip.Name = "txtZip";
            txtZip.Size = new Size(139, 22);
            txtZip.TabIndex = 7;
            // 
            // txtCity
            // 
            txtCity.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCity.Location = new Point(163, 86);
            txtCity.Margin = new Padding(4, 5, 4, 5);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(279, 22);
            txtCity.TabIndex = 5;
            // 
            // txtAddress2
            // 
            txtAddress2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress2.Location = new Point(163, 49);
            txtAddress2.Margin = new Padding(4, 5, 4, 5);
            txtAddress2.Name = "txtAddress2";
            txtAddress2.Size = new Size(279, 22);
            txtAddress2.TabIndex = 4;
            // 
            // txtAddress1
            // 
            txtAddress1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress1.Location = new Point(163, 11);
            txtAddress1.Margin = new Padding(4, 5, 4, 5);
            txtAddress1.Name = "txtAddress1";
            txtAddress1.Size = new Size(279, 22);
            txtAddress1.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(163, 94);
            txtLastName.Margin = new Padding(4, 5, 4, 5);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(279, 22);
            txtLastName.TabIndex = 2;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(163, 56);
            txtFirstName.Margin = new Padding(4, 5, 4, 5);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(279, 22);
            txtFirstName.TabIndex = 1;
            // 
            // cboChooseTitle
            // 
            cboChooseTitle.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChooseTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboChooseTitle.FormattingEnabled = true;
            cboChooseTitle.Location = new Point(163, 19);
            cboChooseTitle.Margin = new Padding(4, 5, 4, 5);
            cboChooseTitle.Name = "cboChooseTitle";
            cboChooseTitle.Size = new Size(139, 24);
            cboChooseTitle.TabIndex = 0;
            // 
            // cboChooseAccess
            // 
            cboChooseAccess.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChooseAccess.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboChooseAccess.FormattingEnabled = true;
            cboChooseAccess.Location = new Point(198, 128);
            cboChooseAccess.Margin = new Padding(4, 5, 4, 5);
            cboChooseAccess.Name = "cboChooseAccess";
            cboChooseAccess.Size = new Size(244, 24);
            cboChooseAccess.TabIndex = 12;
            // 
            // cboChooseStatus
            // 
            cboChooseStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChooseStatus.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboChooseStatus.FormattingEnabled = true;
            cboChooseStatus.Location = new Point(163, 199);
            cboChooseStatus.Margin = new Padding(4, 5, 4, 5);
            cboChooseStatus.Name = "cboChooseStatus";
            cboChooseStatus.Size = new Size(139, 24);
            cboChooseStatus.TabIndex = 8;
            // 
            // lblAccess
            // 
            lblAccess.AutoSize = true;
            lblAccess.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAccess.Location = new Point(14, 131);
            lblAccess.Margin = new Padding(4, 0, 4, 0);
            lblAccess.Name = "lblAccess";
            lblAccess.Size = new Size(138, 16);
            lblAccess.TabIndex = 45;
            lblAccess.Text = "Membership Level:";
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConfirmPassword.Location = new Point(14, 94);
            lblConfirmPassword.Margin = new Padding(4, 0, 4, 0);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(135, 16);
            lblConfirmPassword.TabIndex = 44;
            lblConfirmPassword.Text = "Confirm Password:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPassword.Location = new Point(14, 56);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(79, 16);
            lblPassword.TabIndex = 43;
            lblPassword.Text = "Password:";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(14, 19);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(134, 16);
            lblEmail.TabIndex = 42;
            lblEmail.Text = "Username (email):";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(14, 202);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(54, 16);
            lblStatus.TabIndex = 41;
            lblStatus.Text = "Status:";
            // 
            // lblZipCode
            // 
            lblZipCode.AutoSize = true;
            lblZipCode.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblZipCode.Location = new Point(14, 165);
            lblZipCode.Margin = new Padding(4, 0, 4, 0);
            lblZipCode.Name = "lblZipCode";
            lblZipCode.Size = new Size(74, 16);
            lblZipCode.TabIndex = 40;
            lblZipCode.Text = "Zip Code:";
            // 
            // lblState
            // 
            lblState.AutoSize = true;
            lblState.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblState.Location = new Point(14, 128);
            lblState.Margin = new Padding(4, 0, 4, 0);
            lblState.Name = "lblState";
            lblState.Size = new Size(47, 16);
            lblState.TabIndex = 39;
            lblState.Text = "State:";
            // 
            // cboChooseState
            // 
            cboChooseState.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChooseState.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboChooseState.FormattingEnabled = true;
            cboChooseState.Location = new Point(163, 124);
            cboChooseState.Margin = new Padding(4, 5, 4, 5);
            cboChooseState.Name = "cboChooseState";
            cboChooseState.Size = new Size(139, 24);
            cboChooseState.TabIndex = 6;
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCity.Location = new Point(14, 90);
            lblCity.Margin = new Padding(4, 0, 4, 0);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(37, 16);
            lblCity.TabIndex = 37;
            lblCity.Text = "City:";
            // 
            // lblAddress2
            // 
            lblAddress2.AutoSize = true;
            lblAddress2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddress2.Location = new Point(14, 52);
            lblAddress2.Margin = new Padding(4, 0, 4, 0);
            lblAddress2.Name = "lblAddress2";
            lblAddress2.Size = new Size(114, 16);
            lblAddress2.TabIndex = 36;
            lblAddress2.Text = "Address Line 2:";
            // 
            // lblAddress1
            // 
            lblAddress1.AutoSize = true;
            lblAddress1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddress1.Location = new Point(14, 15);
            lblAddress1.Margin = new Padding(4, 0, 4, 0);
            lblAddress1.Name = "lblAddress1";
            lblAddress1.Size = new Size(114, 16);
            lblAddress1.TabIndex = 35;
            lblAddress1.Text = "Address Line 1:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(14, 98);
            lblLastName.Margin = new Padding(4, 0, 4, 0);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(85, 16);
            lblLastName.TabIndex = 34;
            lblLastName.Text = "Last Name:";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(14, 60);
            lblFirstName.Margin = new Padding(4, 0, 4, 0);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(86, 16);
            lblFirstName.TabIndex = 33;
            lblFirstName.Text = "First Name:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(14, 22);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(42, 16);
            lblTitle.TabIndex = 32;
            lblTitle.Text = "Title:";
            // 
            // lblRegistration
            // 
            lblRegistration.AutoSize = true;
            lblRegistration.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRegistration.Location = new Point(14, 10);
            lblRegistration.Margin = new Padding(4, 0, 4, 0);
            lblRegistration.Name = "lblRegistration";
            lblRegistration.Size = new Size(357, 26);
            lblRegistration.TabIndex = 31;
            lblRegistration.Text = "Patriot Thanks User Registration";
            // 
            // gbPasswordRequirements
            // 
            gbPasswordRequirements.Controls.Add(lblSpecialCharRequirement);
            gbPasswordRequirements.Controls.Add(lblDigitRequirement);
            gbPasswordRequirements.Controls.Add(lblLowercaseRequirement);
            gbPasswordRequirements.Controls.Add(lblUppercaseRequirement);
            gbPasswordRequirements.Controls.Add(lblLengthRequirement);
            gbPasswordRequirements.Location = new Point(490, 449);
            gbPasswordRequirements.Margin = new Padding(4, 5, 4, 5);
            gbPasswordRequirements.Name = "gbPasswordRequirements";
            gbPasswordRequirements.Padding = new Padding(4, 5, 4, 5);
            gbPasswordRequirements.Size = new Size(267, 153);
            gbPasswordRequirements.TabIndex = 46;
            gbPasswordRequirements.TabStop = false;
            gbPasswordRequirements.Text = "Password Requirements";
            gbPasswordRequirements.Visible = false;
            // 
            // lblSpecialCharRequirement
            // 
            lblSpecialCharRequirement.Location = new Point(9, 121);
            lblSpecialCharRequirement.Margin = new Padding(4, 0, 4, 0);
            lblSpecialCharRequirement.Name = "lblSpecialCharRequirement";
            lblSpecialCharRequirement.Size = new Size(250, 28);
            lblSpecialCharRequirement.TabIndex = 4;
            lblSpecialCharRequirement.Text = "Special character required";
            lblSpecialCharRequirement.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDigitRequirement
            // 
            lblDigitRequirement.Location = new Point(9, 102);
            lblDigitRequirement.Margin = new Padding(4, 0, 4, 0);
            lblDigitRequirement.Name = "lblDigitRequirement";
            lblDigitRequirement.Size = new Size(250, 23);
            lblDigitRequirement.TabIndex = 3;
            lblDigitRequirement.Text = "Digit required";
            lblDigitRequirement.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLowercaseRequirement
            // 
            lblLowercaseRequirement.Location = new Point(9, 75);
            lblLowercaseRequirement.Margin = new Padding(4, 0, 4, 0);
            lblLowercaseRequirement.Name = "lblLowercaseRequirement";
            lblLowercaseRequirement.Size = new Size(250, 27);
            lblLowercaseRequirement.TabIndex = 2;
            lblLowercaseRequirement.Text = "Lowercase letter required";
            lblLowercaseRequirement.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUppercaseRequirement
            // 
            lblUppercaseRequirement.Location = new Point(9, 52);
            lblUppercaseRequirement.Margin = new Padding(4, 0, 4, 0);
            lblUppercaseRequirement.Name = "lblUppercaseRequirement";
            lblUppercaseRequirement.Size = new Size(250, 23);
            lblUppercaseRequirement.TabIndex = 1;
            lblUppercaseRequirement.Text = "Uppercase letter required";
            lblUppercaseRequirement.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLengthRequirement
            // 
            lblLengthRequirement.Location = new Point(9, 29);
            lblLengthRequirement.Margin = new Padding(4, 0, 4, 0);
            lblLengthRequirement.Name = "lblLengthRequirement";
            lblLengthRequirement.Size = new Size(250, 23);
            lblLengthRequirement.TabIndex = 0;
            lblLengthRequirement.Text = "Minimum 8 characters required";
            lblLengthRequirement.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatusMessage });
            statusStrip1.Location = new Point(0, 692);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(769, 22);
            statusStrip1.TabIndex = 47;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatusMessage
            // 
            lblStatusMessage.Name = "lblStatusMessage";
            lblStatusMessage.Size = new Size(118, 17);
            lblStatusMessage.Text = "toolStripStatusLabel1";
            // 
            // pnlPersonalInfo
            // 
            pnlPersonalInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlPersonalInfo.Controls.Add(lblTitle);
            pnlPersonalInfo.Controls.Add(cboChooseTitle);
            pnlPersonalInfo.Controls.Add(lblFirstName);
            pnlPersonalInfo.Controls.Add(txtFirstName);
            pnlPersonalInfo.Controls.Add(lblLastName);
            pnlPersonalInfo.Controls.Add(txtLastName);
            pnlPersonalInfo.Location = new Point(20, 60);
            pnlPersonalInfo.Margin = new Padding(4, 3, 4, 3);
            pnlPersonalInfo.Name = "pnlPersonalInfo";
            pnlPersonalInfo.Size = new Size(462, 143);
            pnlPersonalInfo.TabIndex = 48;
            // 
            // pnlAddressInfo
            // 
            pnlAddressInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlAddressInfo.Controls.Add(lblAddress1);
            pnlAddressInfo.Controls.Add(txtAddress1);
            pnlAddressInfo.Controls.Add(lblAddress2);
            pnlAddressInfo.Controls.Add(txtAddress2);
            pnlAddressInfo.Controls.Add(lblCity);
            pnlAddressInfo.Controls.Add(txtCity);
            pnlAddressInfo.Controls.Add(lblState);
            pnlAddressInfo.Controls.Add(cboChooseState);
            pnlAddressInfo.Controls.Add(lblZipCode);
            pnlAddressInfo.Controls.Add(txtZip);
            pnlAddressInfo.Controls.Add(lblStatus);
            pnlAddressInfo.Controls.Add(cboChooseStatus);
            pnlAddressInfo.Location = new Point(20, 208);
            pnlAddressInfo.Margin = new Padding(4, 3, 4, 3);
            pnlAddressInfo.Name = "pnlAddressInfo";
            pnlAddressInfo.Size = new Size(462, 240);
            pnlAddressInfo.TabIndex = 49;
            // 
            // pnlAccountInfo
            // 
            pnlAccountInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlAccountInfo.Controls.Add(lblEmail);
            pnlAccountInfo.Controls.Add(txtEmail);
            pnlAccountInfo.Controls.Add(lblPassword);
            pnlAccountInfo.Controls.Add(txtPassword);
            pnlAccountInfo.Controls.Add(lblConfirmPassword);
            pnlAccountInfo.Controls.Add(txtConfirmPassword);
            pnlAccountInfo.Controls.Add(lblAccess);
            pnlAccountInfo.Controls.Add(cboChooseAccess);
            pnlAccountInfo.Location = new Point(20, 454);
            pnlAccountInfo.Margin = new Padding(4, 3, 4, 3);
            pnlAccountInfo.Name = "pnlAccountInfo";
            pnlAccountInfo.Size = new Size(462, 161);
            pnlAccountInfo.TabIndex = 50;
            // 
            // picSupport
            // 
            picSupport.Location = new Point(528, 116);
            picSupport.Name = "picSupport";
            picSupport.Size = new Size(199, 216);
            picSupport.TabIndex = 51;
            picSupport.TabStop = false;
            // 
            // lblAdminSecurityCode
            // 
            lblAdminSecurityCode.AutoSize = true;
            lblAdminSecurityCode.Location = new Point(490, 614);
            lblAdminSecurityCode.Name = "lblAdminSecurityCode";
            lblAdminSecurityCode.Size = new Size(122, 15);
            lblAdminSecurityCode.TabIndex = 20;
            lblAdminSecurityCode.Text = "Admin Security Code:";
            lblAdminSecurityCode.Visible = false;
            // 
            // txtAdminSecurityCode
            // 
            txtAdminSecurityCode.BackColor = SystemColors.Menu;
            txtAdminSecurityCode.Location = new Point(490, 631);
            txtAdminSecurityCode.Margin = new Padding(3, 2, 3, 2);
            txtAdminSecurityCode.Name = "txtAdminSecurityCode";
            txtAdminSecurityCode.PasswordChar = '*';
            txtAdminSecurityCode.Size = new Size(176, 23);
            txtAdminSecurityCode.TabIndex = 21;
            txtAdminSecurityCode.Visible = false;
            // 
            // userRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(769, 714);
            Controls.Add(picSupport);
            Controls.Add(pnlAccountInfo);
            Controls.Add(pnlAddressInfo);
            Controls.Add(pnlPersonalInfo);
            Controls.Add(statusStrip1);
            Controls.Add(gbPasswordRequirements);
            Controls.Add(btnReturn);
            Controls.Add(btnClear);
            Controls.Add(btnSubmit);
            Controls.Add(lblRegistration);
            Controls.Add(lblAdminSecurityCode);
            Controls.Add(txtAdminSecurityCode);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "userRegistration";
            StartPosition = FormStartPosition.CenterParent;
            Text = "User Registration";
            Load += userRegistration_Load;
            gbPasswordRequirements.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            pnlPersonalInfo.ResumeLayout(false);
            pnlPersonalInfo.PerformLayout();
            pnlAddressInfo.ResumeLayout(false);
            pnlAddressInfo.PerformLayout();
            pnlAccountInfo.ResumeLayout(false);
            pnlAccountInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSupport).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtZip;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.TextBox txtAddress2;
        private System.Windows.Forms.TextBox txtAddress1;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.ComboBox cboChooseTitle;
        private System.Windows.Forms.ComboBox cboChooseAccess;
        private System.Windows.Forms.ComboBox cboChooseStatus;
        private System.Windows.Forms.Label lblAccess;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblZipCode;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.ComboBox cboChooseState;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.Label lblAddress2;
        private System.Windows.Forms.Label lblAddress1;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRegistration;
        private System.Windows.Forms.GroupBox gbPasswordRequirements;
        private System.Windows.Forms.Label lblSpecialCharRequirement;
        private System.Windows.Forms.Label lblDigitRequirement;
        private System.Windows.Forms.Label lblLowercaseRequirement;
        private System.Windows.Forms.Label lblUppercaseRequirement;
        private System.Windows.Forms.Label lblLengthRequirement;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusMessage;
        private System.Windows.Forms.Panel pnlPersonalInfo;
        private System.Windows.Forms.Panel pnlAddressInfo;
        private System.Windows.Forms.Panel pnlAccountInfo;
        private System.Windows.Forms.Label lblAdminSecurityCode;
        private System.Windows.Forms.TextBox txtAdminSecurityCode;
        private PictureBox picSupport;
    }
}