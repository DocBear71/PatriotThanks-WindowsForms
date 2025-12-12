using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using DataAccessLayer;
using static DataDomain.Enumerations;

namespace LogicLayer
{
    public class BusinessAdd
    {
        private readonly BusinessDataAccessOperator _dataAccessOperator;

        public BusinessAdd()
        {
            _dataAccessOperator = new BusinessDataAccessOperator();
        }

        public bool SaveBusiness(
            String txtBusinessName,
            String txtBusinessAddress1,
            String txtBusinessAddress2,
            String txtBusinessCity,
            String cboChooseBusinessState,
            String txtBusinessZip,
            BusinessType Type,
            String txtPhoneNumber
            )
        {
            bool saved = false;

            try
            {
                if (_dataAccessOperator.BusinessExists(txtBusinessAddress1, txtBusinessAddress2, txtPhoneNumber))
                {
                    throw new ApplicationException("A business with this address and phone number already exists.");
                }

                saved = _dataAccessOperator.SaveBusiness(
                    txtBusinessName, 
                    txtBusinessAddress1,
                    txtBusinessAddress2,
                    txtBusinessCity,
                    cboChooseBusinessState,
                    txtBusinessZip,
                    Type,
                    txtPhoneNumber
                    );
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Save Failed.", ex);
            }
            return saved;
        }

        public bool UpdateBusiness(
            string originalBusinessId,
            String txtBusinessName,
            String txtBusinessAddress1,
            String txtBusinessAddress2,
            String txtBusinessCity,
            String cboChooseBusinessState,
            String txtBusinessZip,
            BusinessType Type,
            String txtPhoneNumber)
        {
            bool updated = false;
            try
            {
                List<Business> businesses = _dataAccessOperator.RestoreBusiness();

                Business originalBusiness = businesses.FirstOrDefault(b => b.BusinessId == originalBusinessId);

                if (originalBusiness == null)
                {
                    throw new ApplicationException("Original business not found.");
                }

                bool wouldCreateDuplicate = businesses.Any(b =>
                    b.BusinessName != originalBusinessId && 
                    b.BusinessAddress1 == txtBusinessAddress1 &&
                    b.BusinessAddress2 == txtBusinessAddress2 &&
                    b.PhoneNumber == txtPhoneNumber);

                if (wouldCreateDuplicate)
                {
                    throw new ApplicationException("Another business with this address and phone number already exists.");
                }

                updated = _dataAccessOperator.UpdateBusiness(
                    originalBusinessId,
                    txtBusinessName,
                    txtBusinessAddress1,
                    txtBusinessAddress2,
                    txtBusinessCity,
                    cboChooseBusinessState,
                    txtBusinessZip,
                    Type,
                    txtPhoneNumber);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Update Failed.", ex);
            }
            return updated;
        }

        public bool ForceUpdateBusiness(string businessId, Business updatedBusiness)
        {
            try
            {
                return _dataAccessOperator.ForceUpdateBusiness(businessId, updatedBusiness);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Force update failed: " + ex.Message, ex);
            }
        }

        public List<Business> RestoreBusiness()
        {
            List<Business> restored = new List<Business>();
            try
            {
                restored = _dataAccessOperator.RestoreBusiness();
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Restore Failed.", ex);
            }
            return restored;
        }

        public bool DeleteBusiness(string businessId)
        {
            bool deleted = false;
            try
            {
                deleted = _dataAccessOperator.DeleteBusiness(businessId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Delete Failed.", ex);
            }
            return deleted;
        }
    }
}
