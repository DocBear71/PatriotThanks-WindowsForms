using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using DataDomain;
using static DataDomain.Enumerations;



namespace LogicLayer
{
    public class UserManager
    {
        private readonly DataAccessOperator _dataAccessOperator;
        private readonly InputValidator _inputValidator;

        public UserManager()
        {
            _dataAccessOperator = new DataAccessOperator();
            _inputValidator = new InputValidator();
        }

        public User AuthenticateUser(string email, string password)
        {
            if (!_inputValidator.IsValidEmail(email))
            {
                return null;
            }

            List<User> users = _dataAccessOperator.RestoreUsers();

            User authenticatedUser = users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            return authenticatedUser;
        }

        public static bool HasRequiredAccess(User currentUser, AccessLevel requiredLevel)
        {
            if (currentUser == null)
            {
                return false;
            }
            AccessLevel userLevel = currentUser.Access;

            if (userLevel == AccessLevel.ADMIN)
                return true;

            switch (requiredLevel)
            {
                case AccessLevel.Free:
                    return true; 

                case AccessLevel.Basic:
                    return userLevel == AccessLevel.Basic || 
                            userLevel == AccessLevel.Premium || 
                            userLevel == AccessLevel.VIP;

                case AccessLevel.Premium:
                    return userLevel == AccessLevel.Premium ||
                            userLevel == AccessLevel.VIP;

                case AccessLevel.VIP:
                    return userLevel == AccessLevel.VIP;

                default:
                    return false; 
            }
        }
    }
}
