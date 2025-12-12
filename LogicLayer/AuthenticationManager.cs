using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayer
{
    public class AuthenticationManager
    {
        private readonly UserManager _userManager;

        public AuthenticationManager()
        {
            _userManager = new UserManager();
        }

        public (bool success, User user, string errorMessage) Authenticate(string email, string password)
        {
            
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return (false, null, "Please enter both email and password.");
            }

            try
            {
                User authenticatedUser = _userManager.AuthenticateUser(email, password);

                if (authenticatedUser != null)
                {
                    return (true, authenticatedUser, string.Empty);
                }
                else
                {
                    return (false, null, "Invalid email or password. Please try again.");
                }
            }
            catch (Exception ex)
            {
                return (false, null, $"Authentication error: {ex.Message}");
            }
        }

        public void SetCurrentUser(User user)
        {
            LoginSessionManager.currentUser = user;
        }

        public void Logout()
        {
            LoginSessionManager.currentUser = null;
        }
    }
}
