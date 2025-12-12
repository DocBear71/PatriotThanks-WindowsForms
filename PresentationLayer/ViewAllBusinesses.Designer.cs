namespace PresentationLayer
{
    partial class ViewAllBusinesses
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
            splitContainer1 = new SplitContainer();
            lstBusinesses = new ListBox();
            label1 = new Label();
            pnlDetails = new Panel();
            lblDateAdded = new Label();
            lblPhone = new Label();
            lblType = new Label();
            lblCityStateZip = new Label();
            lblAddress = new Label();
            lblBusinessName = new Label();
            label2 = new Label();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            pnlDetails.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(4, 5, 4, 5);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(lstBusinesses);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(pnlDetails);
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Size = new Size(912, 632);
            splitContainer1.SplitterDistance = 302;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 0;
            // 
            // lstBusinesses
            // 
            lstBusinesses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstBusinesses.FormattingEnabled = true;
            lstBusinesses.Location = new Point(16, 62);
            lstBusinesses.Margin = new Padding(4, 5, 4, 5);
            lstBusinesses.Name = "lstBusinesses";
            lstBusinesses.Size = new Size(280, 504);
            lstBusinesses.TabIndex = 1;
            lstBusinesses.SelectedIndexChanged += lstBusinesses_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 14);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(178, 25);
            label1.TabIndex = 0;
            label1.Text = "All Business List:";
            // 
            // pnlDetails
            // 
            pnlDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlDetails.Controls.Add(lblDateAdded);
            pnlDetails.Controls.Add(lblPhone);
            pnlDetails.Controls.Add(lblType);
            pnlDetails.Controls.Add(lblCityStateZip);
            pnlDetails.Controls.Add(lblAddress);
            pnlDetails.Controls.Add(lblBusinessName);
            pnlDetails.Location = new Point(19, 62);
            pnlDetails.Margin = new Padding(4, 5, 4, 5);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(569, 496);
            pnlDetails.TabIndex = 1;
            // 
            // lblDateAdded
            // 
            lblDateAdded.AutoSize = true;
            lblDateAdded.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateAdded.Location = new Point(20, 270);
            lblDateAdded.Margin = new Padding(4, 0, 4, 0);
            lblDateAdded.Name = "lblDateAdded";
            lblDateAdded.Size = new Size(57, 17);
            lblDateAdded.TabIndex = 5;
            lblDateAdded.Text = "Added: ";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhone.Location = new Point(20, 220);
            lblPhone.Margin = new Padding(4, 0, 4, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(61, 20);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblType.Location = new Point(20, 170);
            lblType.Margin = new Padding(4, 0, 4, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(50, 20);
            lblType.TabIndex = 3;
            lblType.Text = "Type:";
            // 
            // lblCityStateZip
            // 
            lblCityStateZip.AutoSize = true;
            lblCityStateZip.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCityStateZip.Location = new Point(20, 120);
            lblCityStateZip.Margin = new Padding(4, 0, 4, 0);
            lblCityStateZip.Name = "lblCityStateZip";
            lblCityStateZip.Size = new Size(43, 20);
            lblCityStateZip.TabIndex = 2;
            lblCityStateZip.Text = "City:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(20, 70);
            lblAddress.Margin = new Padding(4, 0, 4, 0);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(76, 20);
            lblAddress.TabIndex = 1;
            lblAddress.Text = "Address:";
            // 
            // lblBusinessName
            // 
            lblBusinessName.AutoSize = true;
            lblBusinessName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessName.Location = new Point(16, 20);
            lblBusinessName.Margin = new Padding(4, 0, 4, 0);
            lblBusinessName.Name = "lblBusinessName";
            lblBusinessName.Size = new Size(162, 25);
            lblBusinessName.TabIndex = 0;
            lblBusinessName.Text = "Business Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(17, 14);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(179, 25);
            label2.TabIndex = 0;
            label2.Text = "Business Details:";
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(796, 578);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 35);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ViewAllBusinesses
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(912, 632);
            Controls.Add(btnClose);
            Controls.Add(splitContainer1);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(927, 667);
            Name = "ViewAllBusinesses";
            StartPosition = FormStartPosition.CenterParent;
            Text = "View All Businesses";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            pnlDetails.ResumeLayout(false);
            pnlDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstBusinesses;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblBusinessName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblCityStateZip;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblDateAdded;
        private System.Windows.Forms.Button btnClose;
    }
}