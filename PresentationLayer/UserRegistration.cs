using System.IO;
using System.Reflection;
using System.Resources;
using DataDomain;
using LogicLayer;
using static DataDomain.Enumerations;

namespace PresentationLayer
{
    public partial class userRegistration : Form
    {
        private User userToEdit = null;
        private User originalUserData = null;
        private bool IsUpdateMode = false;
        private ResourceManager _rm = new ResourceManager(
            "PresentationLayer.ImageResources", Assembly.GetExecutingAssembly());

        public userRegistration()
        {
            InitializeComponent();
            InitializePasswordRequirements();
            cboChooseAccess.SelectedIndexChanged += CboChooseAccess_SelectedIndexChanged;
            lblStatusMessage.Text = "Please complete all fields to register for an account.";
            

        }

        private void CboChooseAccess_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedAccess = cboChooseAccess.Text;
            bool isAdmin = (selectedAccess == "Administrator" || selectedAccess == "ADMIN");

            lblAdminSecurityCode.Visible = isAdmin;
            txtAdminSecurityCode.Visible = isAdmin;
        }

        // Passwrod requirements method. This will check to make sure the password
        // meets the requirements that I have set forth, which includes: 
        // 1. At least 8 characters
        // 2. At least one uppercase letter
        // 3. At least one lowercase letter
        // 4. At least one number
        // 5. At least one special character
        private void InitializePasswordRequirements()
        {
            // here, I set the initial text for my requirement labels
            lblLengthRequirement.Text = "✗ At least 8 characters";
            lblUppercaseRequirement.Text = "✗ At least one uppercase letter";
            lblLowercaseRequirement.Text = "✗ At least one lowercase letter";
            lblDigitRequirement.Text = "✗ At least one number";
            lblSpecialCharRequirement.Text = "✗ At least one special character";

            // I then set the initial colors to red which means that the requirements not met
            // along with the "✗" symbol that I have displayed as well.
            lblLengthRequirement.ForeColor = Color.Red;
            lblUppercaseRequirement.ForeColor = Color.Red;
            lblLowercaseRequirement.ForeColor = Color.Red;
            lblDigitRequirement.ForeColor = Color.Red;
            lblSpecialCharRequirement.ForeColor = Color.Red;

            // The groupbox that I use to display the requirements is initally hidden
            gbPasswordRequirements.Visible = false;

            // When the user focuses on the password text field, the requirements will show until
            // the user meets the requirements and submits the final registration form.
            txtPassword.Enter += TxtPassword_Enter;
            txtPassword.TextChanged += TxtPassword_TextChanged;
        }

        private void TxtPassword_Enter(object sender, EventArgs e)
        {
            // This will mark the requirements as visible once the user focuses on the password field.
            gbPasswordRequirements.Visible = true;
        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            // As the user types in their password, the groupbox of requiremenst will update in real time
            // by calling the following updatePasswordRequirements method.
            UpdatePasswordRequirements(txtPassword.Text);
        }

