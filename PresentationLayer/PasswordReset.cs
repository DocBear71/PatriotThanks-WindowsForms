using System;
using System.Windows.Forms;
using LogicLayer;
using DataDomain;

namespace PresentationLayer
{
    public partial class PasswordReset : Form
    {
        private readonly ResetPasswordManager _resetManager;
        private string _resetToken = null;
        private string _userEmail = null;
        private enum ResetState { EnterEmail, EnterToken, EnterNewPassword }
        private ResetState _currentState;

        public PasswordReset()
        {
            InitializeComponent();
            _resetManager = new ResetPasswordManager();
            SetupInitialState();
        }

        private void SetupInitialState()
        {
            _currentState = ResetState.EnterEmail;

            lblEmail.Visible = true;
            lblToken.Visible = false;
            lblNewPassword.Visible = false;
            lblConfirmPassword.Visible = false;
            lblPasswordRequirements.Visible = false;

            txtEmail.Visible = true;
            txtEmail.Text = "";
            txtToken.Visible = false;
            txtToken.Text = "";
            txtNewPassword.Visible = false;
            txtNewPassword.Text = "";
            txtConfirmPassword.Visible = false;
            txtConfirmPassword.Text = "";
            
            btnSubmit.Text = "Request Reset Token";
            btnCancel.Text = "Return to Login";

            pnlPasswordRequirements.Visible = false;
        }

        private void SetupTokenState()
        {
            _currentState = ResetState.EnterToken;

            lblEmail.Visible = false;
            txtEmail.Visible = false;
            
            lblToken.Visible = true;
            txtToken.Visible = true;
            
            btnSubmit.Text = "Verify Token";
            lblInstructions.Text = "A reset token has been generated. Please check your console (simulating email) and enter the token below:";
        }

        private void SetupPasswordState()
        {
            _currentState = ResetState.EnterNewPassword;

            lblToken.Visible = false;
            txtToken.Visible = false;
            
            lblNewPassword.Visible = true;
            txtNewPassword.Visible = true;
            lblConfirmPassword.Visible = true;
            txtConfirmPassword.Visible = true;
            lblPasswordRequirements.Visible = true;
            pnlPasswordRequirements.Visible = true;
            
            btnSubmit.Text = "Reset Password";
            lblInstructions.Text = "Please enter a new password that meets all the requirements:";
            
            txtNewPassword.TextChanged += TxtNewPassword_TextChanged;
        }

        private void TxtNewPassword_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordRequirements(txtNewPassword.Text);
        }

        private void UpdatePasswordRequirements(string password)
        {
            bool hasLength = InputValidator.HasMinimumLength(password);
            lblLengthRequirement.ForeColor = hasLength ? Color.Green : Color.Red;
            lblLengthRequirement.Text = (hasLength ? "✓" : "✗") + " At least 8 characters";

            bool hasUppercase = InputValidator.HasUppercase(password);
            lblUppercaseRequirement.ForeColor = hasUppercase ? Color.Green : Color.Red;
            lblUppercaseRequirement.Text = (hasUppercase ? "✓" : "✗") + " At least one uppercase letter";

            bool hasLowercase = InputValidator.HasLowercase(password);
            lblLowercaseRequirement.ForeColor = hasLowercase ? Color.Green : Color.Red;
            lblLowercaseRequirement.Text = (hasLowercase ? "✓" : "✗") + " At least one lowercase letter";

            bool hasDigit = InputValidator.HasDigit(password);
            lblDigitRequirement.ForeColor = hasDigit ? Color.Green : Color.Red;
            lblDigitRequirement.Text = (hasDigit ? "✓" : "✗") + " At least one number";

            bool hasSpecialChar = InputValidator.HasSpecialChar(password);
            lblSpecialCharRequirement.ForeColor = hasSpecialChar ? Color.Green : Color.Red;
            lblSpecialCharRequirement.Text = (hasSpecialChar ? "✓" : "✗") + " At least one special character";
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                switch (_currentState)
                {
                    case ResetState.EnterEmail:
                        HandleEmailSubmission();
                        break;
                    case ResetState.EnterToken:
                        HandleTokenSubmission();
                        break;
                    case ResetState.EnterNewPassword:
                        HandlePasswordSubmission();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HandleEmailSubmission()
        {
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter your email address.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var validator = new InputValidator();
            if (!validator.IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool userFound = _resetManager.RequestPasswordReset(email, out string token);
            if (!userFound)
            {
                MessageBox.Show("This email address is not registered in our system.", "User Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _resetToken = token;
            _userEmail = email;

            MessageBox.Show($"For testing purposes, your reset token is: {token}\n\nIn a real application, this would be sent to your email address.",
                "Token Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);

            SetupTokenState();
        }

        private void HandleTokenSubmission()
        {
            string enteredToken = txtToken.Text.Trim();
            if (string.IsNullOrEmpty(enteredToken))
            {
                MessageBox.Show("Please enter the reset token.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (enteredToken != _resetToken)
            {
                MessageBox.Show("Invalid token. Please try again.", "Token Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetupPasswordState();
        }

        private void HandlePasswordSubmission()
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            // Validate password
            var validator = new InputValidator();
            if (!validator.IsValidPassword(newPassword))
            {
                MessageBox.Show("Your password does not meet all the requirements.", "Password Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("The passwords do not match.", "Password Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool success = _resetManager.ResetPassword(_userEmail, newPassword);
            if (success)
            {
                MessageBox.Show("Your password has been successfully reset. You can now log in with your new password.", 
                    "Password Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to reset password. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}