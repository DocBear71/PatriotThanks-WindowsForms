using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using static DataDomain.Enumerations;

namespace DataAccessLayer
{
    public class DataAccessOperator
    {
        public bool SaveUser(
            string title, 
            string txtFirstName, 
            string txtLastName, 
            string txtAddress1, 
            string txtAddress2, 
            string txtCity, 
            string state, 
            string txtZip, 
            string status, 
            string txtEmail, 
            string txtPassword,  
            AccessLevel accessLevel)
        {
            bool saved = false;

            string dataPath = AppEnvironment.DataFolder + "users.csv";

            try
            {
                Directory.CreateDirectory(AppEnvironment.DataFolder);

                bool fileExists = File.Exists(dataPath);

                using (FileStream userFile = new FileStream(dataPath, FileMode.Append, FileAccess.Write))
                using (StreamWriter fileWriter = new StreamWriter(userFile))
                {
                    if (!fileExists)
                    {
                        string headerRow = "Title,FirstName,LastName,Address1,Address2,City,State,Zip,Status,Email,Password,Access,RegistrationDate";
                        fileWriter.WriteLine(headerRow);
                    }
                    String userRecord = title + "," +
                                        txtFirstName + "," +
                                        txtLastName + "," +
                                        txtAddress1 + "," +
                                        txtAddress2 + "," +
                                        txtCity + "," +
                                        state + "," +
                                        txtZip + "," +
                                        status + "," +
                                        txtEmail + "," +
                                        txtPassword + "," +
                                        accessLevel.ToString() + "," +
                                        DateTime.Now;
                    fileWriter.WriteLine(userRecord);
                    saved = true;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return saved;
        }

        public bool SaveUserList(List<User> users)
        {
            bool saved = false;
            string dataPath = AppEnvironment.DataFolder + "users.csv";

            try
            {
                Directory.CreateDirectory(AppEnvironment.DataFolder);

                using (FileStream userFile = new FileStream(dataPath, FileMode.Create, FileAccess.Write))
                using (StreamWriter fileWriter = new StreamWriter(userFile))
                {
                    string headerRow = "Title,FirstName,LastName,Address1,Address2,City,State,Zip,Status,Email,Password,Access,RegistrationDate";
                    fileWriter.WriteLine(headerRow);

                    foreach (User user in users)
                    {
                        string userRecord = user.Title + "," +
                                           user.FirstName + "," +
                                           user.LastName + "," +
                                           user.Address1 + "," +
                                           user.Address2 + "," +
                                           user.City + "," +
                                           user.State + "," +
                                           user.Zip + "," +
                                           user.Status + "," +
                                           user.Email + "," +
                                           user.Password + "," +
                                           user.Access.ToString() + "," +
                                           user.RegistrationDate;
                        fileWriter.WriteLine(userRecord);
                    }
                    saved = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return saved;
        }

        public List<User> RestoreUsers()
        {
            List<User> users = new List<User>();
            string dataPath = AppEnvironment.DataFolder + "users.csv";
            try
            {
                if (!File.Exists(dataPath))
                {
                    return users;
                }
                using (FileStream userFile = new FileStream(dataPath, FileMode.Open, FileAccess.Read))
                using (StreamReader fileReader = new StreamReader(userFile))
                {
                    bool isFirstLine = true;
                    while (!fileReader.EndOfStream)
                    {
                        string line = fileReader.ReadLine();
                        if (isFirstLine)
                        {
                            isFirstLine = false;
                            continue;
                        }
                        string[] fields = line.Split(',');
                        if (fields.Length < 13)
                            continue;
                        User user = new User();
                        user.Title = fields[0];
                        user.FirstName = fields[1];
                        user.LastName = fields[2];
                        user.Address1 = fields[3];
                        user.Address2 = fields[4];
                        user.City = fields[5];
                        string stateCode = fields[6];
                        user.State = stateCode;
                        user.Zip = fields[7];
                        user.Status = fields[8];
                        user.Email = fields[9];
                        user.Password = fields[10];
                        user.Access = (AccessLevel)Enum.Parse(typeof(AccessLevel), fields[11], true);

                        DateTime registrationDate;
                        if (DateTime.TryParse(fields[12], out registrationDate))
                        {
                            user.RegistrationDate = registrationDate;
                        }
                        else
                        {
                            user.RegistrationDate = DateTime.Now;
                        }
                        users.Add(user);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return users;
        }
    }
}
