using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using static DataDomain.Enumerations;

namespace DataAccessLayer
{
    public class CBODropDownAccessor
    {
        private List<Title> _userTitles;
        private List<State> _states;
        private List<Status> _userStatuses;
        private List<AccessLevel> _userAccessLevels;
        private List<BusinessType> _businessTypes;
        private List<DiscountType> _incentiveTypes;

        public CBODropDownAccessor()
        {
            LoadCollections();
        }

        private void LoadCollections()
        {
            LoadUserTitles();
            LoadStates();
            LoadUserStatuses();
            LoadUserAccessLevels();
            LoadBusinessTypes();
            LoadIncentiveTypes();
        }

        public List<Title> LoadUserTitles()
        {
            if (_userTitles == null)
                _userTitles = new List<Title>();
            else
                _userTitles.Clear();

            _userTitles.AddRange(Enum.GetValues(typeof(Title)).Cast<Title>());
            return _userTitles;
        }

        public List<State> LoadStates()
        {
            if (_states == null)
                _states = new List<State>();
            else
                _states.Clear();

            _states.AddRange(Enum.GetValues(typeof(State)).Cast<State>());
            return _states;
        }

        public List<Status> LoadUserStatuses()
        {
            if (_userStatuses == null)
                _userStatuses = new List<Status>();
            else
                _userStatuses.Clear();

            _userStatuses.AddRange(Enum.GetValues(typeof(Status)).Cast<Status>());
            return _userStatuses;
        }

        public List<AccessLevel> LoadUserAccessLevels()
        {
            if (_userAccessLevels == null)
                _userAccessLevels = new List<AccessLevel>();
            else
                _userAccessLevels.Clear();

            _userAccessLevels.AddRange(Enum.GetValues(typeof(AccessLevel)).Cast<AccessLevel>());
            return _userAccessLevels;
        }

        public List<BusinessType> LoadBusinessTypes()
        {
            if (_businessTypes == null)
                _businessTypes = new List<BusinessType>();
            else
                _businessTypes.Clear();

            _businessTypes.AddRange(Enum.GetValues(typeof(BusinessType)).Cast<BusinessType>());
            return _businessTypes;
        }

        public List<DiscountType> LoadIncentiveTypes()
        {
            if (_incentiveTypes == null)
                _incentiveTypes = new List<DiscountType>();
            else
                _incentiveTypes.Clear();

            _incentiveTypes.AddRange(Enum.GetValues(typeof(DiscountType)).Cast<DiscountType>());
            return _incentiveTypes;
        }

        public List<Title> GetTitles()
        {
            if (_userTitles == null || _userTitles.Count == 0)
                LoadUserTitles();
            return _userTitles;
        }

        public List<State> GetStates()
        {
            if (_states == null || _states.Count == 0)
                LoadStates();
            return _states;
        }

        public List<Status> GetStatuses()
        {
            if (_userStatuses == null || _userStatuses.Count == 0)
                LoadUserStatuses();
            return _userStatuses;
        }

        public List<AccessLevel> GetAccessLevels()
        {
            if (_userAccessLevels == null || _userAccessLevels.Count == 0)
                LoadUserAccessLevels();
            return _userAccessLevels;
        }

        public List<BusinessType> GetBusinessTypes()
        {
            if (_businessTypes == null || _businessTypes.Count == 0)
                LoadBusinessTypes();
            return _businessTypes;
        }

        public List<DiscountType> GetDiscountTypes()
        {
            if (_incentiveTypes == null || _incentiveTypes.Count == 0)
                LoadIncentiveTypes();
            return _incentiveTypes;
        }
    }
}