using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using DataDomain;

namespace LogicLayer
{
    public class BusinessManager
    {
        private readonly BusinessDataAccessOperator _businessDAO;
        
        public BusinessManager()
        {
           _businessDAO = new BusinessDataAccessOperator();
        }

        public List<Business> GetAllBusinesses()
        {
            return _businessDAO.RestoreBusiness();
        }

        public Business GetBusiness(string businessName)
        {
            List<Business> businesses = _businessDAO.RestoreBusiness();
            Business business = businesses.FirstOrDefault(b => b.BusinessName.Equals(businessName, StringComparison.OrdinalIgnoreCase));

            if (business != null && string.IsNullOrEmpty(business.BusinessId))
            {
                business.BusinessId = BusinessDataAccessOperator.GenerateBusinessId(business.BusinessName);
            }
            return business;
        }

        public Business GetBusinessById(string businessId)
        {
            List<Business> businesses = _businessDAO.RestoreBusiness();
            return businesses.FirstOrDefault(b => b.BusinessId == businessId);
        }

        public bool CheckForFileLocks()
        {
            try
            {
                return _businessDAO.CheckFileAccessibility();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking file locks: {ex.Message}");
                return false;
            }
        }

        public bool AddBusiness(Business business)
        {
            if (business == null) return false;

            var existingBusiness = GetBusiness(business.BusinessName);
            if (existingBusiness != null) return false;

            if (string.IsNullOrEmpty(business.BusinessId))
            {
                business.BusinessId = Guid.NewGuid().ToString();
            }

            if (business.BusinessDateAdded == DateTime.MinValue)
            {
                business.BusinessDateAdded = DateTime.Now;
            }

            return _businessDAO.SaveBusiness(
                business.BusinessName,
                business.BusinessAddress1,
                business.BusinessAddress2,
                business.BusinessCity,
                business.BusinessState,
                business.BusinessZip,
                business.Type,
                business.PhoneNumber
            );
        }

        public bool UpdateBusiness(Business business)
        {
            if (business == null) return false;

            var existingBusiness = GetBusinessById(business.BusinessId);
            if (existingBusiness == null) return false;

            return _businessDAO.UpdateBusiness(
                existingBusiness.BusinessName, 
                business.BusinessName,
                business.BusinessAddress1,
                business.BusinessAddress2,
                business.BusinessCity,
                business.BusinessState,
                business.BusinessZip,
                business.Type,
                business.PhoneNumber
            );
        }

        public bool DeleteBusiness(string businessId)
        {
            if (string.IsNullOrEmpty(businessId)) return false;

            var existingBusiness = GetBusinessById(businessId);
            if (existingBusiness == null) return false;

            return _businessDAO.DeleteBusiness(businessId);
        }
    }
}
