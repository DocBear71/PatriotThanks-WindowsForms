namespace PresentationLayer
{
    partial class SelectIncentiveToDelete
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
            lblBusinessName = new Label();
            lblInstructions = new Label();
            lvIncentives = new ListView();
            colIncentiveType = new ColumnHeader();
            colAmount = new ColumnHeader();
            colDetails = new ColumnHeader();
            btnDelete = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(16, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(203, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Delete an Incentive";
            // 
            // lblBusinessName
            // 
            lblBusinessName.AutoSize = true;
            lblBusinessName.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessName.Location = new Point(17, 48);
            lblBusinessName.Margin = new Padding(4, 0, 4, 0);
            lblBusinessName.Name = "lblBusinessName";
            lblBusinessName.Size = new Size(146, 20);
            lblBusinessName.TabIndex = 1;
            lblBusinessName.Text = "Business Name";
            // 
            // lblInstructions
            // 
            lblInstructions.AutoSize = true;
            lblInstructions.Location = new Point(18, 80);
            lblInstructions.Margin = new Padding(4, 0, 4, 0);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new Size(342, 20);
            lblInstructions.TabIndex = 2;
            lblInstructions.Text = "Select the incentive you would like to delete:";
            // 
            // lvIncentives
            // 
            lvIncentives.Columns.AddRange(new ColumnHeader[] { colIncentiveType, colAmount, colDetails });
            lvIncentives.FullRowSelect = true;
            lvIncentives.Location = new Point(18, 108);
            lvIncentives.Margin = new Padding(4, 5, 4, 5);
            lvIncentives.MultiSelect = false;
            lvIncentives.Name = "lvIncentives";
            lvIncentives.Size = new Size(564, 239);
            lvIncentives.TabIndex = 3;
            lvIncentives.UseCompatibleStateImageBehavior = false;
            lvIncentives.View = View.Details;
            lvIncentives.SelectedIndexChanged += lvIncentives_SelectedIndexChanged;
            // 
            // colIncentiveType
            // 
            colIncentiveType.Text = "Type";
            colIncentiveType.Width = 120;
            // 
            // colAmount
            // 
            colAmount.Text = "Amount";
            colAmount.Width = 80;
            // 
            // colDetails
            // 
            colDetails.Text = "Details";
            colDetails.Width = 360;
            // 
            // btnDelete
            // 
            btnDelete.Enabled = false;
            btnDelete.Location = new Point(374, 358);
            btnDelete.Margin = new Padding(4, 5, 4, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 35);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(482, 358);
            btnCancel.Margin = new Padding(4, 5, 4, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // SelectIncentiveToDelete
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 411);
            Controls.Add(btnCancel);
            Controls.Add(btnDelete);
            Controls.Add(lvIncentives);
            Controls.Add(lblInstructions);
            Controls.Add(lblBusinessName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SelectIncentiveToDelete";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Delete Incentive";
            Load += SelectIncentiveToDelete_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBusinessName;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.ListView lvIncentives;
        private System.Windows.Forms.ColumnHeader colIncentiveType;
        private System.Windows.Forms.ColumnHeader colAmount;
        private System.Windows.Forms.ColumnHeader colDetails;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
    }
}