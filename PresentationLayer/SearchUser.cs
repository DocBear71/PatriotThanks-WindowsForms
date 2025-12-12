using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LogicLayer;
using DataDomain;
using static DataDomain.Enumerations;
using Microsoft.VisualBasic.ApplicationServices;
using User = DataDomain.User;

namespace PresentationLayer
{
    public partial class SearchUser : Form
    {
        private List<User> _users;
        private bool _isForDelete = false;
        public User SelectedUser;
        private bool _isForUpdate = false;

        public SearchUser(bool isForDelete = false)
        {
            InitializeComponent();
            _isForDelete = isForDelete;

            if (_isForDelete)
            {
                btnViewDetails.Text = "Select for Deletion";
                this.Text = "Select User to Delete";
            }

            btnViewDetails.Enabled = false;

            this.AcceptButton = btnSearch;
        }

        public bool IsForUpdate
        {
            get { return _isForUpdate; }
            set
            {
                _isForUpdate = value;
                if (_isForUpdate)
                {
                    btnViewDetails.Text = "Select for Update";
                    this.Text = "Select User to Update";
                }
            }
        }

        private void SearchUser_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                Registrar registrar = new Registrar();
                _users = registrar.RestoreUsers();

                if (_users == null || _users.Count == 0)
                {
                    MessageBox.Show("No users found in the system.", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchTerm))
            {
                MessageBox.Show("Please enter a search term.", "Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lstSearchResults.Items.Clear();

            SelectedUser = null;
            btnViewDetails.Enabled = false;
            
            foreach (User user in _users)
            {
                if (user.FirstName.ToLower().Contains(searchTerm) ||
                    user.LastName.ToLower().Contains(searchTerm) ||
                    user.Email.ToLower().Contains(searchTerm))
                {
                    lstSearchResults.Items.Add($"{user.FirstName} {user.LastName} - {user.Email}");
                }
            }

            if (lstSearchResults.Items.Count == 0)
            {
                MessageBox.Show("No users match your search criteria.", "Search Results",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lstSearchResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedIndex = lstSearchResults.SelectedIndex;
            if (selectedIndex != -1)
            {
                string selectedItem = lstSearchResults.Items[selectedIndex].ToString();
                foreach (User user in _users)
                {
                    if (selectedItem.Contains(user.Email))
                    {
                        SelectedUser = user;

                        btnViewDetails.Enabled = true;
                        break;
                    }
                }
            }
            else
            {
                btnViewDetails.Enabled = false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (SelectedUser == null)
            {
                MessageBox.Show("Please select a user first.", "View Details",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_isForDelete || IsForUpdate)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                var userDetails = new UserDetails(SelectedUser);
                userDetails.ShowDialog();
            }
        }

        private void lstSearchResults_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (SelectedUser != null)
            {
                if (_isForDelete || IsForUpdate)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    var userDetails = new UserDetails(SelectedUser);
                    userDetails.ShowDialog();
                }
            }
        }
    }
}