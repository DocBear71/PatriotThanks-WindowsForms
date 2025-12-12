using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using static DataDomain.Enumerations;

namespace LogicLayer
{
    public class UserRegistrationManager
    {
        private readonly Registrar _registrar;
        private readonly InputValidator _validator;

        public UserRegistrationManager()
        {
            _registrar = new Registrar();
            _validator = new InputValidator();
        }

        public (bool isValid, string errorMessage) ValidateRegistration(
            string title, 
            string firstName, 
            string lastName,
            string address1, 
            string address2, 
            string city,
            string state, 
            string zip, 
            string status,
            string email, 
            string password, 
            string confirmPassword,
            string accessLevel,
            string securityCode = "")
        {
            var errors = _validator.ValidateAllFields(
                title, 
                firstName, 
                lastName, 
                address1, 
                address2,
                city, 
                state, 
                zip, 
                status, 
                email, 
                password,
                confirmPassword, 
                accessLevel, 
                securityCode
            );

            if (errors.Count > 0)
            {
                return (false, errors.First().Value);
            }

            return (true, string.Empty);
        }

        public (bool isValid, string errorMessage) ValidateUpdate(
            string title, 
            string firstName, 
            string lastName,
            string address1, 
            string address2, 
            string city,
            string state, 
            string zip, 
            string status,
            string email, 
            string accessLevel)
        {
            var errors = _validator.ValidateAllFieldsForUpdate(
                title, 
                firstName, 
                lastName, 
                address1, 
                address2,
                city, 
                state, 
                zip, 
                status, 
                email, 
                accessLevel
            );

            if (errors.Count > 0)
            {
                return (false, errors.First().Value);
            }

            return (true, string.Empty);
        }

        public bool RegisterUser(
            string title, 
            string firstName, 
            string lastName,
            string address1, 
            string address2, 
            string city,
            string state, 
            string zip, 
            string status,
            string email, 
            string password, 
            string accessLevel)
        {
            return _registrar.SaveUser(
                title, 
                firstName, 
                lastName, 
                address1, 
                address2,
                city, 
                state, 
                zip, 
                status, 
                email, 
                password, 
                accessLevel
            );
        }

        public bool UpdateUser(User originalUser,
            string title,
            string firstName,
            string lastName,
            string address1,
            string address2,
            string city,
            string state,
            string zip,
            string status,
            string accessLevel,
            bool updateAccess
            )
        {
            if (originalUser == null) return false;

            List<User> users = _registrar.RestoreUsers();

            User userToUpdate = users.FirstOrDefault(u => u.Email == originalUser.Email);

            if (userToUpdate == null) return false;

            userToUpdate.Title = title;
            userToUpdate.FirstName = firstName;
            userToUpdate.LastName = lastName;
            userToUpdate.Address1 = address1;
            userToUpdate.Address2 = address2;
            userToUpdate.City = city;
            userToUpdate.State = state;
            userToUpdate.Zip = zip;
            userToUpdate.Status = status;

            if (updateAccess)
            {
                userToUpdate.Access = Enumerations.GetEnumFromDescription<AccessLevel>(accessLevel);
            }

            return _registrar.SaveUserList(users);
        }
    }
}
