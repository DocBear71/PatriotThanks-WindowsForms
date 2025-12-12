using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DataDomain.Enumerations;

namespace DataDomain
{
    public class User
    {
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Status { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public AccessLevel Access { get; set; }
        public DateTime RegistrationDate { get; set; }
        public User SelectedUser { get; private set; }
        public bool IsForUpdate { get; set; } = false;
        public bool IsForDelete { get; set; } = false;
    }
}
