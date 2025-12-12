using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using DataAccessLayer;
using static DataDomain.Enumerations;

namespace LogicLayer
{
    [Serializable]
    public class IncentiveDiscount : IncentiveDiscountEntity, IComparable<IncentiveDiscount>
    {
        public IncentiveDiscount()
        {
            IncentiveAvailable = true;
        }

        public IncentiveDiscount(string businessName, string businessId, bool incentiveAvailable,
                            string customTypeValue, Enumerations.DiscountType incentiveType,
                            double incentiveAmount, string incentiveInfo)
        {
            BusinessName = businessName;
            BusinessId = businessId;
            IncentiveAvailable = incentiveAvailable;
            CustomTypeValue = customTypeValue;
            IncentiveType = incentiveType;
            IncentiveAmount = incentiveAmount;
            IncentiveInfo = incentiveInfo;
        }

        public IncentiveDiscount(string businessName, bool incentiveAvailable,
                        string customTypeValue, Enumerations.DiscountType incentiveType,
                        double incentiveAmount, string incentiveInfo)
            : this(businessName, null, incentiveAvailable, customTypeValue, incentiveType,
                 incentiveAmount, incentiveInfo)
        {
        }

        public override string ToString()
        {
            return $"{BusinessName} - {GetEffectiveTypeName()} ({IncentiveAmount}%)";
        }

        public int CompareTo(IncentiveDiscount other)
        {
            int nameCompare = this.BusinessName.CompareTo(other.BusinessName);
            if (nameCompare != 0)
            {
                return nameCompare;
            }
            if (this.BusinessId != null && other.BusinessId != null)
            {
                return this.BusinessId.CompareTo(other.BusinessId);
            }
            else if (this.BusinessId == null && other.BusinessId == null)
            {
                return this.IncentiveType.CompareTo(other.IncentiveType);
            }
            else if (this.BusinessId == null)
            {
                return -1;
            }
            else
            {
                return 1;
            }
        }

        public static IncentiveDiscount DeepCopy(IncentiveDiscount original)
        {
            if (original == null)
                return null;

            return new IncentiveDiscount
            {
                BusinessName = original.BusinessName,
                BusinessId = original.BusinessId,
                IncentiveAvailable = original.IncentiveAvailable,
                IncentiveType = original.IncentiveType,
                CustomTypeValue = original.CustomTypeValue,
                IncentiveAmount = original.IncentiveAmount,
                IncentiveInfo = original.IncentiveInfo
            };
        }
    }
}