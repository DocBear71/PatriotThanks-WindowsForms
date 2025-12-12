namespace PresentationLayer
{
    partial class SearchUser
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
            lblSearchPrompt = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            lstSearchResults = new ListBox();
            btnViewDetails = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 7);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(125, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Search User";
            // 
            // lblSearchPrompt
            // 
            lblSearchPrompt.AutoSize = true;
            lblSearchPrompt.Location = new Point(14, 38);
            lblSearchPrompt.Margin = new Padding(4, 0, 4, 0);
            lblSearchPrompt.Name = "lblSearchPrompt";
            lblSearchPrompt.Size = new Size(219, 15);
            lblSearchPrompt.TabIndex = 1;
            lblSearchPrompt.Text = "Enter name or email to search for a user:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(14, 55);
            txtSearch.Margin = new Padding(4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(433, 23);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(453, 55);
            btnSearch.Margin = new Padding(4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(88, 26);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lstSearchResults
            // 
            lstSearchResults.FormattingEnabled = true;
            lstSearchResults.ItemHeight = 15;
            lstSearchResults.Location = new Point(14, 88);
            lstSearchResults.Margin = new Padding(4);
            lstSearchResults.Name = "lstSearchResults";
            lstSearchResults.Size = new Size(527, 169);
            lstSearchResults.TabIndex = 4;
            lstSearchResults.SelectedIndexChanged += lstSearchResults_SelectedIndexChanged;
            lstSearchResults.MouseDoubleClick += lstSearchResults_MouseDoubleClick;
            // 
            // btnViewDetails
            // 
            btnViewDetails.Enabled = false;
            btnViewDetails.Location = new Point(325, 288);
            btnViewDetails.Margin = new Padding(4);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(122, 38);
            btnViewDetails.TabIndex = 6;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(454, 288);
            btnCancel.Margin = new Padding(4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(81, 38);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // SearchUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(556, 348);
            Controls.Add(btnCancel);
            Controls.Add(btnViewDetails);
            Controls.Add(lstSearchResults);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearchPrompt);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SearchUser";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Search User";
            Load += SearchUser_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearchPrompt;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ListBox lstSearchResults;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.Button btnCancel;
    }
}