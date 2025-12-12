using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public static class LoginSessionManager
    {
        public static User currentUser { get; set; } = null;
    }
}
