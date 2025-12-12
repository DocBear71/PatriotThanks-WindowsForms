using System;
using System.Collections.Generic;
using System.IO;
using static DataDomain.Enumerations;

namespace DataDomain
{
    [Serializable]
    public class IncentiveDiscountEntity
    {
        public string BusinessName { get; set; }
        public string BusinessId { get; set; }
        public bool IncentiveAvailable { get; set; }
        public DiscountType IncentiveType { get; set; }
        public string CustomTypeValue { get; set; }
        public double IncentiveAmount { get; set; }
        public string IncentiveInfo { get; set; }
        public string CreatedBy { get; set; }
        public DateTime DateCreated { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime DateUpdated { get; set; }
        public string UpdateHistory { get; set; }

        public string GetTypeForStorage()
        {
            if (IncentiveType == DiscountType.Other && !string.IsNullOrEmpty(CustomTypeValue))
            {
                return "OTHER:" + CustomTypeValue;
            }
            else
            {
                return IncentiveType.ToString();
            }
        }

        public string GetEffectiveTypeName()
        {
            if (IncentiveType == DiscountType.Other && !string.IsNullOrEmpty(CustomTypeValue))
            {
                return CustomTypeValue;
            }
            return IncentiveType.GetDescription();
        }
    }
}