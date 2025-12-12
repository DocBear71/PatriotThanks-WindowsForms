using System;
using System.Collections.Generic;
using System.Linq;
using DataDomain;
using DataAccessLayer;
using static DataDomain.Enumerations;

namespace LogicLayer
{
    public class IncentiveManager
    {
        private readonly IncentiveDiscountDAO _incentiveDAO;

        public IncentiveManager()
        {
            _incentiveDAO = new IncentiveDiscountDAO();
        }

        private IncentiveDiscount ConvertToLogicLayerModel(IncentiveDiscountEntity entity)
        {
            if (entity == null) return null;

            return new IncentiveDiscount
            {
                BusinessId = entity.BusinessId,
                BusinessName = entity.BusinessName,
                IncentiveAvailable = entity.IncentiveAvailable,
                IncentiveType = entity.IncentiveType,
                CustomTypeValue = entity.CustomTypeValue,
                IncentiveAmount = entity.IncentiveAmount,
                IncentiveInfo = entity.IncentiveInfo
            };
        }

        private IncentiveDiscountEntity ConvertToDataDomainModel(IncentiveDiscount model)
        {
            if (model == null) return null;

            return new IncentiveDiscountEntity
            {
                BusinessId = model.BusinessId,
                BusinessName = model.BusinessName,
                IncentiveAvailable = model.IncentiveAvailable,
                IncentiveType = model.IncentiveType,
                CustomTypeValue = model.CustomTypeValue,
                IncentiveAmount = model.IncentiveAmount,
                IncentiveInfo = model.IncentiveInfo
                
            };
        }

        public List<IncentiveDiscount> GetAllIncentives()
        {
            var entities = _incentiveDAO.GetAllIncentives();
            return entities.Select(e => ConvertToLogicLayerModel(e)).ToList();
        }

        public List<IncentiveDiscount> GetIncentivesForBusiness(Business business)
        {
            var dataIncentives = _incentiveDAO.GetIncentivesForBusiness(business);
            List<IncentiveDiscount> logicIncentives = new List<IncentiveDiscount>();

            foreach (var incentive in dataIncentives)
            {
                IncentiveDiscount logicIncentive = new IncentiveDiscount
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

        public List<IncentiveDiscount> GetIncentivesForBusinessFlexible(Business business)
        {
            var dataIncentives = _incentiveDAO.GetIncentivesForBusinessFlexible(business);
            List<IncentiveDiscount> logicIncentives = new List<IncentiveDiscount>();

            foreach (var incentive in dataIncentives)
            {
                IncentiveDiscount logicIncentive = new IncentiveDiscount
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

        public bool AddIncentive(IncentiveDiscount incentive)
        {
            if (incentive == null || string.IsNullOrEmpty(incentive.BusinessId))
                return false;

            var entity = ConvertToDataDomainModel(incentive);

            return _incentiveDAO.SaveIncentive(
                entity.BusinessName,
                entity.BusinessId,
                entity.IncentiveAvailable,
                entity.IncentiveType,
                entity.IncentiveAmount,
                entity.IncentiveInfo,
                entity.CustomTypeValue,
                DateTime.Now 
            );
        }

        public bool UpdateIncentive(string businessId, string originalType, IncentiveDiscount updatedIncentive)
        {
            if (string.IsNullOrEmpty(businessId) || updatedIncentive == null)
                return false;

            var entity = ConvertToDataDomainModel(updatedIncentive);

            return _incentiveDAO.UpdateIncentive(
                businessId,
                originalType,
                entity.IncentiveAvailable,
                entity.IncentiveType,
                entity.IncentiveAmount,
                entity.IncentiveInfo,
                entity.CustomTypeValue
            );
        }

        public bool DeleteIncentive(string businessId, string incentiveType)
        {
            if (string.IsNullOrEmpty(businessId) || string.IsNullOrEmpty(incentiveType))
                return false;

            return _incentiveDAO.DeleteIncentive(businessId, incentiveType);
        }
    }
}