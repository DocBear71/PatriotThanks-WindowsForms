using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataAccessLayer;
using DataDomain;
using LogicLayer;
using static DataDomain.Enumerations;

namespace PresentationLayer
{
    public partial class ConsolidatedUserMenu : Form
    {
        private readonly IncentiveManager _incentiveManager;

        public ConsolidatedUserMenu()
        {
            InitializeComponent();
            _incentiveManager = new IncentiveManager();
        }

        private void ConsolidatedUserMenu_Load(object sender, EventArgs e)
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
            if (LoginSessionManager.currentUser == null)
            {
                MessageBox.Show("You must be logged in to update your profile.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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

        private void btnDeleteProfile_Click(object sender, EventArgs e)
        {
            if (LoginSessionManager.currentUser == null)
            {
                MessageBox.Show("You must be logged in to delete your profile.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete your profile? This action cannot be undone.",
                "Confirm Profile Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Registrar registrar = new Registrar();
                    List<User> users = registrar.RestoreUsers();

                    string userEmail = LoginSessionManager.currentUser.Email;
                    int initialCount = users.Count;
                    users = users.Where(u => u.Email != userEmail).ToList();

                    if (users.Count == initialCount)
                    {
                        MessageBox.Show("Could not find your profile in the system.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    bool saved = registrar.SaveUserList(users);
                    if (saved)
                    {
                        MessageBox.Show("Your profile has been deleted. You will be logged out now.",
                            "Profile Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoginSessionManager.currentUser = null;
                        this.Close();


                        Form loginForm = new Login();
                        loginForm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete your profile. Please try again later.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    LoginSessionManager.currentUser = null;
                    this.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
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
                        using (var businessDetails = new BusinessDetails(searchForm.SelectedBusiness))
                        {
                            businessDetails.ShowDialog(this);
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
                using (var searchForm = new SearchBusiness(true))
                {
                    if (searchForm.ShowDialog() == DialogResult.OK && searchForm.SelectedBusiness != null)
                    {
                        List<IncentiveDiscount> incentives = _incentiveManager.GetIncentivesForBusiness(searchForm.SelectedBusiness);

                        if (incentives == null || incentives.Count == 0)
                        {
                            MessageBox.Show("No incentives found for this business.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        using (var viewForm = new ViewBusinessIncentives(searchForm.SelectedBusiness))
                        {
                            viewForm.ShowDialog(this);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error viewing business incentives: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                using (var searchForm = new SearchBusiness(true))
                {
                    if (searchForm.ShowDialog() == DialogResult.OK && searchForm.SelectedBusiness != null)
                    {
                        using (var addForm = new AddIncentive(searchForm.SelectedBusiness))
                        {
                            addForm.ShowDialog(this);
                        }
                    }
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
                using (var searchForm = new SearchBusiness(true))
                {
                    if (searchForm.ShowDialog() == DialogResult.OK && searchForm.SelectedBusiness != null)
                    {
                        List<LogicLayer.IncentiveDiscount> incentives = _incentiveManager.GetIncentivesForBusiness(searchForm.SelectedBusiness);

                        if (incentives.Count == 0)
                        {
                            MessageBox.Show("No incentives found for this business.", "Information",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }

                        using (var updateForm = new UpdateIncentive(searchForm.SelectedBusiness))
                        {
                            updateForm.ShowDialog(this);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating incentive: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            LoginSessionManager.currentUser = null;
            this.Close();
        }

        
    }
}