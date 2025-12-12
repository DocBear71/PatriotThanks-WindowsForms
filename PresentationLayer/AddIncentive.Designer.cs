namespace PresentationLayer
{
    partial class AddIncentive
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
        private System.Windows.Forms.Label lblAvailability;
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblBusinessNameTitle = new Label();
            lblBusinessName = new Label();
            lblBusinessIdTitle = new Label();
            lblBusinessId = new Label();
            lblIncentiveType = new Label();
            cboIncentiveType = new ComboBox();
            lblCustomType = new Label();
            txtCustomType = new TextBox();
            lblDiscountAmount = new Label();
            nudDiscountAmount = new NumericUpDown();
            lblDiscountPercent = new Label();
            lblDetailsTitle = new Label();
            txtDetails = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            pnlAvailability = new Panel();
            radIncentiveAvailable = new RadioButton();
            radNoIncentiveAvailable = new RadioButton();
            pnlBusinessInfo = new Panel();
            pnlIncentiveInfo = new Panel();
            lblAvailability = new Label();
            ((System.ComponentModel.ISupportInitialize)nudDiscountAmount).BeginInit();
            pnlAvailability.SuspendLayout();
            pnlBusinessInfo.SuspendLayout();
            pnlIncentiveInfo.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(14, 10);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(211, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Incentive";
            // 
            // lblBusinessNameTitle
            // 
            lblBusinessNameTitle.AutoSize = true;
            lblBusinessNameTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessNameTitle.Location = new Point(14, 15);
            lblBusinessNameTitle.Margin = new Padding(4, 0, 4, 0);
            lblBusinessNameTitle.Name = "lblBusinessNameTitle";
            lblBusinessNameTitle.Size = new Size(119, 16);
            lblBusinessNameTitle.TabIndex = 1;
            lblBusinessNameTitle.Text = "Business Name:";
            // 
            // lblBusinessName
            // 
            lblBusinessName.AutoSize = true;
            lblBusinessName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBusinessName.Location = new Point(164, 15);
            lblBusinessName.Margin = new Padding(4, 0, 4, 0);
            lblBusinessName.Name = "lblBusinessName";
            lblBusinessName.Size = new Size(143, 16);
            lblBusinessName.TabIndex = 2;
            lblBusinessName.Text = "[Business Name Here]";
            // 
            // lblBusinessIdTitle
            // 
            lblBusinessIdTitle.AutoSize = true;
            lblBusinessIdTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessIdTitle.Location = new Point(14, 52);
            lblBusinessIdTitle.Margin = new Padding(4, 0, 4, 0);
            lblBusinessIdTitle.Name = "lblBusinessIdTitle";
            lblBusinessIdTitle.Size = new Size(93, 16);
            lblBusinessIdTitle.TabIndex = 3;
            lblBusinessIdTitle.Text = "Business ID:";
            // 
            // lblBusinessId
            // 
            lblBusinessId.AutoSize = true;
            lblBusinessId.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBusinessId.Location = new Point(164, 52);
            lblBusinessId.Margin = new Padding(4, 0, 4, 0);
            lblBusinessId.Name = "lblBusinessId";
            lblBusinessId.Size = new Size(119, 16);
            lblBusinessId.TabIndex = 4;
            lblBusinessId.Text = "[Business ID Here]";
            // 
            // lblIncentiveType
            // 
            lblIncentiveType.AutoSize = true;
            lblIncentiveType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIncentiveType.Location = new Point(14, 51);
            lblIncentiveType.Margin = new Padding(4, 0, 4, 0);
            lblIncentiveType.Name = "lblIncentiveType";
            lblIncentiveType.Size = new Size(113, 16);
            lblIncentiveType.TabIndex = 5;
            lblIncentiveType.Text = "Incentive Type:";
            // 
            // cboIncentiveType
            // 
            cboIncentiveType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboIncentiveType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboIncentiveType.FormattingEnabled = true;
            cboIncentiveType.Location = new Point(167, 47);
            cboIncentiveType.Margin = new Padding(4);
            cboIncentiveType.Name = "cboIncentiveType";
            cboIncentiveType.Size = new Size(280, 24);
            cboIncentiveType.TabIndex = 3;
            cboIncentiveType.SelectedIndexChanged += cboIncentiveType_SelectedIndexChanged;
            // 
            // lblCustomType
            // 
            lblCustomType.AutoSize = true;
            lblCustomType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomType.Location = new Point(14, 85);
            lblCustomType.Margin = new Padding(4, 0, 4, 0);
            lblCustomType.Name = "lblCustomType";
            lblCustomType.Size = new Size(102, 16);
            lblCustomType.TabIndex = 7;
            lblCustomType.Text = "Custom Type:";
            lblCustomType.Visible = false;
            // 
            // txtCustomType
            // 
            txtCustomType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCustomType.Location = new Point(167, 81);
            txtCustomType.Margin = new Padding(4);
            txtCustomType.Name = "txtCustomType";
            txtCustomType.Size = new Size(280, 22);
            txtCustomType.TabIndex = 4;
            txtCustomType.Visible = false;
            // 
            // lblDiscountAmount
            // 
            lblDiscountAmount.AutoSize = true;
            lblDiscountAmount.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDiscountAmount.Location = new Point(14, 118);
            lblDiscountAmount.Margin = new Padding(4, 0, 4, 0);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Size = new Size(126, 16);
            lblDiscountAmount.TabIndex = 9;
            lblDiscountAmount.Text = "Discount Amount:";
            // 
            // nudDiscountAmount
            // 
            nudDiscountAmount.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudDiscountAmount.Location = new Point(167, 115);
            nudDiscountAmount.Margin = new Padding(4);
            nudDiscountAmount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDiscountAmount.Name = "nudDiscountAmount";
            nudDiscountAmount.Size = new Size(76, 22);
            nudDiscountAmount.TabIndex = 5;
            nudDiscountAmount.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblDiscountPercent
            // 
            lblDiscountPercent.AutoSize = true;
            lblDiscountPercent.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDiscountPercent.Location = new Point(249, 118);
            lblDiscountPercent.Margin = new Padding(4, 0, 4, 0);
            lblDiscountPercent.Name = "lblDiscountPercent";
            lblDiscountPercent.Size = new Size(19, 16);
            lblDiscountPercent.TabIndex = 11;
            lblDiscountPercent.Text = "%";
            // 
            // lblDetailsTitle
            // 
            lblDetailsTitle.AutoSize = true;
            lblDetailsTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailsTitle.Location = new Point(14, 152);
            lblDetailsTitle.Margin = new Padding(4, 0, 4, 0);
            lblDetailsTitle.Name = "lblDetailsTitle";
            lblDetailsTitle.Size = new Size(60, 16);
            lblDetailsTitle.TabIndex = 12;
            lblDetailsTitle.Text = "Details:";
            // 
            // txtDetails
            // 
            txtDetails.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDetails.Location = new Point(167, 148);
            txtDetails.Margin = new Padding(4);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.Size = new Size(280, 184);
            txtDetails.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(109, 495);
            btnSave.Margin = new Padding(4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(116, 40);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(270, 495);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(116, 40);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // pnlAvailability
            // 
            pnlAvailability.Controls.Add(radIncentiveAvailable);
            pnlAvailability.Controls.Add(radNoIncentiveAvailable);
            pnlAvailability.Location = new Point(167, 14);
            pnlAvailability.Margin = new Padding(3, 2, 3, 2);
            pnlAvailability.Name = "pnlAvailability";
            pnlAvailability.Size = new Size(279, 26);
            pnlAvailability.TabIndex = 6;
            // 
            // radIncentiveAvailable
            // 
            radIncentiveAvailable.AutoSize = true;
            radIncentiveAvailable.Checked = true;
            radIncentiveAvailable.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radIncentiveAvailable.Location = new Point(0, 4);
            radIncentiveAvailable.Margin = new Padding(3, 2, 3, 2);
            radIncentiveAvailable.Name = "radIncentiveAvailable";
            radIncentiveAvailable.Size = new Size(138, 20);
            radIncentiveAvailable.TabIndex = 0;
            radIncentiveAvailable.TabStop = true;
            radIncentiveAvailable.Text = "Incentive Available";
            radIncentiveAvailable.UseVisualStyleBackColor = true;
            radIncentiveAvailable.CheckedChanged += radIncentiveAvailable_CheckedChanged;
            // 
            // radNoIncentiveAvailable
            // 
            radNoIncentiveAvailable.AutoSize = true;
            radNoIncentiveAvailable.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            radNoIncentiveAvailable.Location = new Point(153, 4);
            radNoIncentiveAvailable.Margin = new Padding(3, 2, 3, 2);
            radNoIncentiveAvailable.Name = "radNoIncentiveAvailable";
            radNoIncentiveAvailable.Size = new Size(99, 20);
            radNoIncentiveAvailable.TabIndex = 1;
            radNoIncentiveAvailable.Text = "No Incentive";
            radNoIncentiveAvailable.UseVisualStyleBackColor = true;
            radNoIncentiveAvailable.CheckedChanged += radNoIncentiveAvailable_CheckedChanged;
            // 
            // pnlBusinessInfo
            // 
            pnlBusinessInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlBusinessInfo.Controls.Add(lblBusinessNameTitle);
            pnlBusinessInfo.Controls.Add(lblBusinessName);
            pnlBusinessInfo.Controls.Add(lblBusinessIdTitle);
            pnlBusinessInfo.Controls.Add(lblBusinessId);
            pnlBusinessInfo.Location = new Point(20, 44);
            pnlBusinessInfo.Margin = new Padding(4);
            pnlBusinessInfo.Name = "pnlBusinessInfo";
            pnlBusinessInfo.Size = new Size(461, 85);
            pnlBusinessInfo.TabIndex = 16;
            // 
            // pnlIncentiveInfo
            // 
            pnlIncentiveInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlIncentiveInfo.Controls.Add(lblAvailability);
            pnlIncentiveInfo.Controls.Add(pnlAvailability);
            pnlIncentiveInfo.Controls.Add(lblIncentiveType);
            pnlIncentiveInfo.Controls.Add(cboIncentiveType);
            pnlIncentiveInfo.Controls.Add(lblCustomType);
            pnlIncentiveInfo.Controls.Add(txtDetails);
            pnlIncentiveInfo.Controls.Add(txtCustomType);
            pnlIncentiveInfo.Controls.Add(lblDetailsTitle);
            pnlIncentiveInfo.Controls.Add(lblDiscountAmount);
            pnlIncentiveInfo.Controls.Add(lblDiscountPercent);
            pnlIncentiveInfo.Controls.Add(nudDiscountAmount);
            pnlIncentiveInfo.Location = new Point(20, 136);
            pnlIncentiveInfo.Margin = new Padding(4);
            pnlIncentiveInfo.Name = "pnlIncentiveInfo";
            pnlIncentiveInfo.Size = new Size(461, 351);
            pnlIncentiveInfo.TabIndex = 17;
            // 
            // lblAvailability
            // 
            lblAvailability.AutoSize = true;
            lblAvailability.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAvailability.Location = new Point(14, 17);
            lblAvailability.Name = "lblAvailability";
            lblAvailability.Size = new Size(88, 16);
            lblAvailability.TabIndex = 5;
            lblAvailability.Text = "Availability:";
            // 
            // AddIncentive
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(509, 553);
            Controls.Add(pnlIncentiveInfo);
            Controls.Add(pnlBusinessInfo);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddIncentive";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Incentive/Discount";
            Load += AddIncentive_Load;
            ((System.ComponentModel.ISupportInitialize)nudDiscountAmount).EndInit();
            pnlAvailability.ResumeLayout(false);
            pnlAvailability.PerformLayout();
            pnlBusinessInfo.ResumeLayout(false);
            pnlBusinessInfo.PerformLayout();
            pnlIncentiveInfo.ResumeLayout(false);
            pnlIncentiveInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBusinessNameTitle;
        private System.Windows.Forms.Label lblBusinessName;
        private System.Windows.Forms.Label lblBusinessIdTitle;
        private System.Windows.Forms.Label lblBusinessId;
        private System.Windows.Forms.Label lblIncentiveType;
        private System.Windows.Forms.ComboBox cboIncentiveType;
        private System.Windows.Forms.Label lblCustomType;
        private System.Windows.Forms.TextBox txtCustomType;
        private System.Windows.Forms.Label lblDiscountAmount;
        private System.Windows.Forms.NumericUpDown nudDiscountAmount;
        private System.Windows.Forms.Label lblDiscountPercent;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.TextBox txtDetails;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel pnlBusinessInfo;
        private System.Windows.Forms.Panel pnlIncentiveInfo;
        private System.Windows.Forms.RadioButton radIncentiveAvailable;
        private System.Windows.Forms.RadioButton radNoIncentiveAvailable;
        private System.Windows.Forms.Panel pnlAvailability;
    }
}