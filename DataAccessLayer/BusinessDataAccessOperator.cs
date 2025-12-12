using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataDomain;
using static DataDomain.Enumerations;

namespace DataAccessLayer
{
    public class BusinessDataAccessOperator
    {
        public static string GenerateBusinessId(string businessName, string address = "", string city = "")
        {
            if (string.IsNullOrEmpty(businessName))
                return "BIZ-0000";

            string uniqueString = businessName;

            if (!string.IsNullOrEmpty(address))
                uniqueString += address;

            if (!string.IsNullOrEmpty(city))
                uniqueString += city;

            return "BIZ-" + Math.Abs(uniqueString.GetHashCode()).ToString().Substring(0, 4);
        }

        public bool SaveBusiness(
            String txtBusinessName,
            String txtBusinessAddress1,
            String txtBusinessAddress2,
            String txtBusinessCity,
            String BusinessState,
            String txtBusinessZip,
            BusinessType Type,
            String txtPhoneNumber)
        {
            bool saved = false;

            string dataPath = AppEnvironment.DataFolder + "business.csv";

            try
            {
                Directory.CreateDirectory(AppEnvironment.DataFolder);

                bool fileExists = File.Exists(dataPath);

                string businessId = GenerateBusinessId(txtBusinessName, txtBusinessAddress1, txtBusinessCity);

                using (FileStream businessFile = new FileStream(dataPath, FileMode.Append, FileAccess.Write))
                using (StreamWriter fileWriter = new StreamWriter(businessFile))
                {
                    if (!fileExists)
                    {
                        string headerRow = "BusinessName,BusinessId,Address1,Address2,City,State,Zip,Type,Phone,DateAdded";
                        fileWriter.WriteLine(headerRow);
                    }
                    String businessRecord = txtBusinessName + "," +
                                            businessId + "," +
                                            txtBusinessAddress1 + "," +
                                            txtBusinessAddress2 + "," +
                                            txtBusinessCity + "," +
                                            BusinessState + "," +
                                            txtBusinessZip + "," +
                                            Type.ToString() + "," +
                                            txtPhoneNumber + "," +
                                            DateTime.Now;
                    fileWriter.WriteLine(businessRecord);
                    saved = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return saved;
        }

        public bool UpdateBusiness(
            string originalBusinessId,
            String txtBusinessName,
            String txtBusinessAddress1,
            String txtBusinessAddress2,
            String txtBusinessCity,
            String BusinessState,
            String txtBusinessZip,
            BusinessType Type,
            String txtPhoneNumber)
        {
            List<Business> businesses = RestoreBusiness();

            Business businessToUpdate = businesses.FirstOrDefault(b => b.BusinessId == originalBusinessId);
            if (businessToUpdate == null)
            {
                return false;
            }

            string originalName = businessToUpdate.BusinessName;
            string originalPhone = businessToUpdate.PhoneNumber;
            string originalAddress1 = businessToUpdate.BusinessAddress1;
            string originalAddress2 = businessToUpdate.BusinessAddress2;
            string originalCity = businessToUpdate.BusinessCity;
            string originalState = businessToUpdate.BusinessState;
            string originalZip = businessToUpdate.BusinessZip;
            string originalType = businessToUpdate.Type.ToString();

            businessToUpdate.BusinessName = txtBusinessName;
            businessToUpdate.BusinessAddress1 = txtBusinessAddress1;
            businessToUpdate.BusinessAddress2 = txtBusinessAddress2;
            businessToUpdate.BusinessCity = txtBusinessCity;
            businessToUpdate.BusinessState = BusinessState;
            businessToUpdate.BusinessZip = txtBusinessZip;
            businessToUpdate.Type = Type;
            businessToUpdate.PhoneNumber = txtPhoneNumber;

            bool changed =
                originalName != businessToUpdate.BusinessName ||
                originalPhone != businessToUpdate.PhoneNumber ||
                originalAddress1 != businessToUpdate.BusinessAddress1 ||
                originalAddress2 != businessToUpdate.BusinessAddress2 ||
                originalCity != businessToUpdate.BusinessCity ||
                originalState != businessToUpdate.BusinessState ||
                originalZip != businessToUpdate.BusinessZip ||
                originalType != businessToUpdate.Type.ToString();




            if (!changed)
            {
                Console.WriteLine("No changes detected");
                return true;
            }

            return SaveAllBusinesses(businesses);
        }

        private bool SaveAllBusinesses(List<Business> businesses)
        {
            string dataPath = AppEnvironment.DataFolder + "business.csv";
            string tempPath = AppEnvironment.DataFolder + "business_temp.csv";

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(dataPath));

                using (StreamWriter writer = new StreamWriter(tempPath))
                {
                    writer.WriteLine("BusinessName,BusinessId,Address1,Address2,City,State,Zip,Type,Phone,DateAdded");

                    foreach (Business business in businesses)
                    {
                        string line =
                            EscapeCsvField(business.BusinessName) + "," +
                            EscapeCsvField(business.BusinessId) + "," +
                            EscapeCsvField(business.BusinessAddress1) + "," +
                            EscapeCsvField(business.BusinessAddress2) + "," +
                            EscapeCsvField(business.BusinessCity) + "," +
                            EscapeCsvField(business.BusinessState) + "," +
                            EscapeCsvField(business.BusinessZip) + "," +
                            business.Type.ToString() + "," +
                            EscapeCsvField(business.PhoneNumber) + "," +
                            business.BusinessDateAdded.ToString();

                        writer.WriteLine(line);
                    }
                }

                File.Delete(dataPath);
                File.Move(tempPath, dataPath);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving businesses: {ex.Message}");
                throw;
            }
        }

