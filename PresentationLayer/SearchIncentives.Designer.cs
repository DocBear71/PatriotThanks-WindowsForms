namespace PresentationLayer
{
    partial class SearchIncentives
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
            pnlSearch = new Panel();
            lblBusinessName = new Label();
            txtBusinessName = new TextBox();
            lblType = new Label();
            cboType = new ComboBox();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnSearch = new Button();
            btnClear = new Button();
            lvIncentives = new ListView();
            lblResults = new Label();
            btnClose = new Button();
            btnAddIncentive = new Button();
            btnUpdateIncentive = new Button();
            btnDeleteIncentive = new Button();
            pnlActions = new Panel();
            pnlSearch.SuspendLayout();
            pnlActions.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(16, 14);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(248, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Search Incentives";
            // 
            // pnlSearch
            // 
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(lblBusinessName);
            pnlSearch.Controls.Add(txtBusinessName);
            pnlSearch.Controls.Add(lblType);
            pnlSearch.Controls.Add(cboType);
            pnlSearch.Controls.Add(lblStatus);
            pnlSearch.Controls.Add(cboStatus);
            pnlSearch.Controls.Add(btnSearch);
            pnlSearch.Controls.Add(btnClear);
            pnlSearch.Location = new Point(16, 58);
            pnlSearch.Margin = new Padding(4, 5, 4, 5);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1013, 131);
            pnlSearch.TabIndex = 1;
            // 
            // lblBusinessName
            // 
            lblBusinessName.AutoSize = true;
            lblBusinessName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBusinessName.Location = new Point(20, 23);
            lblBusinessName.Margin = new Padding(4, 0, 4, 0);
            lblBusinessName.Name = "lblBusinessName";
            lblBusinessName.Size = new Size(133, 20);
            lblBusinessName.TabIndex = 0;
            lblBusinessName.Text = "Business Name:";
            // 
            // txtBusinessName
            // 
            txtBusinessName.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusinessName.Location = new Point(172, 18);
            txtBusinessName.Margin = new Padding(4, 5, 4, 5);
            txtBusinessName.Name = "txtBusinessName";
            txtBusinessName.Size = new Size(292, 26);
            txtBusinessName.TabIndex = 1;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblType.Location = new Point(20, 72);
            lblType.Margin = new Padding(4, 0, 4, 0);
            lblType.Name = "lblType";
            lblType.Size = new Size(50, 20);
            lblType.TabIndex = 2;
            lblType.Text = "Type:";
            // 
            // cboType
            // 
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboType.FormattingEnabled = true;
            cboType.Location = new Point(172, 68);
            cboType.Margin = new Padding(4, 5, 4, 5);
            cboType.Name = "cboType";
            cboType.Size = new Size(292, 28);
            cboType.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(492, 23);
            lblStatus.Margin = new Padding(4, 0, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(62, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status:";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(568, 18);
            cboStatus.Margin = new Padding(4, 5, 4, 5);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(199, 28);
            cboStatus.TabIndex = 5;
            // 
            // btnSearch
            // 
            btnSearch.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(800, 18);
            btnSearch.Margin = new Padding(4, 5, 4, 5);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(200, 46);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(800, 74);
            btnClear.Margin = new Padding(4, 5, 4, 5);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(200, 46);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lvIncentives
            // 
            lvIncentives.Location = new Point(16, 200);
            lvIncentives.Margin = new Padding(4, 5, 4, 5);
            lvIncentives.MultiSelect = false;
            lvIncentives.Name = "lvIncentives";
            lvIncentives.Size = new Size(1012, 365);
            lvIncentives.TabIndex = 2;
            lvIncentives.UseCompatibleStateImageBehavior = false;
            lvIncentives.View = View.Details;
            lvIncentives.DoubleClick += lvIncentives_DoubleClick;
            lvIncentives.SelectedIndexChanged += lvIncentives_SelectedIndexChanged;
            // 
            // pnlActions
            // 
            pnlActions.BorderStyle = BorderStyle.FixedSingle;
            pnlActions.Controls.Add(btnAddIncentive);
            pnlActions.Controls.Add(btnUpdateIncentive);
            pnlActions.Controls.Add(btnDeleteIncentive);
            pnlActions.Location = new Point(16, 575);
            pnlActions.Margin = new Padding(4, 5, 4, 5);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(1013, 46);
            pnlActions.TabIndex = 5;
            // 
            // btnAddIncentive
            // 
            btnAddIncentive.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddIncentive.Location = new Point(20, 5);
            btnAddIncentive.Margin = new Padding(4, 5, 4, 5);
            btnAddIncentive.Name = "btnAddIncentive";
            btnAddIncentive.Size = new Size(200, 35);
            btnAddIncentive.TabIndex = 0;
            btnAddIncentive.Text = "Add New";
            btnAddIncentive.UseVisualStyleBackColor = true;
            btnAddIncentive.Click += btnAddIncentive_Click;
            // 
            // btnUpdateIncentive
            // 
            btnUpdateIncentive.Enabled = false;
            btnUpdateIncentive.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdateIncentive.Location = new Point(340, 5);
            btnUpdateIncentive.Margin = new Padding(4, 5, 4, 5);
            btnUpdateIncentive.Name = "btnUpdateIncentive";
            btnUpdateIncentive.Size = new Size(200, 35);
            btnUpdateIncentive.TabIndex = 1;
            btnUpdateIncentive.Text = "Update Selected";
            btnUpdateIncentive.UseVisualStyleBackColor = true;
            btnUpdateIncentive.Click += btnUpdateIncentive_Click;
            // 
            // btnDeleteIncentive
            // 
            btnDeleteIncentive.Enabled = false;
            btnDeleteIncentive.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteIncentive.Location = new Point(660, 5);
            btnDeleteIncentive.Margin = new Padding(4, 5, 4, 5);
            btnDeleteIncentive.Name = "btnDeleteIncentive";
            btnDeleteIncentive.Size = new Size(200, 35);
            btnDeleteIncentive.TabIndex = 2;
            btnDeleteIncentive.Text = "Delete Selected";
            btnDeleteIncentive.UseVisualStyleBackColor = true;
            btnDeleteIncentive.Click += btnDeleteIncentive_Click;
            // 
            // lblResults
            // 
            lblResults.AutoSize = true;
            lblResults.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResults.Location = new Point(16, 631);
            lblResults.Margin = new Padding(4, 0, 4, 0);
            lblResults.Name = "lblResults";
            lblResults.Size = new Size(85, 20);
            lblResults.TabIndex = 3;
            lblResults.Text = "Results: 0";
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(916, 629);
            btnClose.Margin = new Padding(4, 5, 4, 5);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(113, 46);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // SearchIncentives
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1045, 694);
            Controls.Add(lblTitle);
            Controls.Add(pnlSearch);
            Controls.Add(lvIncentives);
            Controls.Add(pnlActions);
            Controls.Add(lblResults);
            Controls.Add(btnClose);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SearchIncentives";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Search Incentives";
            Load += SearchIncentives_Load;
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlActions.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblBusinessName;
        private System.Windows.Forms.TextBox txtBusinessName;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cboType;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListView lvIncentives;
        private System.Windows.Forms.Label lblResults;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnAddIncentive;
        private System.Windows.Forms.Button btnUpdateIncentive;
        private System.Windows.Forms.Button btnDeleteIncentive;
        private System.Windows.Forms.Panel pnlActions;
    }
}