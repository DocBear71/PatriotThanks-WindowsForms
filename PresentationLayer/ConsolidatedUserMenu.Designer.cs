namespace PresentationLayer
{
    partial class ConsolidatedUserMenu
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
            lblUserTitle = new Label();
            lblUser = new Label();
            pnlHeader = new Panel();
            pnlBusinessButtons = new Panel();
            btnViewABusiness = new Button();
            btnViewAllBusinesses = new Button();
            lblBusinessSection = new Label();
            btnAddBus = new Button();
            btnUpdateBus = new Button();
            pnlIncentivesButtons = new Panel();
            btnViewAllIncentives = new Button();
            btnViewAnIncentive = new Button();
            lblIncentivesSection = new Label();
            btnAddIncentive = new Button();
            btnUpdateIncentive = new Button();
            pnlPersonalButtons = new Panel();
            lblPersonalSection = new Label();
            btnViewYourProfile = new Button();
            btnUpdateProfile = new Button();
            btnDeleteProfile = new Button();
            btnLogOut = new Button();
            pnlHeader.SuspendLayout();
            pnlBusinessButtons.SuspendLayout();
            pnlIncentivesButtons.SuspendLayout();
            pnlPersonalButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(21, 23);
            lblTitle.Margin = new Padding(5, 0, 5, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(279, 39);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "User Dashboard";
            // 
            // lblUserTitle
            // 
            lblUserTitle.AutoSize = true;
            lblUserTitle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserTitle.Location = new Point(23, 83);
            lblUserTitle.Margin = new Padding(5, 0, 5, 0);
            lblUserTitle.Name = "lblUserTitle";
            lblUserTitle.Size = new Size(123, 20);
            lblUserTitle.TabIndex = 1;
            lblUserTitle.Text = "Logged in as:";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUser.Location = new Point(159, 83);
            lblUser.Margin = new Padding(5, 0, 5, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(45, 20);
            lblUser.TabIndex = 2;
            lblUser.Text = "User";
            // 
            // pnlHeader
            // 
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUserTitle);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Location = new Point(16, 19);
            pnlHeader.Margin = new Padding(5, 4, 5, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(640, 130);
            pnlHeader.TabIndex = 3;
            // 
            // pnlBusinessButtons
            // 
            pnlBusinessButtons.BorderStyle = BorderStyle.FixedSingle;
            pnlBusinessButtons.Controls.Add(btnViewABusiness);
            pnlBusinessButtons.Controls.Add(btnViewAllBusinesses);
            pnlBusinessButtons.Controls.Add(lblBusinessSection);
            pnlBusinessButtons.Controls.Add(btnAddBus);
            pnlBusinessButtons.Controls.Add(btnUpdateBus);
            pnlBusinessButtons.Location = new Point(16, 159);
            pnlBusinessButtons.Margin = new Padding(5, 4, 5, 4);
            pnlBusinessButtons.Name = "pnlBusinessButtons";
            pnlBusinessButtons.Size = new Size(306, 325);
            pnlBusinessButtons.TabIndex = 5;
            // 
            // btnViewABusiness
            // 
            btnViewABusiness.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewABusiness.Location = new Point(26, 113);
            btnViewABusiness.Margin = new Padding(5, 4, 5, 4);
            btnViewABusiness.Name = "btnViewABusiness";
            btnViewABusiness.Size = new Size(254, 53);
            btnViewABusiness.TabIndex = 1;
            btnViewABusiness.Text = "View a Business";
            btnViewABusiness.UseVisualStyleBackColor = true;
            btnViewABusiness.Click += btnViewABusiness_Click;
            // 
            // btnViewAllBusinesses
            // 
            btnViewAllBusinesses.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewAllBusinesses.Location = new Point(26, 47);
            btnViewAllBusinesses.Margin = new Padding(5, 4, 5, 4);
            btnViewAllBusinesses.Name = "btnViewAllBusinesses";
            btnViewAllBusinesses.Size = new Size(254, 53);
            btnViewAllBusinesses.TabIndex = 0;
            btnViewAllBusinesses.Text = "View All Businesses";
            btnViewAllBusinesses.UseVisualStyleBackColor = true;
            btnViewAllBusinesses.Click += btnViewAllBusinesses_Click;
            // 
            // lblBusinessSection
            // 
            lblBusinessSection.AutoSize = true;
            lblBusinessSection.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusinessSection.Location = new Point(5, 8);
            lblBusinessSection.Margin = new Padding(5, 0, 5, 0);
            lblBusinessSection.Name = "lblBusinessSection";
            lblBusinessSection.Size = new Size(199, 20);
            lblBusinessSection.TabIndex = 6;
            lblBusinessSection.Text = "Business Management";
            // 
            // btnAddBus
            // 
            btnAddBus.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddBus.Location = new Point(26, 180);
            btnAddBus.Margin = new Padding(5, 4, 5, 4);
            btnAddBus.Name = "btnAddBus";
            btnAddBus.Size = new Size(254, 53);
            btnAddBus.TabIndex = 2;
            btnAddBus.Text = "Add a Business";
            btnAddBus.UseVisualStyleBackColor = true;
            btnAddBus.Click += btnAddBus_Click;
            // 
            // btnUpdateBus
            // 
            btnUpdateBus.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateBus.Location = new Point(26, 247);
            btnUpdateBus.Margin = new Padding(5, 4, 5, 4);
            btnUpdateBus.Name = "btnUpdateBus";
            btnUpdateBus.Size = new Size(254, 53);
            btnUpdateBus.TabIndex = 3;
            btnUpdateBus.Text = "Update a Business";
            btnUpdateBus.UseVisualStyleBackColor = true;
            btnUpdateBus.Click += btnUpdateBus_Click;
            // 
            // pnlIncentivesButtons
            // 
            pnlIncentivesButtons.BorderStyle = BorderStyle.FixedSingle;
            pnlIncentivesButtons.Controls.Add(btnViewAllIncentives);
            pnlIncentivesButtons.Controls.Add(btnViewAnIncentive);
            pnlIncentivesButtons.Controls.Add(lblIncentivesSection);
            pnlIncentivesButtons.Controls.Add(btnAddIncentive);
            pnlIncentivesButtons.Controls.Add(btnUpdateIncentive);
            pnlIncentivesButtons.Location = new Point(350, 159);
            pnlIncentivesButtons.Margin = new Padding(5, 4, 5, 4);
            pnlIncentivesButtons.Name = "pnlIncentivesButtons";
            pnlIncentivesButtons.Size = new Size(306, 325);
            pnlIncentivesButtons.TabIndex = 6;
            // 
            // btnViewAllIncentives
            // 
            btnViewAllIncentives.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewAllIncentives.Location = new Point(25, 47);
            btnViewAllIncentives.Margin = new Padding(5, 4, 5, 4);
            btnViewAllIncentives.Name = "btnViewAllIncentives";
            btnViewAllIncentives.Size = new Size(254, 53);
            btnViewAllIncentives.TabIndex = 4;
            btnViewAllIncentives.Text = "View All Incentives";
            btnViewAllIncentives.UseVisualStyleBackColor = true;
            btnViewAllIncentives.Click += btnViewAllIncentives_Click;
            // 
            // btnViewAnIncentive
            // 
            btnViewAnIncentive.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewAnIncentive.Location = new Point(27, 113);
            btnViewAnIncentive.Margin = new Padding(5, 4, 5, 4);
            btnViewAnIncentive.Name = "btnViewAnIncentive";
            btnViewAnIncentive.Size = new Size(254, 53);
            btnViewAnIncentive.TabIndex = 5;
            btnViewAnIncentive.Text = "View a Business Incentive";
            btnViewAnIncentive.UseVisualStyleBackColor = true;
            btnViewAnIncentive.Click += btnViewAnIncentive_Click;
            // 
            // lblIncentivesSection
            // 
            lblIncentivesSection.AutoSize = true;
            lblIncentivesSection.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIncentivesSection.Location = new Point(5, 8);
            lblIncentivesSection.Margin = new Padding(5, 0, 5, 0);
            lblIncentivesSection.Name = "lblIncentivesSection";
            lblIncentivesSection.Size = new Size(206, 20);
            lblIncentivesSection.TabIndex = 7;
            lblIncentivesSection.Text = "Incentives Management";
            // 
            // btnAddIncentive
            // 
            btnAddIncentive.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddIncentive.Location = new Point(27, 180);
            btnAddIncentive.Margin = new Padding(5, 4, 5, 4);
            btnAddIncentive.Name = "btnAddIncentive";
            btnAddIncentive.Size = new Size(254, 53);
            btnAddIncentive.TabIndex = 6;
            btnAddIncentive.Text = "Add an Incentive";
            btnAddIncentive.UseVisualStyleBackColor = true;
            btnAddIncentive.Click += btnAddIncentive_Click;
            // 
            // btnUpdateIncentive
            // 
            btnUpdateIncentive.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateIncentive.Location = new Point(27, 247);
            btnUpdateIncentive.Margin = new Padding(5, 4, 5, 4);
            btnUpdateIncentive.Name = "btnUpdateIncentive";
            btnUpdateIncentive.Size = new Size(254, 53);
            btnUpdateIncentive.TabIndex = 7;
            btnUpdateIncentive.Text = "Update an Incentive";
            btnUpdateIncentive.UseVisualStyleBackColor = true;
            btnUpdateIncentive.Click += btnUpdateIncentive_Click;
            // 
            // pnlPersonalButtons
            // 
            pnlPersonalButtons.BorderStyle = BorderStyle.FixedSingle;
            pnlPersonalButtons.Controls.Add(lblPersonalSection);
            pnlPersonalButtons.Controls.Add(btnViewYourProfile);
            pnlPersonalButtons.Controls.Add(btnUpdateProfile);
            pnlPersonalButtons.Controls.Add(btnDeleteProfile);
            pnlPersonalButtons.Location = new Point(16, 512);
            pnlPersonalButtons.Margin = new Padding(5, 4, 5, 4);
            pnlPersonalButtons.Name = "pnlPersonalButtons";
            pnlPersonalButtons.Size = new Size(306, 250);
            pnlPersonalButtons.TabIndex = 7;
            // 
            // lblPersonalSection
            // 
            lblPersonalSection.AutoSize = true;
            lblPersonalSection.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPersonalSection.Location = new Point(5, 8);
            lblPersonalSection.Margin = new Padding(5, 0, 5, 0);
            lblPersonalSection.Name = "lblPersonalSection";
            lblPersonalSection.Size = new Size(108, 20);
            lblPersonalSection.TabIndex = 8;
            lblPersonalSection.Text = "Your Profile";
            // 
            // btnViewYourProfile
            // 
            btnViewYourProfile.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnViewYourProfile.Location = new Point(26, 47);
            btnViewYourProfile.Margin = new Padding(5, 4, 5, 4);
            btnViewYourProfile.Name = "btnViewYourProfile";
            btnViewYourProfile.Size = new Size(254, 53);
            btnViewYourProfile.TabIndex = 8;
            btnViewYourProfile.Text = "View Your Profile";
            btnViewYourProfile.UseVisualStyleBackColor = true;
            btnViewYourProfile.Click += btnViewYourProfile_Click;
            // 
            // btnUpdateProfile
            // 
            btnUpdateProfile.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateProfile.Location = new Point(26, 113);
            btnUpdateProfile.Margin = new Padding(5, 4, 5, 4);
            btnUpdateProfile.Name = "btnUpdateProfile";
            btnUpdateProfile.Size = new Size(254, 53);
            btnUpdateProfile.TabIndex = 9;
            btnUpdateProfile.Text = "Update Your Profile";
            btnUpdateProfile.UseVisualStyleBackColor = true;
            btnUpdateProfile.Click += btnUpdateProfile_Click;
            // 
            // btnDeleteProfile
            // 
            btnDeleteProfile.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeleteProfile.Location = new Point(26, 180);
            btnDeleteProfile.Margin = new Padding(5, 4, 5, 4);
            btnDeleteProfile.Name = "btnDeleteProfile";
            btnDeleteProfile.Size = new Size(254, 53);
            btnDeleteProfile.TabIndex = 10;
            btnDeleteProfile.Text = "Delete Your Profile";
            btnDeleteProfile.UseVisualStyleBackColor = true;
            btnDeleteProfile.Click += btnDeleteProfile_Click;
            // 
            // btnLogOut
            // 
            btnLogOut.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogOut.Location = new Point(428, 693);
            btnLogOut.Margin = new Padding(5, 4, 5, 4);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(134, 53);
            btnLogOut.TabIndex = 11;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // ConsolidatedUserMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(672, 795);
            Controls.Add(pnlHeader);
            Controls.Add(pnlBusinessButtons);
            Controls.Add(pnlIncentivesButtons);
            Controls.Add(pnlPersonalButtons);
            Controls.Add(btnLogOut);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(5, 4, 5, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ConsolidatedUserMenu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "User Dashboard";
            Load += ConsolidatedUserMenu_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBusinessButtons.ResumeLayout(false);
            pnlBusinessButtons.PerformLayout();
            pnlIncentivesButtons.ResumeLayout(false);
            pnlIncentivesButtons.PerformLayout();
            pnlPersonalButtons.ResumeLayout(false);
            pnlPersonalButtons.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlBusinessButtons;
        private System.Windows.Forms.Label lblBusinessSection;
        private System.Windows.Forms.Button btnAddBus;
        private System.Windows.Forms.Button btnUpdateBus;
        private System.Windows.Forms.Panel pnlIncentivesButtons;
        private System.Windows.Forms.Label lblIncentivesSection;
        private System.Windows.Forms.Button btnAddIncentive;
        private System.Windows.Forms.Button btnUpdateIncentive;
        private System.Windows.Forms.Panel pnlPersonalButtons;
        private System.Windows.Forms.Label lblPersonalSection;
        private System.Windows.Forms.Button btnViewYourProfile;
        private System.Windows.Forms.Button btnUpdateProfile;
        private System.Windows.Forms.Button btnDeleteProfile;
        private System.Windows.Forms.Button btnLogOut;
        private Button btnViewAllBusinesses;
        private Button btnViewABusiness;
        private Button btnViewAllIncentives;
        private Button btnViewAnIncentive;
    }
}