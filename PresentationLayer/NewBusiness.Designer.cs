namespace PresentationLayer
{
    partial class NewBusiness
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
            txtPhoneNumber = new TextBox();
            txtBusinessZip = new TextBox();
            txtBusinessCity = new TextBox();
            txtBusinessAddress2 = new TextBox();
            txtBusinessAddress1 = new TextBox();
            cboChooseBusinessType = new ComboBox();
            lblPhoneNumber = new Label();
            lblBusinessType = new Label();
            lblBusinessZipCode = new Label();
            lblBusinessState = new Label();
            cboChooseBusinessState = new ComboBox();
            lblBusinessCity = new Label();
            lblBusinessAddress2 = new Label();
            lblBusinessAddress1 = new Label();
            lblBusinessName = new Label();
            lblNewBusiness = new Label();
            txtBusinessName = new TextBox();
            btnSubmit = new Button();
            btnClearForm = new Button();
            btnReturnToPrevious = new Button();
            statusStrip1 = new StatusStrip();
            lblStatusMessage = new ToolStripStatusLabel();
            pnlBusinessInfo = new Panel();
            pnlAddressInfo = new Panel();
            pnlTypeInfo = new Panel();
            statusStrip1.SuspendLayout();
            pnlBusinessInfo.SuspendLayout();
            pnlAddressInfo.SuspendLayout();
            pnlTypeInfo.SuspendLayout();
            SuspendLayout();
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhoneNumber.Location = new Point(163, 52);
            txtPhoneNumber.Margin = new Padding(4, 3, 4, 3);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(245, 22);
            txtPhoneNumber.TabIndex = 2;
            // 
            // txtBusinessZip
            // 
            txtBusinessZip.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusinessZip.Location = new Point(163, 165);
            txtBusinessZip.Margin = new Padding(4, 3, 4, 3);
            txtBusinessZip.Name = "txtBusinessZip";
            txtBusinessZip.Size = new Size(140, 22);
            txtBusinessZip.TabIndex = 7;
            // 
            // txtBusinessCity
            // 
            txtBusinessCity.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusinessCity.Location = new Point(163, 90);
            txtBusinessCity.Margin = new Padding(4, 3, 4, 3);
            txtBusinessCity.Name = "txtBusinessCity";
            txtBusinessCity.Size = new Size(279, 22);
            txtBusinessCity.TabIndex = 5;
            // 
            // txtBusinessAddress2
            // 
            txtBusinessAddress2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusinessAddress2.Location = new Point(163, 52);
            txtBusinessAddress2.Margin = new Padding(4, 3, 4, 3);
            txtBusinessAddress2.Name = "txtBusinessAddress2";
            txtBusinessAddress2.Size = new Size(279, 22);
            txtBusinessAddress2.TabIndex = 4;
            // 
            // txtBusinessAddress1
            // 
            txtBusinessAddress1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusinessAddress1.Location = new Point(163, 15);
            txtBusinessAddress1.Margin = new Padding(4, 3, 4, 3);
            txtBusinessAddress1.Name = "txtBusinessAddress1";
            txtBusinessAddress1.Size = new Size(279, 22);
            txtBusinessAddress1.TabIndex = 3;
            // 
            // cboChooseBusinessType
            // 
            cboChooseBusinessType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChooseBusinessType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboChooseBusinessType.FormattingEnabled = true;
            cboChooseBusinessType.Location = new Point(163, 17);
            cboChooseBusinessType.Margin = new Padding(4, 3, 4, 3);
            cboChooseBusinessType.Name = "cboChooseBusinessType";
            cboChooseBusinessType.Size = new Size(245, 24);
            cboChooseBusinessType.TabIndex = 8;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhoneNumber.Location = new Point(14, 56);
            lblPhoneNumber.Margin = new Padding(4, 0, 4, 0);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(113, 16);
            lblPhoneNumber.TabIndex = 63;
            lblPhoneNumber.Text = "Phone Number:";
            // 
            // lblBusinessType
            // 
            lblBusinessType.AutoSize = true;
            lblBusinessType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessType.Location = new Point(14, 19);
            lblBusinessType.Margin = new Padding(4, 0, 4, 0);
            lblBusinessType.Name = "lblBusinessType";
            lblBusinessType.Size = new Size(114, 16);
            lblBusinessType.TabIndex = 62;
            lblBusinessType.Text = "Business Type:";
            // 
            // lblBusinessZipCode
            // 
            lblBusinessZipCode.AutoSize = true;
            lblBusinessZipCode.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessZipCode.Location = new Point(14, 169);
            lblBusinessZipCode.Margin = new Padding(4, 0, 4, 0);
            lblBusinessZipCode.Name = "lblBusinessZipCode";
            lblBusinessZipCode.Size = new Size(74, 16);
            lblBusinessZipCode.TabIndex = 61;
            lblBusinessZipCode.Text = "Zip Code:";
            // 
            // lblBusinessState
            // 
            lblBusinessState.AutoSize = true;
            lblBusinessState.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessState.Location = new Point(14, 131);
            lblBusinessState.Margin = new Padding(4, 0, 4, 0);
            lblBusinessState.Name = "lblBusinessState";
            lblBusinessState.Size = new Size(47, 16);
            lblBusinessState.TabIndex = 60;
            lblBusinessState.Text = "State:";
            // 
            // cboChooseBusinessState
            // 
            cboChooseBusinessState.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChooseBusinessState.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboChooseBusinessState.FormattingEnabled = true;
            cboChooseBusinessState.Location = new Point(163, 128);
            cboChooseBusinessState.Margin = new Padding(4, 3, 4, 3);
            cboChooseBusinessState.Name = "cboChooseBusinessState";
            cboChooseBusinessState.Size = new Size(140, 24);
            cboChooseBusinessState.TabIndex = 6;
            // 
            // lblBusinessCity
            // 
            lblBusinessCity.AutoSize = true;
            lblBusinessCity.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessCity.Location = new Point(14, 94);
            lblBusinessCity.Margin = new Padding(4, 0, 4, 0);
            lblBusinessCity.Name = "lblBusinessCity";
            lblBusinessCity.Size = new Size(37, 16);
            lblBusinessCity.TabIndex = 59;
            lblBusinessCity.Text = "City:";
            // 
            // lblBusinessAddress2
            // 
            lblBusinessAddress2.AutoSize = true;
            lblBusinessAddress2.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessAddress2.Location = new Point(14, 56);
            lblBusinessAddress2.Margin = new Padding(4, 0, 4, 0);
            lblBusinessAddress2.Name = "lblBusinessAddress2";
            lblBusinessAddress2.Size = new Size(114, 16);
            lblBusinessAddress2.TabIndex = 58;
            lblBusinessAddress2.Text = "Address Line 2:";
            // 
            // lblBusinessAddress1
            // 
            lblBusinessAddress1.AutoSize = true;
            lblBusinessAddress1.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessAddress1.Location = new Point(14, 19);
            lblBusinessAddress1.Margin = new Padding(4, 0, 4, 0);
            lblBusinessAddress1.Name = "lblBusinessAddress1";
            lblBusinessAddress1.Size = new Size(114, 16);
            lblBusinessAddress1.TabIndex = 57;
            lblBusinessAddress1.Text = "Address Line 1:";
            // 
            // lblBusinessName
            // 
            lblBusinessName.AutoSize = true;
            lblBusinessName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessName.Location = new Point(14, 19);
            lblBusinessName.Margin = new Padding(4, 0, 4, 0);
            lblBusinessName.Name = "lblBusinessName";
            lblBusinessName.Size = new Size(119, 16);
            lblBusinessName.TabIndex = 55;
            lblBusinessName.Text = "Business Name:";
            // 
            // lblNewBusiness
            // 
            lblNewBusiness.AutoSize = true;
            lblNewBusiness.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNewBusiness.Location = new Point(14, 10);
            lblNewBusiness.Margin = new Padding(4, 0, 4, 0);
            lblNewBusiness.Name = "lblNewBusiness";
            lblNewBusiness.Size = new Size(399, 26);
            lblNewBusiness.TabIndex = 53;
            lblNewBusiness.Text = "Patriot Thanks: Add a New Business";
            // 
            // txtBusinessName
            // 
            txtBusinessName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusinessName.Location = new Point(163, 15);
            txtBusinessName.Margin = new Padding(4, 3, 4, 3);
            txtBusinessName.Name = "txtBusinessName";
            txtBusinessName.Size = new Size(279, 22);
            txtBusinessName.TabIndex = 1;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(44, 458);
            btnSubmit.Margin = new Padding(4, 2, 4, 2);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(117, 40);
            btnSubmit.TabIndex = 9;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnClearForm
            // 
            btnClearForm.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClearForm.Location = new Point(192, 458);
            btnClearForm.Margin = new Padding(4, 2, 4, 2);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(117, 40);
            btnClearForm.TabIndex = 10;
            btnClearForm.Text = "Clear Form";
            btnClearForm.UseVisualStyleBackColor = true;
            btnClearForm.Click += btnClearForm_Click;
            // 
            // btnReturnToPrevious
            // 
            btnReturnToPrevious.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReturnToPrevious.Location = new Point(341, 458);
            btnReturnToPrevious.Margin = new Padding(4, 2, 4, 2);
            btnReturnToPrevious.Name = "btnReturnToPrevious";
            btnReturnToPrevious.Size = new Size(117, 40);
            btnReturnToPrevious.TabIndex = 11;
            btnReturnToPrevious.Text = "Cancel";
            btnReturnToPrevious.UseVisualStyleBackColor = true;
            btnReturnToPrevious.Click += btnReturnToPrevious_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatusMessage });
            statusStrip1.Location = new Point(0, 528);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.Size = new Size(514, 22);
            statusStrip1.TabIndex = 68;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblStatusMessage
            // 
            lblStatusMessage.Name = "lblStatusMessage";
            lblStatusMessage.Size = new Size(118, 17);
            lblStatusMessage.Text = "toolStripStatusLabel1";
            // 
            // pnlBusinessInfo
            // 
            pnlBusinessInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlBusinessInfo.Controls.Add(lblBusinessName);
            pnlBusinessInfo.Controls.Add(txtBusinessName);
            pnlBusinessInfo.Controls.Add(lblPhoneNumber);
            pnlBusinessInfo.Controls.Add(txtPhoneNumber);
            pnlBusinessInfo.Location = new Point(20, 60);
            pnlBusinessInfo.Margin = new Padding(4, 3, 4, 3);
            pnlBusinessInfo.Name = "pnlBusinessInfo";
            pnlBusinessInfo.Size = new Size(462, 92);
            pnlBusinessInfo.TabIndex = 69;
            // 
            // pnlAddressInfo
            // 
            pnlAddressInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlAddressInfo.Controls.Add(lblBusinessAddress1);
            pnlAddressInfo.Controls.Add(txtBusinessAddress1);
            pnlAddressInfo.Controls.Add(lblBusinessAddress2);
            pnlAddressInfo.Controls.Add(txtBusinessAddress2);
            pnlAddressInfo.Controls.Add(lblBusinessCity);
            pnlAddressInfo.Controls.Add(txtBusinessCity);
            pnlAddressInfo.Controls.Add(lblBusinessState);
            pnlAddressInfo.Controls.Add(cboChooseBusinessState);
            pnlAddressInfo.Controls.Add(lblBusinessZipCode);
            pnlAddressInfo.Controls.Add(txtBusinessZip);
            pnlAddressInfo.Location = new Point(20, 158);
            pnlAddressInfo.Margin = new Padding(4, 3, 4, 3);
            pnlAddressInfo.Name = "pnlAddressInfo";
            pnlAddressInfo.Size = new Size(462, 213);
            pnlAddressInfo.TabIndex = 70;
            // 
            // pnlTypeInfo
            // 
            pnlTypeInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlTypeInfo.Controls.Add(lblBusinessType);
            pnlTypeInfo.Controls.Add(cboChooseBusinessType);
            pnlTypeInfo.Location = new Point(20, 376);
            pnlTypeInfo.Margin = new Padding(4, 3, 4, 3);
            pnlTypeInfo.Name = "pnlTypeInfo";
            pnlTypeInfo.Size = new Size(462, 60);
            pnlTypeInfo.TabIndex = 71;
            // 
            // NewBusiness
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(514, 550);
            Controls.Add(pnlTypeInfo);
            Controls.Add(pnlAddressInfo);
            Controls.Add(pnlBusinessInfo);
            Controls.Add(statusStrip1);
            Controls.Add(btnReturnToPrevious);
            Controls.Add(btnClearForm);
            Controls.Add(btnSubmit);
            Controls.Add(lblNewBusiness);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 2, 4, 2);
            MaximizeBox = false;
            Name = "NewBusiness";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add a New Business";
            Load += NewBusiness_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            pnlBusinessInfo.ResumeLayout(false);
            pnlBusinessInfo.PerformLayout();
            pnlAddressInfo.ResumeLayout(false);
            pnlAddressInfo.PerformLayout();
            pnlTypeInfo.ResumeLayout(false);
            pnlTypeInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPhoneNumber;
        private System.Windows.Forms.TextBox txtBusinessZip;
        private System.Windows.Forms.TextBox txtBusinessCity;
        private System.Windows.Forms.TextBox txtBusinessAddress2;
        private System.Windows.Forms.TextBox txtBusinessAddress1;
        private System.Windows.Forms.ComboBox cboChooseBusinessType;
        private System.Windows.Forms.Label lblPhoneNumber;
        private System.Windows.Forms.Label lblBusinessType;
        private System.Windows.Forms.Label lblBusinessZipCode;
        private System.Windows.Forms.Label lblBusinessState;
        private System.Windows.Forms.ComboBox cboChooseBusinessState;
        private System.Windows.Forms.Label lblBusinessCity;
        private System.Windows.Forms.Label lblBusinessAddress2;
        private System.Windows.Forms.Label lblBusinessAddress1;
        private System.Windows.Forms.Label lblBusinessName;
        private System.Windows.Forms.Label lblNewBusiness;
        private System.Windows.Forms.TextBox txtBusinessName;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnClearForm;
        private System.Windows.Forms.Button btnReturnToPrevious;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusMessage;
        private System.Windows.Forms.Panel pnlBusinessInfo;
        private System.Windows.Forms.Panel pnlAddressInfo;
        private System.Windows.Forms.Panel pnlTypeInfo;
    }
}