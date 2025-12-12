using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LogicLayer;
using DataDomain;

namespace PresentationLayer
{
    public partial class ViewAllUsers : Form
    {
        private readonly Registrar _registrar;
        private List<User> _users;

        public ViewAllUsers()
        {
            InitializeComponent();
            _registrar = new Registrar();
            LoadAllUsers();
        }

        private void LoadAllUsers()
        {
            try
            {
                _users = _registrar.RestoreUsers();
                DisplayUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayUsers()
        {
            lstUsers.Items.Clear();

            if (_users == null || _users.Count == 0)
            {
                MessageBox.Show("No users found in the system.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (User user in _users)
            {
                lstUsers.Items.Add($"{user.FirstName} {user.LastName} - {user.Email}");
            }
        }

        private void lstUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstUsers.SelectedIndex != -1)
            {
                DisplayUserDetails(_users[lstUsers.SelectedIndex]);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllUsers();
        }

        private void DisplayUserDetails(User user)
        {
            lblUserName.Text = $"{user.Title} {user.FirstName} {user.LastName}";
            lblAddress.Text = user.Address1;
            if (!string.IsNullOrEmpty(user.Address2))
                lblAddress.Text += ", " + user.Address2;
            lblCityStateZip.Text = $"{user.City}, {user.State} {user.Zip}";
            lblEmail.Text = $"Email: {user.Email}";
            lblStatus.Text = $"Status: {user.Status}";
            lblAccess.Text = $"Access Level: {user.Access}";
            lblDateRegistered.Text = $"Registered: {user.RegistrationDate:MM/dd/yyyy}";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}