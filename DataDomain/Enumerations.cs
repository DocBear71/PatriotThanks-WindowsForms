using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public static class Enumerations
    {
        public enum Title
        {
            [Description("Choose a Title")]
            Choose_a_Title,
            [Description("None")]
            None,
            [Description("Mr.")]
            Mr,
            [Description("Mrs.")]
            Mrs,
            [Description("Miss")]
            Miss,
            [Description("Ms.")]
            Ms,
            [Description("Dr.")]
            Dr
        }

        public enum State
        {
            [Description("Choose a State")]
            Choose,
            [Description("Alabama")]
            AL,
            [Description("Alaska")]
            AK,
            [Description("Arizona")]
            AZ,
            [Description("Arkansas")]
            AR,
            [Description("California")]
            CA,
            [Description("Colorado")]
            CO,
            [Description("Connecticut")]
            CT,
            [Description("Delaware")]
            DE,
            [Description("Florida")]
            FL,
            [Description("Georgia")]
            GA,
            [Description("Hawaii")]
            HI,
            [Description("Idaho")]
            ID,
            [Description("Illinois")]
            IL,
            [Description("Indiana")]
            IN,
            [Description("Iowa")]
            IA,
            [Description("Kansas")]
            KS,
            [Description("Kentucky")]
            KY,
            [Description("Louisiana")]
            LA,
            [Description("Maine")]
            ME,
            [Description("Maryland")]
            MD,
            [Description("Massachusetts")]
            MA,
            [Description("Michigan")]
            MI,
            [Description("Minnesota")]
            MN,
            [Description("Mississippi")]
            MS,
            [Description("Missouri")]
            MO,
            [Description("Montana")]
            MT,
            [Description("Nebraska")]
            NE,
            [Description("Nevada")]
            NV,
            [Description("New Hampshire")]
            NH,
            [Description("New Jersey")]
            NJ,
            [Description("New Mexico")]
            NM,
            [Description("New York")]
            NY,
            [Description("North Carolina")]
            NC,
            [Description("North Dakota")]
            ND,
            [Description("Ohio")]
            OH,
            [Description("Oklahoma")]
            OK,
            [Description("Oregon")]
            OR,
            [Description("Pennsylvania")]
            PA,
            [Description("Rhode Island")]
            RI,
            [Description("South Carolina")]
            SC,
            [Description("South Dakota")]
            SD,
            [Description("Tennessee")]
            TN,
            [Description("Texas")]
            TX,
            [Description("Utah")]
            UT,
            [Description("Vermont")]
            VT,
            [Description("Virginia")]
            VA,
            [Description("Washington")]
            WA,
            [Description("West Virginia")]
            WV,
            [Description("Wisconsin")]
            WI,
            [Description("Wyoming")]
            WY,
            [Description("District of Columbia")]
            DC
        }

        public enum Status
        {
            [Description("Choose a Status")]
            Choose_a_Status,
            [Description("Veteran")]
            Veteran,
            [Description("Active Duty")]
            Active_Duty,
            [Description("First Responder")]
            First_Responder,
            [Description("Spouse")]
            Spouse,
            [Description("Business Owner")]
            Business_Owner,
            [Description("Supporter")]
            Supporter
        }

        public enum AccessLevel
        {
            [Description("Choose an Access Level")]
            Choose_an_Access_Level,
            [Description("Free")]
            Free,
            [Description("Basic")]
            Basic,
            [Description("Premium")]
            Premium,
            [Description("VIP")]
            VIP,
            [Description("Administrator")]
            ADMIN
        }

        public enum BusinessType
        {
            [Description("Choose a Business Type")]
            Choose_a_Business_Type,
            [Description("Automotive")]
            AUTO,
            [Description("Beauty")]
            BEAU,
            [Description("Bookstore")]
            BOOK,
            [Description("Clothing")]
            CLTH,
            [Description("Convenience Store/Gas Station")]
            CONV,
            [Description("Department Store")]
            DEPT,
            [Description("Electronics")]
            ELEC,
            [Description("Entertainment")]
            ENTR,
            [Description("Furniture")]
            FURN,
            [Description("Fuel Station/Truck Stop")]
            FUEL,
            [Description("Gift Shop")]
            GIFT,
            [Description("Grocery")]
            GROC,
            [Description("Hardware")]
            HARDW,
            [Description("Health")]
            HEAL,
            [Description("Jewelry")]
            JEWL,
            [Description("Other")]
            OTHER,
            [Description("Pharmacy")]
            RX,
            [Description("Restaurant")]
            REST,
            [Description("Retail")]
            RETAIL,
            [Description("Service")]
            SERV,
            [Description("Specialty")]
            SPEC,
            [Description("Sporting Goods")]
            SPRT,
            [Description("Technology")]
            TECH,
            [Description("Toys")]
            TOYS
        }

        public enum DiscountType
        {
            [Description("Choose a Discount Type")]
            Choose_a_Discount_Type,
            [Description("Military")]
            Military,
            [Description("Veteran")]
            Veteran,
            [Description("First Responder")]
            First_Responder,
            [Description("Spouse")]
            Spouse,
            [Description("Other")]
            Other
        }

        public static string GetDescription(this Enum value)
        {
            FieldInfo field = value.GetType().GetField(value.ToString());

            DescriptionAttribute attribute =
                field.GetCustomAttribute<DescriptionAttribute>();

            return attribute?.Description ?? value.ToString();
        }

        public static TEnum GetEnumFromDescription<TEnum>(this string description) where TEnum : Enum
        {
            if (string.IsNullOrEmpty(description))
                return default(TEnum);

            string cleanDescription = description;
            if (description.StartsWith("[") && description.Contains(","))
            {
                int endIndex = description.IndexOf(",");
                if (endIndex > 1)
                {
                    cleanDescription = description.Substring(1, endIndex - 1).Trim();
                }
            }

            foreach (TEnum value in Enum.GetValues(typeof(TEnum)))
            {
                if (value.GetDescription() == cleanDescription)
                {
                    return value;
                }
            }

            foreach (TEnum value in Enum.GetValues(typeof(TEnum)))
            {
                if (string.Equals(value.GetDescription(), cleanDescription, StringComparison.OrdinalIgnoreCase))
                {
                    return value;
                }
            }

            if (Enum.TryParse(typeof(TEnum), cleanDescription, true, out object result))
            {
                return (TEnum)result;
            }

            try
            {
                return (TEnum)Enum.Parse(typeof(TEnum), "Other", true);
            }
            catch
            {
                throw new ArgumentException($"No enum value with description '{description}' found in {typeof(TEnum).Name}.");
            }
        }
    }
}