        public bool ForceUpdateBusiness(string businessId, Business updatedBusiness)
        {
            string dataPath = AppEnvironment.DataFolder + "business.csv";
            string tempPath = AppEnvironment.DataFolder + "business_temp.csv";
            string backupPath = AppEnvironment.DataFolder + "business_backup.csv";

            try
            {
                if (File.Exists(dataPath))
                {
                    File.Copy(dataPath, backupPath, true);
                }

                if (!File.Exists(dataPath))
                {
                    throw new FileNotFoundException("Business data file not found.");
                }

                string[] allLines = File.ReadAllLines(dataPath);
                List<string> newLines = new List<string>();

                newLines.Add(allLines[0]);

                bool found = false;

                for (int i = 1; i < allLines.Length; i++)
                {
                    string line = allLines[i];
                    string[] fields = line.Split(',');

                    if (fields.Length > 1 && fields[1] == businessId)
                    {
                        StringBuilder newLine = new StringBuilder();
                        newLine.Append(updatedBusiness.BusinessName).Append(",");
                        newLine.Append(businessId).Append(",");
                        newLine.Append(updatedBusiness.BusinessAddress1).Append(",");
                        newLine.Append(updatedBusiness.BusinessAddress2).Append(",");
                        newLine.Append(updatedBusiness.BusinessCity).Append(",");
                        newLine.Append(updatedBusiness.BusinessState).Append(",");
                        newLine.Append(updatedBusiness.BusinessZip).Append(",");
                        newLine.Append(updatedBusiness.Type.ToString()).Append(",");
                        newLine.Append(updatedBusiness.PhoneNumber).Append(",");

                        if (fields.Length > 9)
                        {
                            newLine.Append(fields[9]); 
                        }
                        else
                        {
                            newLine.Append(DateTime.Now.ToString());
                        }

                        newLines.Add(newLine.ToString());
                        found = true;
                    }
                    else
                    {
                        newLines.Add(line);
                    }
                }

                if (!found)
                {
                    return false;
                }

                File.WriteAllLines(tempPath, newLines);

                File.Delete(dataPath);
                File.Move(tempPath, dataPath);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ForceUpdateBusiness failed: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                if (File.Exists(backupPath))
                {
                    try
                    {
                        File.Copy(backupPath, dataPath, true);
                        Console.WriteLine("Restored from backup file");
                    }
                    catch
                    {
                        Console.WriteLine("Failed to restore from backup");
                    }
                }

                throw new ApplicationException("Update failed: " + ex.Message, ex);
            }
        }

