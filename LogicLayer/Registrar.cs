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
    public class Registrar
    {
        public bool SaveUser(
            string cboChooseTitle,
            string txtFirstName,
            string txtLastName,
            string txtAddress1,
            string txtAddress2,
            string txtCity,
            string cboChooseState,
            string txtZip,
            string cboChooseStatus,
            string txtEmail,
            string txtPassword,
            string cboChooseAccess)
        {
            bool saved = false;

            try
            {
                AccessLevel accessLevel;
                try
                {
                    accessLevel = Enumerations.GetEnumFromDescription<AccessLevel>(cboChooseAccess);
                }
                catch
                {
                    accessLevel = (AccessLevel)Enum.Parse(typeof(AccessLevel), cboChooseAccess, true);
                }
                saved = new DataAccessOperator().SaveUser(
                    cboChooseTitle,
                    txtFirstName,
                    txtLastName,
                    txtAddress1,
                    txtAddress2,
                    txtCity,
                    cboChooseState,
                    txtZip,
                    cboChooseStatus,
                    txtEmail,
                    txtPassword,
                    accessLevel);
            }
            catch (Exception ex)
            {

                throw new ApplicationException("Save Failed.", ex);
            }
            return saved;
        }

        public bool SaveUserList(List<User> users)
        {
            bool saved = false;
            try
            {
                saved = new DataAccessOperator().SaveUserList(users);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Save Failed.", ex);
            }
            return saved;
        }

        public List<User> RestoreUsers()
        {
            List<User> restored = new List<User>();
            try
            {
                restored = new DataAccessOperator().RestoreUsers();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Restore Failed.", ex);
            }
            return restored;
        }


    }
}
