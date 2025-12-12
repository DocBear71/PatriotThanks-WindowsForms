namespace PresentationLayer
{
    partial class IncentiveDetails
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
            lblBusinessNameTitle = new Label();
            lblBusinessName = new Label();
            lblBusinessIdTitle = new Label();
            lblBusinessId = new Label();
            pnlBusinessInfo = new Panel();
            pnlIncentiveInfo = new Panel();
            lblTypeTitle = new Label();
            lblType = new Label();
            lblAmountTitle = new Label();
            lblAmount = new Label();
            lblStatusTitle = new Label();
            lblStatus = new Label();
            lblDetailsTitle = new Label();
            txtDetails = new TextBox();
            btnClose = new Button();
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
            lblTitle.Size = new Size(189, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Incentive Details";
            // 
            // lblBusinessNameTitle
            // 
            lblBusinessNameTitle.AutoSize = true;
            lblBusinessNameTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessNameTitle.Location = new Point(14, 17);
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
            lblBusinessName.Location = new Point(164, 17);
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
            lblBusinessIdTitle.Location = new Point(14, 51);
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
            lblBusinessId.Location = new Point(164, 51);
            lblBusinessId.Margin = new Padding(4, 0, 4, 0);
            lblBusinessId.Name = "lblBusinessId";
            lblBusinessId.Size = new Size(119, 16);
            lblBusinessId.TabIndex = 4;
            lblBusinessId.Text = "[Business ID Here]";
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
            pnlIncentiveInfo.Controls.Add(lblTypeTitle);
            pnlIncentiveInfo.Controls.Add(lblType);
            pnlIncentiveInfo.Controls.Add(lblAmountTitle);
            pnlIncentiveInfo.Controls.Add(lblAmount);
            pnlIncentiveInfo.Controls.Add(lblStatusTitle);
            pnlIncentiveInfo.Controls.Add(lblStatus);
            pnlIncentiveInfo.Controls.Add(lblDetailsTitle);
            pnlIncentiveInfo.Controls.Add(txtDetails);
            pnlIncentiveInfo.Location = new Point(20, 136);
            pnlIncentiveInfo.Margin = new Padding(4);
            pnlIncentiveInfo.Name = "pnlIncentiveInfo";
            pnlIncentiveInfo.Size = new Size(461, 383);
            pnlIncentiveInfo.TabIndex = 17;
            // 
            // lblTypeTitle
            // 
            lblTypeTitle.AutoSize = true;
            lblTypeTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTypeTitle.Location = new Point(14, 17);
            lblTypeTitle.Margin = new Padding(4, 0, 4, 0);
            lblTypeTitle.Name = "lblTypeTitle";
            lblTypeTitle.Size = new Size(47, 16);
            lblTypeTitle.TabIndex = 0;
            lblTypeTitle.Text = "Type:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblType.Location = new Point(164, 17);
            lblType.Margin = new Padding(4, 0, 4, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(80, 16);
            lblType.TabIndex = 1;
            lblType.Text = "[Type Here]";
            // 
            // lblAmountTitle
            // 
            lblAmountTitle.AutoSize = true;
            lblAmountTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmountTitle.Location = new Point(14, 51);
            lblAmountTitle.Margin = new Padding(4, 0, 4, 0);
            lblAmountTitle.Name = "lblAmountTitle";
            lblAmountTitle.Size = new Size(62, 16);
            lblAmountTitle.TabIndex = 2;
            lblAmountTitle.Text = "Amount:";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAmount.Location = new Point(164, 51);
            lblAmount.Margin = new Padding(4, 0, 4, 0);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(33, 16);
            lblAmount.TabIndex = 3;
            lblAmount.Text = "10%";
            // 
            // lblStatusTitle
            // 
            lblStatusTitle.AutoSize = true;
            lblStatusTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusTitle.Location = new Point(14, 84);
            lblStatusTitle.Margin = new Padding(4, 0, 4, 0);
            lblStatusTitle.Name = "lblStatusTitle";
            lblStatusTitle.Size = new Size(54, 16);
            lblStatusTitle.TabIndex = 4;
            lblStatusTitle.Text = "Status:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(164, 84);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(44, 16);
            lblStatus.TabIndex = 5;
            lblStatus.Text = "Active";
            // 
            // lblDetailsTitle
            // 
            lblDetailsTitle.AutoSize = true;
            lblDetailsTitle.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailsTitle.Location = new Point(14, 118);
            lblDetailsTitle.Margin = new Padding(4, 0, 4, 0);
            lblDetailsTitle.Name = "lblDetailsTitle";
            lblDetailsTitle.Size = new Size(60, 16);
            lblDetailsTitle.TabIndex = 6;
            lblDetailsTitle.Text = "Details:";
            // 
            // txtDetails
            // 
            txtDetails.Enabled = false;
            txtDetails.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDetails.Location = new Point(164, 118);
            txtDetails.Margin = new Padding(4);
            txtDetails.Multiline = true;
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.Size = new Size(280, 244);
            txtDetails.TabIndex = 7;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(192, 540);
            btnClose.Margin = new Padding(4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(116, 40);
            btnClose.TabIndex = 18;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // IncentiveDetails
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(507, 606);
            Controls.Add(btnClose);
            Controls.Add(pnlIncentiveInfo);
            Controls.Add(pnlBusinessInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "IncentiveDetails";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Incentive Details";
            Load += IncentiveDetails_Load;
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
        private System.Windows.Forms.Panel pnlBusinessInfo;
        private System.Windows.Forms.Panel pnlIncentiveInfo;
        private System.Windows.Forms.Label lblTypeTitle;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblAmountTitle;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.TextBox txtDetails;
        private System.Windows.Forms.Button btnClose;
    }
}