using System;
using System.Collections.Generic;
using System.ComponentModel;
using DataDomain;
using LogicLayer;

namespace PresentationLayer
{
    public partial class UserMenuAdmin : Form
    {
        public bool IsForDelete;
        public bool IsForUpdate;
        private readonly IncentiveManager _incentiveManager;

        public UserMenuAdmin()
        {
            InitializeComponent();
            _incentiveManager = new IncentiveManager();
        }

        private void userMenuAdmin_Load(object sender, EventArgs e)
        {
            if (LoginSessionManager.currentUser != null)
            {
                lblUser.Text = $"{LoginSessionManager.currentUser.FirstName} {LoginSessionManager.currentUser.LastName}";
            }
            else
            {
                lblUser.Text = "Guest";
            }
        }

        private void btnViewAllUsers_Click(object sender, EventArgs e)
        {
            try
            {
                using (var viewAllForm = new ViewAllUsers())
                {
                    viewAllForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening View All Users: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewOneUser_Click(object sender, EventArgs e)
        {
            try
            {
                using (var searchForm = new SearchUser())
                {
                    searchForm.IsForUpdate = false;

                    searchForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Search User: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            userRegistration registrationForm = new userRegistration();
            registrationForm.Owner = this;
            registrationForm.ShowDialog();
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            try
            {
                using (var searchForm = new SearchUser())
                {
                    searchForm.IsForUpdate = true;

                    DialogResult result = searchForm.ShowDialog(this);

                    if (result == DialogResult.OK && searchForm.SelectedUser != null)
                    {
                        using (var updateForm = new userRegistration())
                        {
                            updateForm.SetupForUpdate(searchForm.SelectedUser);
                            updateForm.ShowDialog(this);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Update User: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            try
            {
                using (SearchUser searchForm = new SearchUser(true))
                {
                    DialogResult result = searchForm.ShowDialog();

                    if (result == DialogResult.OK && searchForm.SelectedUser != null)
                    {
                        User userToDelete = searchForm.SelectedUser;

                        if (LoginSessionManager.currentUser != null &&
                            LoginSessionManager.currentUser.Email == userToDelete.Email)
                        {
                            MessageBox.Show("You cannot delete your own account.", "Operation Not Allowed",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        DialogResult confirmResult = MessageBox.Show(
                            $"Are you sure you want to delete the user '{userToDelete.FirstName} {userToDelete.LastName}'?",
                            "Confirm Deletion",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (confirmResult == DialogResult.Yes)
                        {
                            Registrar registrar = new Registrar();
                            List<User> users = registrar.RestoreUsers();

                            bool userRemoved = false;
                            for (int i = 0; i < users.Count; i++)
                            {
                                if (users[i].Email == userToDelete.Email)
                                {
                                    users.RemoveAt(i);
                                    userRemoved = true;
                                    break;
                                }
                            }

                            if (userRemoved)
                            {
                                bool saved = registrar.SaveUserList(users);

                                if (saved)
                                {
                                    MessageBox.Show($"The user '{userToDelete.FirstName} {userToDelete.LastName}' has been deleted.",
                                        "User Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show("Failed to save changes after deleting the user.",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Failed to find the user in the system.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else if (result == DialogResult.OK)
                    {
                        MessageBox.Show("No user was selected.", "Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewAllBusinesses_Click(object sender, EventArgs e)
        {
            try
            {
                using (var viewAllForm = new ViewAllBusinesses())
                {
                    viewAllForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening View All Businesses: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewABusiness_Click(object sender, EventArgs e)
        {
            try
            {
                using (var searchForm = new SearchBusiness())
                {
                    searchForm.IsForUpdate = false;

                    DialogResult result = searchForm.ShowDialog(this);

                    if (result == DialogResult.OK && searchForm.SelectedBusiness != null)
                    {
                        using (var detailsForm = new BusinessDetails(searchForm.SelectedBusiness))
                        {
                            detailsForm.ShowDialog(this);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Search Business: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddBus_Click(object sender, EventArgs e)
        {
            NewBusiness newBusiness = new NewBusiness();
            newBusiness.ShowDialog();
        }

        private void btnUpdateBus_Click(object sender, EventArgs e)
        {
            try
            {
                using (var searchForm = new SearchBusiness())
                {
                    searchForm.IsForUpdate = true;

                    DialogResult result = searchForm.ShowDialog(this);

                    if (result == DialogResult.OK && searchForm.SelectedBusiness != null)
                    {
                        using (var updateForm = new NewBusiness(searchForm.SelectedBusiness))
                        {
                            updateForm.ShowDialog(this);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Update Business: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteBus_Click(object sender, EventArgs e)
        {
            try
            {
                using (SearchBusiness searchForm = new SearchBusiness(true))
                {
                    searchForm.Text = "Select Business to Delete";

                    DialogResult result = searchForm.ShowDialog();

                    if (result == DialogResult.OK && searchForm.SelectedBusiness != null)
                    {
                        Business businessToDelete = searchForm.SelectedBusiness;

                        DialogResult confirmResult = MessageBox.Show(
                            $"Are you sure you want to delete the business '{businessToDelete.BusinessName}'?",
                            "Confirm Deletion",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (confirmResult == DialogResult.Yes)
                        {
                            BusinessAdd businessAdd = new BusinessAdd();

                            bool deleted = businessAdd.DeleteBusiness(businessToDelete.BusinessId);

                            if (deleted)
                            {
                                MessageBox.Show($"The business '{businessToDelete.BusinessName}' has been deleted.",
                                    "Business Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Failed to delete the requested business. Please try again later.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else if (result == DialogResult.OK)
                    {
                        MessageBox.Show("No business was selected.", "Information",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnViewAllIncentives_Click(object sender, EventArgs e)
        {
            try
            {
                using (var viewAllForm = new ViewAllIncentives())
                {
                    viewAllForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening View All Incentives: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewAnIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                using (var searchForm = new SearchIncentives())
                {
                    searchForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error viewing incentives: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                using (var searchForm = new SearchIncentives(SearchIncentives.ActionMode.Add))
                {
                    searchForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding incentive: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                using (var searchForm = new SearchIncentives(SearchIncentives.ActionMode.Update))
                {
                    searchForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating incentive: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                using (var searchForm = new SearchIncentives(SearchIncentives.ActionMode.Delete))
                {
                    searchForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting incentive: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewYourProfile_Click(object sender, EventArgs e)
        {
            User user = LoginSessionManager.currentUser;

            using (var userDetails = new UserDetails(user))
            {
                userDetails.ShowDialog(this);
            }
        }

        private void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                Registrar registrar = new Registrar();
                List<User> users = registrar.RestoreUsers();

                User currentUserData = users.FirstOrDefault(u => u.Email == LoginSessionManager.currentUser.Email);

                if (currentUserData == null)
                {
                    MessageBox.Show("Could not find your profile in the system.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                userRegistration updateForm = new userRegistration();

                updateForm.SetupForUpdate(currentUserData);

                updateForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginSessionManager.currentUser = null;
            this.Close();
        }

    }
}
