namespace PresentationLayer
{
    partial class frmHelp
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
            lblHelpPage = new Label();
            lblHelpText = new Label();
            SuspendLayout();
            // 
            // lblHelpPage
            // 
            lblHelpPage.AutoSize = true;
            lblHelpPage.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHelpPage.Location = new Point(29, 42);
            lblHelpPage.Name = "lblHelpPage";
            lblHelpPage.Size = new Size(417, 45);
            lblHelpPage.TabIndex = 0;
            lblHelpPage.Text = "How to use Patriot Thanks";
            // 
            // lblHelpText
            // 
            lblHelpText.BorderStyle = BorderStyle.Fixed3D;
            lblHelpText.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHelpText.Location = new Point(33, 109);
            lblHelpText.Name = "lblHelpText";
            lblHelpText.Size = new Size(413, 228);
            lblHelpText.TabIndex = 1;
            lblHelpText.Text = "To begin, either log in or create a new\r\n" +
                               "registration. Once registration is complete\r\n" +
                               "and you can log in, you will have access\r\n" +
                               "to the full features of Patriot Thanks. You\r\n" +
                               "will be able to search or add business or\r\n" +
                               "incentives for those businesses. You will\r\n" +
                               "also be able to view, update, or delete\r\n" +
                               "your profile.";
            lblHelpText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmHelp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(479, 369);
            Controls.Add(lblHelpText);
            Controls.Add(lblHelpPage);
            Name = "frmHelp";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Patriot Thanks Help";
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private Label lblHelpPage;
        private Label lblHelpText;
    }
}