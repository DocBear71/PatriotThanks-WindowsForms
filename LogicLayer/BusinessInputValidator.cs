using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DataDomain;

namespace LogicLayer
{
    public class BusinessInputValidator
    {
        public bool IsValidBusinessName(string txtBusinessName)
        {
            if (string.IsNullOrWhiteSpace(txtBusinessName)) { return false; }
            return true;
        }
        public bool IsValidBusinessAddress1(string txtBusinessAddress1)
        {
            if (string.IsNullOrWhiteSpace(txtBusinessAddress1)) { return false; }
            return Regex.IsMatch(txtBusinessAddress1, @"^[\p{L}0-9\s,.#\-'\/\(\)]+$");
        }

        public bool IsValidBusinessAddress2(string txtBusinessAddress2)
        {
            return true;
        }

        public bool IsValidBusinessCity(string txtBusinessCity)
        {
            if (string.IsNullOrWhiteSpace(txtBusinessCity)) { return false; }
            return Regex.IsMatch(txtBusinessCity, @"^[\p{L}\s\-'.]+$");
        }

        public bool IsValidBusinessState(string cboChooseBusinessState)
        {
            return !string.IsNullOrWhiteSpace(cboChooseBusinessState) && cboChooseBusinessState != "Choose a State";
        }

        public bool IsValidBusinessZip(string txtBusinessZip)
        {
            if (string.IsNullOrWhiteSpace(txtBusinessZip)) { return false; }
            return Regex.IsMatch(txtBusinessZip, @"^\d{5}(?:-\d{4})?$");
        }

        public bool IsValidPhoneNumber(string txtPhoneNumber)
        {
            if (string.IsNullOrWhiteSpace(txtPhoneNumber)) { return false; }
            return Regex.IsMatch(txtPhoneNumber, @"^\d{3}-\d{3}-\d{4}$");
        }

        public bool IsValidBusinessType(string cboChooseBusinessType)
        {
            return !string.IsNullOrWhiteSpace(cboChooseBusinessType) && cboChooseBusinessType != "Choose a Business Type";
        }

        public bool ValidateUpdate(Business existingBusiness, Business updatedBusiness)
        {
            if (existingBusiness.BusinessName == updatedBusiness.BusinessName &&
                existingBusiness.BusinessAddress1 == updatedBusiness.BusinessAddress1 &&
                existingBusiness.BusinessAddress2 == updatedBusiness.BusinessAddress2 &&
                existingBusiness.BusinessCity == updatedBusiness.BusinessCity &&
                existingBusiness.BusinessState == updatedBusiness.BusinessState &&
                existingBusiness.BusinessZip == updatedBusiness.BusinessZip &&
                existingBusiness.Type == updatedBusiness.Type &&
                existingBusiness.PhoneNumber == updatedBusiness.PhoneNumber)
            {
                return false;
            }

            return true;
        }

        public Dictionary<string, string> ValidateAllFields(
            String txtBusinessName,
            String txtBusinessAddress1,
            String txtBusinessAddress2,
            String txtBusinessCity,
            String cboChooseBusinessState,
            String txtBusinessZip,
            String cboChooseBusinessType,
            String txtPhoneNumber,
            bool checkDuplicate = true
            )
        {
            var errors = new Dictionary<string, string>();

            if (!IsValidBusinessName(txtBusinessName)) { errors.Add("Business Name", "Please enter a valid business name."); }
            if (!IsValidBusinessAddress1(txtBusinessAddress1)) { errors.Add("Address", "Please enter a valid address."); }
            if (!IsValidBusinessCity(txtBusinessCity)) { errors.Add("City", "Please enter a valid city."); }
            if (!IsValidBusinessState(cboChooseBusinessState)) { errors.Add("State", "Please select a state."); }
            if (!IsValidBusinessZip(txtBusinessZip)) { errors.Add("Zip", "Please enter a valid zip code."); }
            if (!IsValidBusinessType(cboChooseBusinessType)) { errors.Add("Business Type", "Please select a bsuiness type."); }
            if (!IsValidPhoneNumber(txtPhoneNumber)) { errors.Add("Phone Number", "Please enter a valid phone number."); }

            if (checkDuplicate && errors.Count == 0)
            {
                var dataAccess = new DataAccessLayer.BusinessDataAccessOperator();
                if (dataAccess.BusinessExists(txtBusinessAddress1, txtBusinessAddress2, txtPhoneNumber))
                {
                    errors.Add("Duplicate", "A business with this address and phone number already exists.");
                }
            }
            return errors;
        }
    }
}
