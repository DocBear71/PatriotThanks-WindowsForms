namespace PresentationLayer
{
    partial class SearchBusiness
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
            splitContainer1 = new SplitContainer();
            lstBusinesses = new ListBox();
            txtSearch = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pnlDetails = new Panel();
            lblDateAdded = new Label();
            lblPhone = new Label();
            lblType = new Label();
            lblCityStateZip = new Label();
            lblAddress = new Label();
            lblBusinessName = new Label();
            label3 = new Label();
            btnCancel = new Button();
            btnSelect = new Button();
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
            splitContainer1.Margin = new Padding(4, 4, 4, 4);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(lstBusinesses);
            splitContainer1.Panel1.Controls.Add(txtSearch);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(pnlDetails);
            splitContainer1.Panel2.Controls.Add(label3);
            splitContainer1.Size = new Size(798, 474);
            splitContainer1.SplitterDistance = 264;
            splitContainer1.TabIndex = 0;
            // 
            // lstBusinesses
            // 
            lstBusinesses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstBusinesses.FormattingEnabled = true;
            lstBusinesses.ItemHeight = 15;
            lstBusinesses.Location = new Point(14, 110);
            lstBusinesses.Margin = new Padding(4, 4, 4, 4);
            lstBusinesses.Name = "lstBusinesses";
            lstBusinesses.Size = new Size(246, 319);
            lstBusinesses.TabIndex = 3;
            lstBusinesses.SelectedIndexChanged += lstBusinesses_SelectedIndexChanged;
            lstBusinesses.MouseDoubleClick += lstBusinesses_MouseDoubleClick;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Location = new Point(14, 77);
            txtSearch.Margin = new Padding(4, 4, 4, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(246, 23);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 58);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(177, 15);
            label2.TabIndex = 1;
            label2.Text = "Enter name, city, state or phone:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 10);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(163, 20);
            label1.TabIndex = 0;
            label1.Text = "Search Businesses";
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
            pnlDetails.Location = new Point(17, 46);
            pnlDetails.Margin = new Padding(4, 4, 4, 4);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(498, 372);
            pnlDetails.TabIndex = 1;
            // 
            // lblDateAdded
            // 
            lblDateAdded.AutoSize = true;
            lblDateAdded.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateAdded.Location = new Point(18, 202);
            lblDateAdded.Margin = new Padding(4, 0, 4, 0);
            lblDateAdded.Name = "lblDateAdded";
            lblDateAdded.Size = new Size(44, 13);
            lblDateAdded.TabIndex = 5;
            lblDateAdded.Text = "Added: ";
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhone.Location = new Point(18, 165);
            lblPhone.Margin = new Padding(4, 0, 4, 0);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(49, 16);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Phone:";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblType.Location = new Point(18, 128);
            lblType.Margin = new Padding(4, 0, 4, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(42, 16);
            lblType.TabIndex = 3;
            lblType.Text = "Type:";
            // 
            // lblCityStateZip
            // 
            lblCityStateZip.AutoSize = true;
            lblCityStateZip.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCityStateZip.Location = new Point(18, 90);
            lblCityStateZip.Margin = new Padding(4, 0, 4, 0);
            lblCityStateZip.Name = "lblCityStateZip";
            lblCityStateZip.Size = new Size(32, 16);
            lblCityStateZip.TabIndex = 2;
            lblCityStateZip.Text = "City:";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(18, 52);
            lblAddress.Margin = new Padding(4, 0, 4, 0);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(61, 16);
            lblAddress.TabIndex = 1;
            lblAddress.Text = "Address:";
            // 
            // lblBusinessName
            // 
            lblBusinessName.AutoSize = true;
            lblBusinessName.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessName.Location = new Point(14, 15);
            lblBusinessName.Margin = new Padding(4, 0, 4, 0);
            lblBusinessName.Name = "lblBusinessName";
            lblBusinessName.Size = new Size(133, 20);
            lblBusinessName.TabIndex = 0;
            lblBusinessName.Text = "Business Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(15, 10);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(148, 20);
            label3.TabIndex = 0;
            label3.Text = "Business Details:";
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(696, 434);
            btnCancel.Margin = new Padding(4, 4, 4, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 26);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSelect
            // 
            btnSelect.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSelect.Location = new Point(602, 434);
            btnSelect.Margin = new Padding(4, 4, 4, 4);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(88, 26);
            btnSelect.TabIndex = 1;
            btnSelect.Text = "Select";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // SearchBusiness
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(798, 474);
            Controls.Add(btnSelect);
            Controls.Add(btnCancel);
            Controls.Add(splitContainer1);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(813, 510);
            Name = "SearchBusiness";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Search Business";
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
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ListBox lstBusinesses;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblBusinessName;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblCityStateZip;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblDateAdded;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSelect;
    }
}