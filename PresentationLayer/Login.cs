using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LogicLayer;
using DataDomain;
using static DataDomain.Enumerations;

namespace PresentationLayer
{
    public partial class Login : Form
    {
        private readonly UserManager _userManager;
        public Login()
        {
            InitializeComponent();
            _userManager = new UserManager();
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            resetScreen();
        }

        private void resetScreen()
        {
            txtUserName.Text = "";
            txtPassword.Text = "";
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string email = txtUserName.Text.Trim();
            string password = txtPassword.Text;
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                User authenticatedUser = _userManager.AuthenticateUser(email, password);
                if (authenticatedUser != null)
                {
                    LoginSessionManager.currentUser = authenticatedUser;
                    this.Hide();

                    if (authenticatedUser.Access == AccessLevel.ADMIN)
                    {
                        UserMenuAdmin adminMenu = new UserMenuAdmin();
                        adminMenu.Owner = this;
                        adminMenu.ShowDialog();
                    }
                    else
                    {
                        ConsolidatedUserMenu userMenu = new ConsolidatedUserMenu();
                        userMenu.Owner = this;
                        userMenu.ShowDialog();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid email or password. Please try again.", "Authentication Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            PasswordReset resetForm = new PasswordReset();
            resetForm.ShowDialog();
        }
    }
}
