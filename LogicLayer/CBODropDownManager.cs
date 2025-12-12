using System;
using System.Collections.Generic;
using System.Linq;
using DataAccessLayer;
using DataDomain;
using static DataDomain.Enumerations;

namespace LogicLayer
{
    public class CBODropDownManager
    {
        private CBODropDownAccessor _accessor;

        public CBODropDownManager()
        {
            _accessor = new CBODropDownAccessor();
        }

        public List<string> GetTitles()
        {
            List<string> titles = new List<string>();

            foreach (Title title in _accessor.GetTitles())
            {
                titles.Add(title.GetDescription());
            }

            return titles;
        }

        public List<string> GetStates()
        {
            List<string> stateNames = new List<string>();

            foreach (State state in _accessor.GetStates())
            {
                stateNames.Add(state.GetDescription());
            }

            return stateNames;
        }

        public List<string> GetStatuses()
        {
            List<string> statuses = new List<string>();

            foreach (Status status in _accessor.GetStatuses())
            {
                statuses.Add(status.GetDescription());
            }

            return statuses;
        }

        public List<string> GetAccessLevels()
        {
            List<string> levels = new List<string>();

            foreach (AccessLevel level in _accessor.GetAccessLevels())
            {
                levels.Add(level.GetDescription());
            }

            return levels;
        }

        public List<string> GetBusinessTypes()
        {
            List<string> types = new List<string>();

            foreach (BusinessType type in _accessor.GetBusinessTypes())
            {
                types.Add(type.GetDescription());
            }

            return types;
        }

        public List<string> GetDiscountTypes()
        {
            List<string> types = new List<string>();

            foreach (DiscountType type in _accessor.GetDiscountTypes())
            {
                types.Add(type.GetDescription());
            }

            return types;
        }
    }
}