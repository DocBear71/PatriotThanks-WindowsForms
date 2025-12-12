using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayer
{
    public class ResetPasswordManager
    {
        private readonly Registrar _registrar;

        public ResetPasswordManager()
        {
            _registrar = new Registrar();
        }

        /// <summary>
        /// Requests a password reset for the given email, if it exists in the system
        /// </summary>
        /// <param name="email">The user's email address</param>
        /// <param name="token">Output parameter containing the reset token if user found</param>
        /// <returns>True if user was found, false otherwise</returns>
        public bool RequestPasswordReset(string email, out string token)
        {
            token = null;

            List<User> users = _registrar.RestoreUsers();

            User user = users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (user == null)
            {
                return false;
            }

            token = GenerateResetToken();

            // In a real application, I would store the token with an expiration time in a database
            // For this example, we'll just return the token

            return true;
        }

        /// <summary>
        /// Resets a user's password
        /// </summary>
        /// <param name="email">The user's email</param>
        /// <param name="newPassword">The new password</param>
        /// <returns>True if password was reset successfully</returns>
        public bool ResetPassword(string email, string newPassword)
        {
            List<User> users = _registrar.RestoreUsers();

            User user = users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (user == null)
            {
                return false;
            }

            user.Password = newPassword;

            return _registrar.SaveUserList(users);
        }

        /// <summary>
        /// Generates a random token for password reset
        /// </summary>
        /// <returns>A random 6-character alphanumeric token</returns>
        private string GenerateResetToken()
        {
            // Generate a 6-character alphanumeric token
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
