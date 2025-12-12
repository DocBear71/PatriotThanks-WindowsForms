using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using DataDomain;
using static DataDomain.Enumerations;

namespace LogicLayer
{
    internal class IncentiveAdd
    {
        private readonly IncentiveDiscountDAO _incentiveDiscountDAO;
        
        public IncentiveAdd()
        {
            _incentiveDiscountDAO = new IncentiveDiscountDAO();
        }

        public bool SaveIncentive(
            string businessName,
            string businessId,
            bool IncentiveAvailable,
            DiscountType Type,
            double incentiveAmount,
            string incentiveInfo
            )
        {
            bool saved = false;
            try
            {
                string currentUser = LoginSessionManager.currentUser?.Email ?? "System";
                DateTime currentTime = DateTime.Now;

                IncentiveDiscountDAO dao = new IncentiveDiscountDAO();

                saved = dao.SaveIncentive(
                     businessName,
                     businessId,
                     IncentiveAvailable,
                     Type,
                     incentiveAmount,
                     incentiveInfo,
                     currentUser, 
                     currentTime  
                     );
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Save Failed.", ex);
            }
            return saved;
        }

        public bool UpdateIncentive(
            string originalBusinessName,
            string originalBusinessId, 
            bool IncentiveAvailable,
            DiscountType Type,
            double incentiveAmount,
            string incentiveInfo
            )
        {
            bool updated = false;
            try
            {
                string currentUser = LoginSessionManager.currentUser?.Email ?? "System";

                updated = _incentiveDiscountDAO.UpdateIncentive(
                    originalBusinessName,
                    originalBusinessId,
                    IncentiveAvailable,
                    Type,
                    incentiveAmount,
                    incentiveInfo,
                    null,  
                    currentUser  
                    );
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Update Failed.", ex);
            }
            return updated;
        }

        public bool AddIncentive(IncentiveDiscount incentive)
        {
            try
            {
                if (string.IsNullOrEmpty(incentive.CreatedBy) && LoginSessionManager.currentUser != null)
                {
                    incentive.CreatedBy = LoginSessionManager.currentUser.Email;
                    incentive.DateCreated = DateTime.Now;
                }

                return _incentiveDiscountDAO.AddIncentive(incentive);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to add incentive", ex);
            }
        }

        public bool UpdateIncentiveDiscount(string businessId, string incentiveTypeStr, IncentiveDiscount updatedIncentive)
        {
            try
            {
                if (LoginSessionManager.currentUser != null)
                {
                    updatedIncentive.UpdatedBy = LoginSessionManager.currentUser.Email;
                    updatedIncentive.DateUpdated = DateTime.Now;

                    // Update history if needed
                    if (string.IsNullOrEmpty(updatedIncentive.UpdateHistory))
                    {
                        updatedIncentive.UpdateHistory = LoginSessionManager.currentUser.Email + "|" + DateTime.Now.ToString();
                    }
                    else
                    {
                        updatedIncentive.UpdateHistory += ";" + LoginSessionManager.currentUser.Email + "|" + DateTime.Now.ToString();
                    }
                }

                return _incentiveDiscountDAO.UpdateIncentive(businessId, incentiveTypeStr, updatedIncentive);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to update incentive", ex);
            }
        }

        public List<LogicLayer.IncentiveDiscount> RestoreIncentives()
        {
            try
            {
                var dataIncentives = _incentiveDiscountDAO.RestoreIncentives();

                List<LogicLayer.IncentiveDiscount> logicIncentives = new List<LogicLayer.IncentiveDiscount>();

                foreach (var incentive in dataIncentives)
                {
                    LogicLayer.IncentiveDiscount logicIncentive = new LogicLayer.IncentiveDiscount
                    {
                        BusinessName = incentive.BusinessName,
                        BusinessId = incentive.BusinessId,
                        IncentiveAvailable = incentive.IncentiveAvailable,
                        IncentiveType = incentive.IncentiveType,
                        CustomTypeValue = incentive.CustomTypeValue,
                        IncentiveAmount = incentive.IncentiveAmount,
                        IncentiveInfo = incentive.IncentiveInfo,
                        CreatedBy = incentive.CreatedBy,
                        DateCreated = incentive.DateCreated,
                        UpdatedBy = incentive.UpdatedBy,
                        DateUpdated = incentive.DateUpdated,
                        UpdateHistory = incentive.UpdateHistory
                    };

                    logicIncentives.Add(logicIncentive);
                }

                return logicIncentives;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to restore incentives", ex);
            }
        }

        public List<Business> RestoreBusiness()
        {
            List<Business> restored = new List<Business>();
            try
            {
                var businessDAO = new BusinessDataAccessOperator();
                restored = businessDAO.RestoreBusiness();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Restore Failed.", ex);
            }
            return restored;
        }
    }
}