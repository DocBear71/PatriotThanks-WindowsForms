using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataDomain;
using LogicLayer;
using static DataDomain.Enumerations;

namespace PresentationLayer
{
    public partial class UserDetails : Form
    {
        private User user;
        private bool isCurrentUser = false;

        public UserDetails()
        {
            InitializeComponent();
        }

        public UserDetails(User user)
        {
            InitializeComponent();
            this.user = user;

            if (LoginSessionManager.currentUser != null &&
                LoginSessionManager.currentUser.Email == user.Email)
            {
                isCurrentUser = true;
            }
        }

        private void UserDetails_Load(object sender, EventArgs e)
        {
            if (user != null)
            {
                lblName.Text = $"{user.Title} {user.FirstName} {user.LastName}";
                lblEmail.Text = user.Email;

                lblTitle.Text = user.Title;
                lblFirstName.Text = user.FirstName;
                lblLastName.Text = user.LastName;
                lblAddress1.Text = user.Address1;
                lblAddress2.Text = !string.IsNullOrEmpty(user.Address2)
                    ? user.Address2
                    : "N/A";
                lblCity.Text = user.City;
                lblState.Text = user.State;
                lblZip.Text = user.Zip;
                lblStatus.Text = user.Status;
                lblAccessLevel.Text = user.Access.GetDescription();

                SetUpButtonPermissions();
            }
            else
            {
                MessageBox.Show("Error: Missing user information.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void SetUpButtonPermissions()
        {
            if (isCurrentUser ||
                (LoginSessionManager.currentUser != null &&
                LoginSessionManager.currentUser.Access == AccessLevel.ADMIN))
            {
                btnEdit.Visible = true;
            }
            else
            {
                btnEdit.Visible = false;
            }

            if ((LoginSessionManager.currentUser != null &&
                LoginSessionManager.currentUser.Access == AccessLevel.ADMIN && !isCurrentUser) ||
                isCurrentUser)
            {
                btnResetPassword.Visible = true;
            }
            else
            {
                btnResetPassword.Visible = false;
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                userRegistration editForm = new userRegistration();
                editForm.SetupForUpdate(user);
                editForm.ShowDialog();

                if (editForm.DialogResult == DialogResult.OK)
                {
                    Registrar registrar = new Registrar();
                    List<User> users = registrar.RestoreUsers();
                    user = users.FirstOrDefault(u => u.Email == user.Email);

                    UserDetails_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening edit form: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            try
            {
                using (var resetForm = new PasswordReset())
                {
                    if (resetForm.ShowDialog() == DialogResult.OK)
                    {
                        MessageBox.Show("Password has been reset successfully.",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resetting password: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}