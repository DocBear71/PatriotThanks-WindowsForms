using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DataDomain.Enumerations;

namespace DataDomain
{
    public class Business
    {
        public string BusinessId { get; set; }

        public string BusinessName { get; set; }

        public string BusinessAddress1 { get; set; }

        public string BusinessAddress2 { get; set; }

        public string BusinessCity { get; set; }

        public string BusinessState { get; set; }

        public string BusinessZip { get; set; }

        public BusinessType Type { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime BusinessDateAdded { get; set; }
    }
}