        public bool CheckFileAccessibility()
        {
            string dataPath = AppEnvironment.DataFolder + "business.csv";

            if (!File.Exists(dataPath))
            {
                return true;
            }

            try
            {
                using (FileStream fs = new FileStream(dataPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    return true;
                }
            }
            catch (IOException)
            {
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking file accessibility: {ex.Message}");
                return false;
            }
        }

        public List<Business> RestoreBusiness()
        {
            List<Business> businesses = new List<Business>();
            string dataPath = AppEnvironment.DataFolder + "business.csv";
            try
            {
                if (!File.Exists(dataPath))
                {
                    return businesses;
                }
                using (FileStream businessFile = new FileStream(dataPath, FileMode.Open, FileAccess.Read))
                using (StreamReader fileReader = new StreamReader(businessFile))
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
                        if (fields.Length < 10)
                            continue;
                        Business business = new Business();
                        business.BusinessName = fields[0];

                        business.BusinessId = fields[1];

                        if (string.IsNullOrEmpty(business.BusinessId))
                        {
                            business.BusinessId = GenerateBusinessId(business.BusinessName, business.BusinessAddress1, business.BusinessCity);
                        }

                        business.BusinessAddress1 = fields[2];
                        business.BusinessAddress2 = fields[3];
                        business.BusinessCity = fields[4];
                        business.BusinessState = fields[5];
                        business.BusinessZip = fields[6];

                        if (Enum.TryParse(fields[7], out BusinessType businessType))
                        {
                            business.Type = businessType;
                        }
                        else
                        {
                            business.Type = BusinessType.Choose_a_Business_Type;
                        }

                        business.PhoneNumber = fields[8];

                        DateTime businessAddDate;
                        if (DateTime.TryParse(fields[9], out businessAddDate))
                        {
                            business.BusinessDateAdded = businessAddDate;
                        }
                        else
                        {
                            business.BusinessDateAdded = DateTime.Now;
                        }
                        businesses.Add(business);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return businesses;
        }
        public bool BusinessExists(string address1, string address2, string phoneNumber)
        {
            string dataPath = AppEnvironment.DataFolder + "business.csv";

            if (!File.Exists(dataPath))
                return false;

            string[] lines = File.ReadAllLines(dataPath);

            for (int i = 1; i < lines.Length; i++)
            {
                string[] fields = ParseCsvLine(lines[i]);

                if (fields.Length < 9)
                    continue;

                if (fields[2] == address1 &&
                    fields[3] == address2 &&
                    fields[8] == phoneNumber)
                {
                    return true;
                }
            }

            return false;
        }

        public bool DeleteBusiness(string businessId)
        {
            string dataPath = AppEnvironment.DataFolder + "business.csv";
            string tempPath = AppEnvironment.DataFolder + "business_temp.csv";

            try
            {
                if (!File.Exists(dataPath))
                {
                    return false;
                }

                string[] lines = File.ReadAllLines(dataPath);
                List<string> updatedLines = new List<string>();

                updatedLines.Add(lines[0]);

                bool found = false;
                for (int i = 1; i < lines.Length; i++)
                {
                    string[] fields = ParseCsvLine(lines[i]);

                    if (fields.Length < 2)
                        continue;

                    if (fields[1] == businessId)
                    {
                        found = true;
                        continue;
                    }

                    updatedLines.Add(lines[i]);
                }

                if (!found)
                {
                    return false;
                }

                File.WriteAllLines(tempPath, updatedLines);

                File.Delete(dataPath);
                File.Move(tempPath, dataPath);

                return true;
            }
            catch
            {
                return false;
            }
        }

        private string[] ParseCsvLine(string line)
        {
            List<string> result = new List<string>();
            if (string.IsNullOrEmpty(line))
                return result.ToArray();

            bool inQuotes = false;
            StringBuilder field = new StringBuilder();

            foreach (char c in line)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(field.ToString());
                    field.Clear();
                }
                else
                {
                    field.Append(c);
                }
            }

            result.Add(field.ToString());
            return result.ToArray();
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r"))
            {
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            }
            return field;
        }



    }
}