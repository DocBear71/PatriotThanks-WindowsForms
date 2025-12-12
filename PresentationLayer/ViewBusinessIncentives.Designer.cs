namespace PresentationLayer
{
    partial class ViewBusinessIncentives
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
            lblTitle = new Label();
            pnlBusinessInfo = new Panel();
            lblBusinessNameTitle = new Label();
            lblBusinessName = new Label();
            lblBusinessIdTitle = new Label();
            lblBusinessId = new Label();
            lblAddressTitle = new Label();
            lblAddress = new Label();
            lblPhoneTitle = new Label();
            lblPhone = new Label();
            lvIncentives = new ListView();
            lblCount = new Label();
            btnAddIncentive = new Button();
            btnUpdateIncentive = new Button();
            btnClose = new Button();
            pnlBusinessInfo.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(16, 14);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(346, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "View Business Incentives";
            // 
            // pnlBusinessInfo
            // 
            pnlBusinessInfo.BorderStyle = BorderStyle.FixedSingle;
            pnlBusinessInfo.Controls.Add(lblBusinessNameTitle);
            pnlBusinessInfo.Controls.Add(lblBusinessName);
            pnlBusinessInfo.Controls.Add(lblBusinessIdTitle);
            pnlBusinessInfo.Controls.Add(lblBusinessId);
            pnlBusinessInfo.Controls.Add(lblAddressTitle);
            pnlBusinessInfo.Controls.Add(lblAddress);
            pnlBusinessInfo.Controls.Add(lblPhoneTitle);
            pnlBusinessInfo.Controls.Add(lblPhone);
            pnlBusinessInfo.Location = new Point(16, 58);
            pnlBusinessInfo.Margin = new Padding(4, 5, 4, 5);
            pnlBusinessInfo.Name = "pnlBusinessInfo";
            pnlBusinessInfo.Size = new Size(746, 122);
            pnlBusinessInfo.TabIndex = 1;
            // 
            // lblBusinessNameTitle
            // 
            lblBusinessNameTitle.AutoSize = true;
            lblBusinessNameTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessNameTitle.Location = new Point(20, 23);
            lblBusinessNameTitle.Margin = new Padding(4, 0, 4, 0);
            lblBusinessNameTitle.Name = "lblBusinessNameTitle";
            lblBusinessNameTitle.Size = new Size(147, 20);
            lblBusinessNameTitle.TabIndex = 0;
            lblBusinessNameTitle.Text = "Business Name:";
            // 
            // lblBusinessName
            // 
            lblBusinessName.AutoSize = true;
            lblBusinessName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBusinessName.Location = new Point(191, 23);
            lblBusinessName.Margin = new Padding(4, 0, 4, 0);
            lblBusinessName.Name = "lblBusinessName";
            lblBusinessName.Size = new Size(180, 20);
            lblBusinessName.TabIndex = 1;
            lblBusinessName.Text = "[Business Name Here]";
            // 
            // lblBusinessIdTitle
            // 
            lblBusinessIdTitle.AutoSize = true;
            lblBusinessIdTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessIdTitle.Location = new Point(20, 69);
            lblBusinessIdTitle.Margin = new Padding(4, 0, 4, 0);
            lblBusinessIdTitle.Name = "lblBusinessIdTitle";
            lblBusinessIdTitle.Size = new Size(118, 20);
            lblBusinessIdTitle.TabIndex = 2;
            lblBusinessIdTitle.Text = "Business ID:";
            // 
            // lblBusinessId
            // 
            lblBusinessId.AutoSize = true;
            lblBusinessId.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBusinessId.Location = new Point(191, 69);
            lblBusinessId.Margin = new Padding(4, 0, 4, 0);
            lblBusinessId.Name = "lblBusinessId";
            lblBusinessId.Size = new Size(153, 20);
            lblBusinessId.TabIndex = 3;
            lblBusinessId.Text = "[Business ID Here]";
            // 
            // lblAddressTitle
            // 
            lblAddressTitle.AutoSize = true;
            lblAddressTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddressTitle.Location = new Point(427, 23);
            lblAddressTitle.Margin = new Padding(4, 0, 4, 0);
            lblAddressTitle.Name = "lblAddressTitle";
            lblAddressTitle.Size = new Size(84, 20);
            lblAddressTitle.TabIndex = 4;
            lblAddressTitle.Text = "Address:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(528, 23);
            lblAddress.Margin = new Padding(4, 0, 4, 0);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(123, 20);
            lblAddress.TabIndex = 5;
            lblAddress.Text = "[Address Here]";
            // 
            // lblPhoneTitle
            // 
            lblPhoneTitle.AutoSize = true;
            lblPhoneTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhoneTitle.Location = new Point(427, 69);
            lblPhoneTitle.Margin = new Padding(4, 0, 4, 0);
            lblPhoneTitle.Name = "lblPhoneTitle";
            lblPhoneTitle.Size = new Size(67, 20);
            lblPhoneTitle.TabIndex = 6;
            lblPhoneTitle.Text = "Phone:";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhone.Location = new Point(528, 69);
            lblPhone.Margin = new Padding(4, 0, 4, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(108, 20);
            lblPhone.TabIndex = 7;
            lblPhone.Text = "[Phone Here]";
            // 
            // lvIncentives
            // 
            lvIncentives.Location = new Point(16, 191);
            lvIncentives.Margin = new Padding(4, 5, 4, 5);
            lvIncentives.MultiSelect = false;
            lvIncentives.Name = "lvIncentives";
            lvIncentives.Size = new Size(745, 355);
            lvIncentives.TabIndex = 2;
            lvIncentives.UseCompatibleStateImageBehavior = false;
            lvIncentives.View = View.Details;
            lvIncentives.DoubleClick += lvIncentives_DoubleClick;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(16, 558);
            lblCount.Margin = new Padding(4, 0, 4, 0);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(145, 20);
            lblCount.TabIndex = 3;
            lblCount.Text = "Total Incentives: 0";
            // 
            // btnAddIncentive
            // 
            btnAddIncentive.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddIncentive.Location = new Point(203, 557);
            btnAddIncentive.Margin = new Padding(4, 5, 4, 5);
            btnAddIncentive.Name = "btnAddIncentive";
            btnAddIncentive.Size = new Size(187, 46);
            btnAddIncentive.TabIndex = 4;
            btnAddIncentive.Text = "Add Incentive";
            btnAddIncentive.UseVisualStyleBackColor = true;
            btnAddIncentive.Click += btnAddIncentive_Click;
            // 
            // btnUpdateIncentive
            // 
            btnUpdateIncentive.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdateIncentive.Location = new Point(411, 557);
            btnUpdateIncentive.Margin = new Padding(4, 5, 4, 5);
            btnUpdateIncentive.Name = "btnUpdateIncentive";
            btnUpdateIncentive.Size = new Size(187, 46);
            btnUpdateIncentive.TabIndex = 5;
            btnUpdateIncentive.Text = "Update Incentive";
            btnUpdateIncentive.UseVisualStyleBackColor = true;
            btnUpdateIncentive.Click += btnUpdateIncentive_Click;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(619, 557);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(144, 46);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ViewBusinessIncentives
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(779, 617);
            Controls.Add(lblTitle);
            Controls.Add(pnlBusinessInfo);
            Controls.Add(lvIncentives);
            Controls.Add(lblCount);
            Controls.Add(btnAddIncentive);
            Controls.Add(btnUpdateIncentive);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ViewBusinessIncentives";
            StartPosition = FormStartPosition.CenterParent;
            Text = "View Business Incentives";
            Load += ViewBusinessIncentives_Load;
            pnlBusinessInfo.ResumeLayout(false);
            pnlBusinessInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlBusinessInfo;
        private System.Windows.Forms.Label lblBusinessNameTitle;
        private System.Windows.Forms.Label lblBusinessName;
        private System.Windows.Forms.Label lblBusinessIdTitle;
        private System.Windows.Forms.Label lblBusinessId;
        private System.Windows.Forms.Label lblAddressTitle;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblPhoneTitle;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.ListView lvIncentives;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnAddIncentive;
        private System.Windows.Forms.Button btnUpdateIncentive;
        private System.Windows.Forms.Button btnClose;
    }
}