        // This method will update the password requirements in real time as the user types in their password.
        // The method will check, via the LogicLayer, for my defined requirements and update them accordingly.
        // These requirements were originally located here, but I relocated them to the LogicLayer where they 
        // belong. I then call the methods from my InputValidator class to check these requirements.
        private void UpdatePasswordRequirements(string password)
        {
            // This section will check for the minimum length of 8 charachters and will update the 
            // requirement if this is met by changing the color to green and the "✗" to a "✓".
            bool hasLength = InputValidator.HasMinimumLength(password);
            lblLengthRequirement.ForeColor = hasLength ? Color.Green : Color.Red;
            lblLengthRequirement.Text = (hasLength ? "✓" : "✗") + " At least 8 characters";

            // This section will check for at least one uppercase letter and will update the
            // requiremetns accordingly.
            bool hasUppercase = InputValidator.HasUppercase(password);
            lblUppercaseRequirement.ForeColor = hasUppercase ? Color.Green : Color.Red;
            lblUppercaseRequirement.Text = (hasUppercase ? "✓" : "✗") + " At least one uppercase letter";

            // This section is checking to make sure that there is at least one lowercase letter
            // within the password, and the requirements will be updated as well.
            bool hasLowercase = InputValidator.HasLowercase(password);
            lblLowercaseRequirement.ForeColor = hasLowercase ? Color.Green : Color.Red;
            lblLowercaseRequirement.Text = (hasLowercase ? "✓" : "✗") + " At least one lowercase letter";

            // This section will check the password for at least one digit and update the requirements as needed.
            bool hasDigit = InputValidator.HasDigit(password);
            lblDigitRequirement.ForeColor = hasDigit ? Color.Green : Color.Red;
            lblDigitRequirement.Text = (hasDigit ? "✓" : "✗") + " At least one number";

            // Finally, the password checker will verify that a special charachter is located within the password.
            // Originally, I found this just involved negating the char.IsLetterOrDigit which normally looks for 
            // letters and digits, but by negating it, I can check for special characters. Unfortunately, this lamda
            // expression (password.Any(c => !char.IsLetterOrDigit(c)) also includes whitespace charachters, punctuation,
            // and other special characters that are not normally considered special characters. I therefore updated
            // this to only check for my list of special characters "!@#$%^&*<>/?", and commented out the original line.
            // bool hasSpecialChar = password.Any(c => !char.IsLetterOrDigit(c));
            bool hasSpecialChar = InputValidator.HasSpecialChar(password);
            lblSpecialCharRequirement.ForeColor = hasSpecialChar ? Color.Green : Color.Red;
            lblSpecialCharRequirement.Text = (hasSpecialChar ? "✓" : "✗") + " At least one special character";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            resetScreen();
        }


