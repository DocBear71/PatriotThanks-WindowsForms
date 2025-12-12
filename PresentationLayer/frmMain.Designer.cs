using System.Reflection.PortableExecutable;

namespace PresentationLayer
{
    partial class frmMain
    {
        private Panel pnlHeader;
        private Panel pnlButtons;
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnExit = new Button();
            picMain1 = new PictureBox();
            picMain2 = new PictureBox();
            btnRegister = new Button();
            btnLogin = new Button();
            fileToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            lblPatriot = new Label();
            lblStatusMessage = new ToolStripStatusLabel();
            pnlHeader = new Panel();
            pnlButtons = new Panel();
            statusStrip1 = new StatusStrip();
            menuStrip2 = new MenuStrip();
            fileToolStripMenuItem2 = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem1 = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)picMain1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMain2).BeginInit();
            pnlHeader.SuspendLayout();
            pnlButtons.SuspendLayout();
            statusStrip1.SuspendLayout();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.BackColor = SystemColors.GradientActiveCaption;
            btnExit.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(20, 195);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(360, 70);
            btnExit.TabIndex = 2;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // picMain1
            // 
            picMain1.ErrorImage = null;
            picMain1.InitialImage = null;
            picMain1.Location = new Point(32, 150);
            picMain1.Name = "picMain1";
            picMain1.Size = new Size(162, 285);
            picMain1.TabIndex = 2;
            picMain1.TabStop = false;
            // 
            // picMain2
            // 
            picMain2.ErrorImage = null;
            picMain2.InitialImage = null;
            picMain2.Location = new Point(606, 150);
            picMain2.Name = "picMain2";
            picMain2.Size = new Size(162, 285);
            picMain2.TabIndex = 3;
            picMain2.TabStop = false;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.GradientActiveCaption;
            btnRegister.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(20, 25);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(360, 70);
            btnRegister.TabIndex = 0;
            btnRegister.Text = "Registration";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.GradientActiveCaption;
            btnLogin.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.Location = new Point(20, 110);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(360, 70);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(32, 19);
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(32, 19);
            // 
            // lblPatriot
            // 
            lblPatriot.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPatriot.Location = new Point(155, 13);
            lblPatriot.Name = "lblPatriot";
            lblPatriot.Size = new Size(426, 74);
            lblPatriot.TabIndex = 7;
            lblPatriot.Text = "Patriot Thanks!";
            lblPatriot.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatusMessage
            // 
            lblStatusMessage.Name = "lblStatusMessage";
            lblStatusMessage.Size = new Size(112, 17);
            lblStatusMessage.Text = "toolStripStatusLabel";
            // 
            // pnlHeader
            // 
            pnlHeader.BorderStyle = BorderStyle.FixedSingle;
            pnlHeader.Controls.Add(lblPatriot);
            pnlHeader.Location = new Point(32, 35);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(736, 100);
            pnlHeader.TabIndex = 0;
            // 
            // pnlButtons
            // 
            pnlButtons.BorderStyle = BorderStyle.FixedSingle;
            pnlButtons.Controls.Add(btnRegister);
            pnlButtons.Controls.Add(btnLogin);
            pnlButtons.Controls.Add(btnExit);
            pnlButtons.Location = new Point(200, 150);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(400, 285);
            pnlButtons.TabIndex = 1;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatusMessage });
            statusStrip1.Location = new Point(0, 457);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 6;
            statusStrip1.Text = "statusStrip1";
            // 
            // menuStrip2
            // 
            menuStrip2.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem2 });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(800, 24);
            menuStrip2.TabIndex = 7;
            menuStrip2.Text = "menuStrip2";
            // 
            // fileToolStripMenuItem2
            // 
            fileToolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem, helpToolStripMenuItem1 });
            fileToolStripMenuItem2.Name = "fileToolStripMenuItem2";
            fileToolStripMenuItem2.Size = new Size(37, 20);
            fileToolStripMenuItem2.Text = "File";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(180, 22);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem1
            // 
            helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
            helpToolStripMenuItem1.Size = new Size(180, 22);
            helpToolStripMenuItem1.Text = "Help";
            helpToolStripMenuItem1.Click += helpToolStripMenuItem_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(800, 479);
            Controls.Add(statusStrip1);
            Controls.Add(pnlHeader);
            Controls.Add(pnlButtons);
            Controls.Add(picMain1);
            Controls.Add(picMain2);
            Controls.Add(menuStrip2);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimumSize = new Size(800, 450);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Patriot Thanks Application";
            Load += frmMain_Load;
            ((System.ComponentModel.ISupportInitialize)picMain1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMain2).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private PictureBox picMain1;
        private PictureBox picMain2;
        private Button btnRegister;
        private Button btnLogin;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private Label lblPatriot;
        private ToolStripStatusLabel lblStatusMessage;
        private StatusStrip statusStrip1;
        private MenuStrip menuStrip2;
        private ToolStripMenuItem fileToolStripMenuItem2;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem1;
    }
}