        private void resetScreen()
        {
            cboChooseTitle.SelectedIndex = 0;
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtAddress1.Text = "";
            txtAddress2.Text = "";
            txtCity.Text = "";
            cboChooseState.SelectedIndex = 0;
            txtZip.Text = "";
            cboChooseStatus.SelectedIndex = 0;
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            cboChooseAccess.SelectedIndex = 0;
            lblAdminSecurityCode.Visible = false;
            txtAdminSecurityCode.Visible = false;
            txtAdminSecurityCode.Text = "";

            gbPasswordRequirements.Visible = false;
            


        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string securityCode = txtAdminSecurityCode.Text;
            // The InputValidator that I created in the LogicLayer will validate all of the fiels to make sure
            // that they are properly filled out. The validator will return the first erros tha tare found. If there are no
            // errors, a confermaion message box will pop up asking to confirm the information that was input into the fiels.
            // The registration will then be sumitted and saved to the csv file.
            var validator = new InputValidator();
            Dictionary<string, string> errors;
           

            if (IsUpdateMode)
            {
                errors = validator.ValidateAllFieldsForUpdate(
                    cboChooseTitle.Text,
                    txtFirstName.Text,
                    txtLastName.Text,
                    txtAddress1.Text,
                    txtAddress2.Text,
                    txtCity.Text,
                    cboChooseState.Text,
                    txtZip.Text,
                    cboChooseStatus.Text,
                    txtEmail.Text,
                    cboChooseAccess.Text
                );
            }
            else
            {
                errors = validator.ValidateAllFields(
                    cboChooseTitle.Text,
                    txtFirstName.Text,
                    txtLastName.Text,
                    txtAddress1.Text,
                    txtAddress2.Text,
                    txtCity.Text,
                    cboChooseState.Text,
                    txtZip.Text,
                    cboChooseStatus.Text,
                    txtEmail.Text,
                    txtPassword.Text,
                    txtConfirmPassword.Text,
                    cboChooseAccess.Text,
                    txtAdminSecurityCode.Text
                );
            }

            if (errors.Count > 0)
            {
                string firstError = errors.First().Value;
                MessageBox.Show(firstError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string confirmationMessage =
                $"Please confirm the following information is correct:\n\n" +
                $"Title: {cboChooseTitle.Text}\n" +
                $"First Name: {txtFirstName.Text}\n" +
                $"Last Name: {txtLastName.Text}\n" +
                $"Address: {txtAddress1.Text}\n" +
                (string.IsNullOrEmpty(txtAddress2.Text) ? "" : $"Address 2: {txtAddress2.Text}\n") +
                $"City: {txtCity.Text}\n" +
                $"State: {cboChooseState.Text}\n" +
                $"ZIP: {txtZip.Text}\n" +
                $"Status: {cboChooseStatus.Text}\n" +
                $"Email: {txtEmail.Text}\n" +
                $"Access Level: {cboChooseAccess.Text}\n\n" +
                (IsUpdateMode ? "Do you want to update this profile?" : "Do you want to submit this registration?");

            DialogResult result = MessageBox.Show(
                confirmationMessage,
                IsUpdateMode ? "Confirm Update" : "Confirm Registration",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    Registrar registrar = new Registrar();
                    State selectedState = Enumerations.GetEnumFromDescription<State>(cboChooseState.Text);

                    bool saved;

                    if (IsUpdateMode)
                    {
                        List<User> users = registrar.RestoreUsers();

                        User userToUpdate = users.FirstOrDefault(u => u.Email == originalUserData.Email);
                        if (userToUpdate != null)
                        {
                            userToUpdate.Title = cboChooseTitle.Text;
                            userToUpdate.FirstName = txtFirstName.Text;
                            userToUpdate.LastName = txtLastName.Text;
                            userToUpdate.Address1 = txtAddress1.Text;
                            userToUpdate.Address2 = txtAddress2.Text;
                            userToUpdate.City = txtCity.Text;
                            userToUpdate.State = selectedState.ToString();
                            userToUpdate.Zip = txtZip.Text;
                            userToUpdate.Status = cboChooseStatus.Text;

                            if (LoginSessionManager.currentUser.Access == AccessLevel.ADMIN)
                            {
                                userToUpdate.Access = Enumerations.GetEnumFromDescription<AccessLevel>(cboChooseAccess.Text);
                            }

                            saved = registrar.SaveUserList(users);

                            if (LoginSessionManager.currentUser != null &&
                                LoginSessionManager.currentUser.Email == userToUpdate.Email)
                            {
                                LoginSessionManager.currentUser = userToUpdate;
                            }
                        }
                        else
                        {
                            MessageBox.Show("User not found in the system. Update failed.",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        saved = registrar.SaveUser(
                            cboChooseTitle.Text,
                            txtFirstName.Text,
                            txtLastName.Text,
                            txtAddress1.Text,
                            txtAddress2.Text,
                            txtCity.Text,
                            selectedState.ToString(),
                            txtZip.Text,
                            cboChooseStatus.Text,
                            txtEmail.Text,
                            txtPassword.Text,
                            cboChooseAccess.Text
                        );
                    }

                    if (saved)
                    {
                        MessageBox.Show(
                            IsUpdateMode ? "Profile updated successfully!" : "User Registration Successful!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(
                            IsUpdateMode ? "Failed to update profile. Please try again." : "Failed to save user data. Please try again.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                catch (ApplicationException ex)
                {
                    MessageBox.Show(
                        $"{(IsUpdateMode ? "Update" : "Registration")} failed: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"An unexpected error occurred: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void userRegistration_Load(object sender, EventArgs e)
        {
            try
            {
                InitializeComboBoxes();

                byte[] imageBytes = (byte[])_rm.GetObject("home_free");

                if (imageBytes != null)
                {
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        picSupport.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    picSupport.Image = ImageResources.flag3; 
                }

                picSupport.SizeMode = PictureBoxSizeMode.Zoom;

                if (IsUpdateMode && userToEdit != null)
                {
                    System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
                    timer.Interval = 100;
                    timer.Tick += (s, args) => {
                        timer.Stop();
                        SetComboBoxValues(userToEdit);
                    };
                    timer.Start();
                }
            }
            catch (Exception ex)
            {
                lblStatusMessage.Text = "Error loading form: " + ex.Message;
            }
        }

       
        private void SetComboBoxValues(User userData)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("Setting combo box values with delay...");

                for (int i = 0; i < cboChooseTitle.Items.Count; i++)
                {
                    if (cboChooseTitle.Items[i].ToString() == userData.Title)
                    {
                        cboChooseTitle.SelectedIndex = i;
                        System.Diagnostics.Debug.WriteLine($"Title set to index {i}: {cboChooseTitle.Items[i]}");
                        break;
                    }
                }

                string stateToFind = userData.State;
                if (userData.State == "NY") stateToFind = "New York";
                else if (userData.State == "IA") stateToFind = "Iowa";

                for (int i = 0; i < cboChooseState.Items.Count; i++)
                {
                    if (cboChooseState.Items[i].ToString() == stateToFind)
                    {
                        cboChooseState.SelectedIndex = i;
                        System.Diagnostics.Debug.WriteLine($"State set to index {i}: {cboChooseState.Items[i]}");
                        break;
                    }
                }

                for (int i = 0; i < cboChooseStatus.Items.Count; i++)
                {
                    if (cboChooseStatus.Items[i].ToString() == userData.Status)
                    {
                        cboChooseStatus.SelectedIndex = i;
                        System.Diagnostics.Debug.WriteLine($"Status set to index {i}: {cboChooseStatus.Items[i]}");
                        break;
                    }
                }

                string accessToFind = userData.Access.ToString();
                if (accessToFind == "ADMIN") accessToFind = "Administrator";

                for (int i = 0; i < cboChooseAccess.Items.Count; i++)
                {
                    if (cboChooseAccess.Items[i].ToString() == accessToFind)
                    {
                        cboChooseAccess.SelectedIndex = i;
                        System.Diagnostics.Debug.WriteLine($"Access set to index {i}: {cboChooseAccess.Items[i]}");
                        break;
                    }
                }

                if (LoginSessionManager.currentUser == null ||
                    LoginSessionManager.currentUser.Access != AccessLevel.ADMIN)
                {
                    cboChooseAccess.Enabled = false;
                }

                System.Diagnostics.Debug.WriteLine("Combo box values set with delay");

                this.Refresh();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting combo box values: {ex.Message}");
            }
        }

        public void SetupForUpdate(User userData)
        {
            try
            {
                this.userToEdit = userData;
                this.originalUserData = userData;
                this.IsUpdateMode = true;

                this.Text = "Update User Profile";
                lblStatusMessage.Text = "Update your profile information below. Email and password cannot be changed here.";

                txtFirstName.Text = userData.FirstName;
                txtLastName.Text = userData.LastName;
                txtAddress1.Text = userData.Address1;
                txtAddress2.Text = userData.Address2;
                txtCity.Text = userData.City;
                txtZip.Text = userData.Zip;
                txtEmail.Text = userData.Email;
                txtEmail.Enabled = false;
                txtPassword.Text = "";
                txtConfirmPassword.Text = "";
                txtPassword.Enabled = false;
                txtConfirmPassword.Enabled = false;
                gbPasswordRequirements.Visible = false;

                btnSubmit.Text = "Update Profile";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in SetupForUpdate: {ex.Message}");
                MessageBox.Show($"Error updating profile: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComboBoxes()
        {
            cboChooseTitle.Items.Clear();
            foreach (Title title in Enum.GetValues(typeof(Title)))
            {
                cboChooseTitle.Items.Add(title.GetDescription());
            }
            if (cboChooseTitle.Items.Count > 0)
                cboChooseTitle.SelectedIndex = 0;

            cboChooseState.Items.Clear();
            foreach (State state in Enum.GetValues(typeof(State)))
            {
                cboChooseState.Items.Add(state.GetDescription());
            }
            if (cboChooseState.Items.Count > 0)
                cboChooseState.SelectedIndex = 0;

            cboChooseStatus.Items.Clear();
            foreach (Status status in Enum.GetValues(typeof(Status)))
            {
                cboChooseStatus.Items.Add(status.GetDescription());
            }
            if (cboChooseStatus.Items.Count > 0)
                cboChooseStatus.SelectedIndex = 0;

            cboChooseAccess.Items.Clear();
            foreach (AccessLevel level in Enum.GetValues(typeof(AccessLevel)))
            {
                cboChooseAccess.Items.Add(level.GetDescription());
            }
            if (cboChooseAccess.Items.Count > 0)
                cboChooseAccess.SelectedIndex = 0;
        }
    }
}
