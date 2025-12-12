using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using DataDomain;
using static DataDomain.Enumerations;
using System.Text;

namespace DataAccessLayer
{
    public class IncentiveDiscountDAO
    {
        private string dataPath = AppEnvironment.DataFolder + "incentives.csv";

        public bool SaveIncentive(
            string businessName, 
            string businessId,    
            bool incentiveAvailable,
            DiscountType type,
            double incentiveAmount,
            string incentiveInfo,
            string customTypeValue = null,
            DateTime? dateTime = null)
        {
            if (dateTime == null)
                dateTime = DateTime.Now;

            string currentUser = LoginSessionManager.currentUser?.Email ?? "System";
            bool saved = false;

            try
            {
                Directory.CreateDirectory(AppEnvironment.DataFolder);

                bool fileExists = File.Exists(dataPath);
                using (FileStream incentiveFile = new FileStream(dataPath, FileMode.Append, FileAccess.Write))
                using (StreamWriter fileWriter = new StreamWriter(incentiveFile))
                {
                    if (!fileExists)
                    {
                        string headerRow = "businessName,businessId,incentiveAvailable,incentiveType,incentiveAmount,incentiveInfo,createdBy,dateCreated";
                        fileWriter.WriteLine(headerRow);
                    }

                    businessName = EscapeCsvField(businessName);
                    businessId = EscapeCsvField(businessId);
                    incentiveInfo = EscapeCsvField(incentiveInfo);
                    currentUser = EscapeCsvField(currentUser);

                    String incentiveRecord = businessName + "," +
                                            businessId + "," +
                                            incentiveAvailable + "," +
                                            type.ToString() + "," +
                                            incentiveAmount.ToString() + "," +
                                            incentiveInfo + "," +
                                            currentUser + "," +
                                            dateTime.Value.ToString();

                    fileWriter.WriteLine(incentiveRecord);
                    saved = true;
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Save Failed.", ex);
            }
            return saved;
        }

        public bool UpdateIncentive(
            String originalBusinessName,
            String originalBusinessId,
            bool IncentiveAvailable,
            DiscountType Type,
            double incentiveAmount,
            string incentiveInfo,
            string createdBy,
            string updatedBy = null
            )
        {
            string currentUserName = LoginSessionManager.currentUser?.Email ?? "Unknown";

            string effectiveUpdatedBy = !string.IsNullOrEmpty(updatedBy) ? updatedBy : currentUserName;

            DateTime updateDateTime = DateTime.Now;

            bool updated = false;
            string tempPath = AppEnvironment.DataFolder + "incentives_temp.csv";

            try
            {
                if (!File.Exists(dataPath))
                {
                    throw new FileNotFoundException("Incentives file not found.");
                }

                List<string> updatedLines = new List<string>();

                string[] lines = File.ReadAllLines(dataPath);

                string header = lines[0];
                if (!header.Contains("updatedBy") || !header.Contains("updateDateTime"))
                {
                    header = header + ",updatedBy,updateDateTime,updateHistory";
                }
                updatedLines.Add(header);

                for (int i = 1; i < lines.Length; i++)
                {
                    string[] fields = lines[i].Split(',');

                    if (fields.Length < 2)
                    {
                        updatedLines.Add(lines[i]);
                        continue;
                    }

                    if ((originalBusinessId != null && fields[1] == originalBusinessId) ||
                        (originalBusinessName != null && fields[0] == originalBusinessName))
                    {
                        string originalCreatedBy = fields.Length > 6 ? fields[6] : createdBy;
                        string originalCreatedDate = fields.Length > 7 ? fields[7] : DateTime.Now.ToString();

                        string updateHistory = "";
                        if (fields.Length > 10)
                        {
                            updateHistory = fields[10];
                        }

                        if (!string.IsNullOrEmpty(updateHistory))
                        {
                            updateHistory += ";";
                        }
                        updateHistory += effectiveUpdatedBy + "|" + updateDateTime.ToString();

                        String incentiveRecord = originalBusinessName + "," +
                                              originalBusinessId + "," +
                                              IncentiveAvailable + "," +
                                              Type.ToString() + "," +
                                              incentiveAmount.ToString() + "," +
                                              incentiveInfo + "," +
                                              originalCreatedBy + "," +
                                              originalCreatedDate + "," +
                                              effectiveUpdatedBy + "," +
                                              updateDateTime.ToString() + "," +
                                              updateHistory;

                        updatedLines.Add(incentiveRecord);
                        updated = true;
                    }
                    else
                    {
                        string line = lines[i];
                        string[] currentFields = line.Split(',');

                        if (currentFields.Length < 10)
                        {
                            line = line + ",,,";
                        }

                        updatedLines.Add(line);
                    }
                }

                if (updated)
                {
                    File.WriteAllLines(tempPath, updatedLines);

                    File.Delete(dataPath);
                    File.Move(tempPath, dataPath);
                }
                else
                {
                    Console.WriteLine($"No incentive found to update for business: {originalBusinessName ?? originalBusinessId}");
                    throw new ApplicationException($"No incentive found to update for business: {originalBusinessName ?? originalBusinessId}");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Failed to update incentive record. Updated by: {effectiveUpdatedBy}", ex);
            }

            return updated;
        }

        public List<IncentiveDiscountEntity> RestoreIncentives()
        {
            List<IncentiveDiscountEntity> incentives = new List<IncentiveDiscountEntity>();
            string dataPath = AppEnvironment.DataFolder + "incentives.csv";

            try
            {
                if (!File.Exists(dataPath))
                {
                    return incentives;
                }

                string[] allLines = File.ReadAllLines(dataPath);
                if (allLines.Length <= 1) 
                    return incentives;

                string header = allLines[0];
                Dictionary<string, int> columnMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                string[] headers = ParseCsvLine(header);
                for (int i = 0; i < headers.Length; i++)
                {
                    columnMap[headers[i].ToLower()] = i;
                }

                for (int lineIndex = 1; lineIndex < allLines.Length; lineIndex++)
                {
                    string line = allLines[lineIndex];
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] fields = ParseCsvLine(line);
                    if (fields.Length < 5) 
                        continue;

                    IncentiveDiscountEntity incentive = new IncentiveDiscountEntity();

                    incentive.BusinessName = GetParsedFieldValue(fields, columnMap, "businessname", 0);
                    incentive.BusinessId = GetParsedFieldValue(fields, columnMap, "businessid", 1);

                    bool incentiveAvailable;
                    if (bool.TryParse(GetParsedFieldValue(fields, columnMap, "incentiveavailable", 2), out incentiveAvailable))
                    {
                        incentive.IncentiveAvailable = incentiveAvailable;
                    }

                    string typeStr = GetParsedFieldValue(fields, columnMap, "incentivetype", 3);
                    if (!string.IsNullOrEmpty(typeStr))
                    {
                        if (typeStr.ToUpper().StartsWith("OTHER:"))
                        {
                            incentive.IncentiveType = Enumerations.DiscountType.Other;
                            incentive.CustomTypeValue = typeStr.Substring(6);
                        }
                        else
                        {
                            try
                            {
                                incentive.IncentiveType = typeStr.GetEnumFromDescription<Enumerations.DiscountType>();
                            }
                            catch
                            {
                                incentive.IncentiveType = Enumerations.DiscountType.Other;
                                incentive.CustomTypeValue = typeStr;
                            }
                        }
                    }

                    double amount;
                    string amountStr = GetParsedFieldValue(fields, columnMap, "incentiveamount", 4);
                    if (double.TryParse(amountStr, out amount))
                    {
                        incentive.IncentiveAmount = amount;
                    }

                    incentive.IncentiveInfo = GetParsedFieldValue(fields, columnMap, "incentiveinfo", 5);

                    incentive.CreatedBy = GetParsedFieldValue(fields, columnMap, "createdby", 6);

                    string dateStr = GetParsedFieldValue(fields, columnMap, "datecreated", 7);
                    DateTime createdDate;
                    if (DateTime.TryParse(dateStr, out createdDate))
                    {
                        incentive.DateCreated = createdDate;
                    }
                    else
                    {
                        incentive.DateCreated = DateTime.Now; 
                    }

                    incentive.UpdatedBy = GetParsedFieldValue(fields, columnMap, "updatedby", 8);

                    string updateDateStr = GetParsedFieldValue(fields, columnMap, "updatedatetime", 9);
                    DateTime updateDate;
                    if (DateTime.TryParse(updateDateStr, out updateDate))
                    {
                        incentive.DateUpdated = updateDate;
                    }
                    else
                    {
                        incentive.DateUpdated = incentive.DateCreated; 
                    }

                    incentive.UpdateHistory = GetParsedFieldValue(fields, columnMap, "updatehistory", 10);

                    incentives.Add(incentive);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error restoring incentives: " + ex.Message);
                throw new ApplicationException("Failed to restore incentives from CSV file.", ex);
            }

            return incentives;
        }

        private static string[] ParseCsvLine(string line)
        {
            List<string> result = new List<string>();
            if (string.IsNullOrEmpty(line))
                return result.ToArray();

            int pos = 0;
            bool isInQuotes = false;
            StringBuilder fieldBuilder = new StringBuilder();

            while (pos < line.Length)
            {
                char currentChar = line[pos];

                if (currentChar == '"')
                {
                    if (isInQuotes && pos + 1 < line.Length && line[pos + 1] == '"')
                    {
                        fieldBuilder.Append('"');
                        pos++;
                    }
                    else
                    {
                        isInQuotes = !isInQuotes;
                    }
                }
                else if (currentChar == ',' && !isInQuotes)
                {
                    result.Add(fieldBuilder.ToString());
                    fieldBuilder.Clear();
                }
                else
                {
                    fieldBuilder.Append(currentChar);
                }

                pos++;
            }

            result.Add(fieldBuilder.ToString());
            return result.ToArray();
        }

        private static string GetParsedFieldValue(string[] fields, Dictionary<string, int> columnMap, string columnName, int defaultIndex)
        {
            if (columnMap.ContainsKey(columnName) && columnMap[columnName] < fields.Length)
            {
                return fields[columnMap[columnName]];
            }
            else if (defaultIndex < fields.Length)
            {
                return fields[defaultIndex];
            }
            return string.Empty;
        }

        private static string GetFieldValue(string[] fields, Dictionary<string, int> columnMap, string columnName, int defaultIndex)
        {
            if (columnMap.ContainsKey(columnName) && columnMap[columnName] < fields.Length)
            {
                return fields[columnMap[columnName]];
            }
            else if (defaultIndex < fields.Length)
            {
                return fields[defaultIndex];
            }
            return string.Empty;
        }

       
        public List<IncentiveDiscountEntity> GetAllIncentives()
        {
            List<IncentiveDiscountEntity> incentives = new List<IncentiveDiscountEntity>();

            try
            {
                if (!File.Exists(dataPath))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(dataPath));
                    File.WriteAllText(dataPath, "businessName,businessId,incentiveAvailable,incentiveType,incentiveAmount,incentiveInfo,createdBy,dateCreated,updatedBy,updateDateTime,updateHistory\n");
                    return incentives;
                }

                string[] lines = File.ReadAllLines(dataPath);
                bool headerSkipped = false;
                Dictionary<string, int> columnMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                foreach (string line in lines)
                {
                    if (!headerSkipped)
                    {
                        string[] headers = ParseCsvLine(line);
                        for (int i = 0; i < headers.Length; i++)
                        {
                            columnMap[headers[i].ToLower()] = i;
                        }
                        headerSkipped = true;
                        continue;
                    }

                    string[] parts = ParseCsvLine(line);
                    if (parts.Length < 5) continue;

                    try
                    {
                        IncentiveDiscountEntity incentive = new IncentiveDiscountEntity();

                        incentive.BusinessName = GetFieldValue(parts, columnMap, "businessname", 0);
                        incentive.BusinessId = GetFieldValue(parts, columnMap, "businessid", 1);

                        bool incentiveAvailable;
                        if (bool.TryParse(GetFieldValue(parts, columnMap, "incentiveavailable", 2), out incentiveAvailable))
                        {
                            incentive.IncentiveAvailable = incentiveAvailable;
                        }

                        string typeStr = GetFieldValue(parts, columnMap, "incentivetype", 3);
                        if (!string.IsNullOrEmpty(typeStr))
                        {
                            if (typeStr.ToUpper().StartsWith("OTHER:"))
                            {
                                incentive.IncentiveType = Enumerations.DiscountType.Other;
                                incentive.CustomTypeValue = typeStr.Substring(6);
                            }
                            else
                            {
                                string normalizedType = typeStr;

                                if (typeStr.StartsWith("[") && typeStr.Contains(","))
                                {
                                    int endIndex = typeStr.IndexOf(",");
                                    if (endIndex > 1)
                                    {
                                        normalizedType = typeStr.Substring(1, endIndex - 1).Trim();
                                    }
                                }

                                try
                                {
                                    incentive.IncentiveType = normalizedType.GetEnumFromDescription<Enumerations.DiscountType>();
                                }
                                catch
                                {
                                    incentive.IncentiveType = Enumerations.DiscountType.Other;
                                    incentive.CustomTypeValue = typeStr;
                                }
                            }
                        }

                        double amount;
                        if (double.TryParse(GetFieldValue(parts, columnMap, "incentiveamount", 4), out amount))
                        {
                            incentive.IncentiveAmount = amount;
                        }

                        incentive.IncentiveInfo = GetFieldValue(parts, columnMap, "incentiveinfo", 5);

                        incentive.CreatedBy = GetFieldValue(parts, columnMap, "createdby", 6);

                        string dateCreatedStr = GetFieldValue(parts, columnMap, "datecreated", 7);
                        DateTime dateCreated;
                        if (DateTime.TryParse(dateCreatedStr, out dateCreated))
                        {
                            incentive.DateCreated = dateCreated;
                        }
                        else
                        {
                            incentive.DateCreated = DateTime.Now;
                        }

                        incentive.UpdatedBy = GetFieldValue(parts, columnMap, "updatedby", 8);

                        string updateDateStr = GetFieldValue(parts, columnMap, "updatedatetime", 9);
                        DateTime updateDate;
                        if (DateTime.TryParse(updateDateStr, out updateDate))
                        {
                            incentive.DateUpdated = updateDate;
                        }
                        else
                        {
                            incentive.DateUpdated = incentive.DateCreated;
                        }

                        incentive.UpdateHistory = GetFieldValue(parts, columnMap, "updatehistory", 10);

                        incentives.Add(incentive);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error parsing incentive data: " + ex.Message);
                    }
                }

                incentives = incentives.OrderBy(i => i.BusinessName)
                                       .ThenBy(i => i.BusinessId, StringComparer.OrdinalIgnoreCase)
                                       .ThenBy(i => i.IncentiveType)
                                       .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting incentives: " + ex.Message);
            }

            return incentives;
        }

        public List<IncentiveDiscountEntity> GetIncentivesByBusiness(string businessName)
        {
            return GetAllIncentives()
                .Where(i => i.BusinessName.Equals(businessName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<IncentiveDiscountEntity> GetIncentivesByBusinessId(string businessId)
        {
            if (string.IsNullOrEmpty(businessId))
            {
                return new List<IncentiveDiscountEntity>();
            }

            return GetAllIncentives()
                .Where(i => businessId.Equals(i.BusinessId, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<IncentiveDiscountEntity> GetIncentivesForBusiness(Business business)
        {
            if (business == null)
            {
                return new List<IncentiveDiscountEntity>();
            }

            if (!string.IsNullOrEmpty(business.BusinessId))
            {
                var byId = GetIncentivesByBusinessId(business.BusinessId);
                if (byId.Count > 0)
                    return byId;
            }

            var byName = GetIncentivesByBusiness(business.BusinessName);

            return byName;
        }

        public List<IncentiveDiscountEntity> GetIncentivesForBusinessFlexible(Business business)
        {
            if (business == null)
            {
                return new List<IncentiveDiscountEntity>();
            }

            List<IncentiveDiscountEntity> allIncentives = GetAllIncentives();

            if (!string.IsNullOrEmpty(business.BusinessId))
            {
                return allIncentives
                    .Where(i => !string.IsNullOrEmpty(i.BusinessId) &&
                              i.BusinessId.Equals(business.BusinessId, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return allIncentives
                .Where(i => i.BusinessName.Equals(business.BusinessName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public bool AddIncentive(IncentiveDiscountEntity incentive, bool businessAlreadyValidated = false)
        {
            if (!businessAlreadyValidated)
            {
                bool businessExists = false;
                {
                    var businessDAO = new BusinessDataAccessOperator();
                    var allBusinesses = businessDAO.RestoreBusiness();

                    if (!string.IsNullOrEmpty(incentive.BusinessId))
                    {
                        businessExists = allBusinesses.Any(b => b.BusinessId == incentive.BusinessId);
                    }
                    else if (!string.IsNullOrEmpty(incentive.BusinessName))
                    {
                        businessExists = allBusinesses.Any(b =>
                            b.BusinessName.Equals(incentive.BusinessName, StringComparison.OrdinalIgnoreCase));
                    }
                }

                if (!businessExists)
                {
                    throw new ApplicationException("The business does not exist in the system");
                }
            }

            List<IncentiveDiscountEntity> existingIncentives = GetAllIncentives();

            bool exactMatch = false;

            if (!string.IsNullOrEmpty(incentive.BusinessId))
            {
                exactMatch = existingIncentives.Any(i =>
                    i.BusinessId.Equals(incentive.BusinessId, StringComparison.OrdinalIgnoreCase) &&
                    i.IncentiveType == incentive.IncentiveType &&
                    i.IncentiveAmount == incentive.IncentiveAmount &&
                    i.IncentiveInfo == incentive.IncentiveInfo);
            }
            else
            {
                exactMatch = existingIncentives.Any(i =>
                    i.BusinessName.Equals(incentive.BusinessName, StringComparison.OrdinalIgnoreCase) &&
                    i.IncentiveType == incentive.IncentiveType &&
                    i.IncentiveAmount == incentive.IncentiveAmount &&
                    i.IncentiveInfo == incentive.IncentiveInfo);
            }

            if (exactMatch)
            {
                throw new ApplicationException("An identical incentive already exists for this business");
            }

            existingIncentives.Add(incentive);

            return SaveIncentivesToCsv(existingIncentives);
        }

        public bool UpdateIncentive(string businessId, string incentiveTypeStr, IncentiveDiscountEntity updatedIncentive)
        {
            List<IncentiveDiscountEntity> incentives = GetAllIncentives();
            int indexToUpdate = -1;

            string baseType = incentiveTypeStr;
            if (incentiveTypeStr.Contains(":"))
            {
                baseType = incentiveTypeStr.Substring(0, incentiveTypeStr.IndexOf(":"));
            }

            for (int i = 0; i < incentives.Count; i++)
            {
                IncentiveDiscountEntity incentive = incentives[i];
                if (businessId != null && businessId.Equals(incentive.BusinessId, StringComparison.OrdinalIgnoreCase))
                {
                    if (incentive.IncentiveType == Enumerations.DiscountType.Other &&
                        (Enumerations.DiscountType)Enum.Parse(typeof(Enumerations.DiscountType), baseType) == Enumerations.DiscountType.Other)
                    {
                        indexToUpdate = i;
                        break;
                    }
                    else if (incentive.IncentiveType == (Enumerations.DiscountType)Enum.Parse(typeof(Enumerations.DiscountType), baseType))
                    {
                        indexToUpdate = i;
                        break;
                    }
                }
            }

            if (indexToUpdate != -1)
            {
                incentives[indexToUpdate] = updatedIncentive;
                return SaveIncentivesToCsv(incentives);
            }
            else
            {
                throw new ApplicationException("Incentive not found");
            }
        }

        public bool UpdateIncentive(string businessId, string originalType,
                                      bool incentiveAvailable, DiscountType type,
                                      double amount, string info, string customTypeValue)
        {
            string currentUser = LoginSessionManager.currentUser?.Email ?? "Unknown";

            string businessName = null;
            var businessDAO = new BusinessDataAccessOperator();
            var business = businessDAO.RestoreBusiness()
                .FirstOrDefault(b => b.BusinessId == businessId);

            if (business != null)
            {
                businessName = business.BusinessName;
            }
            else
            {
                businessName = businessId;
            }

            bool recordExists = false;

            List<IncentiveDiscountEntity> incentives = GetAllIncentives();
            foreach (var existing in incentives)
            {
                if (existing.BusinessId == businessId && existing.IncentiveType == type)
                {
                    recordExists = true;
                    break;
                }
            }

            if (recordExists)
            {
                return UpdateIncentive(
                    businessName,
                    businessId,
                    incentiveAvailable,
                    type,
                    amount,
                    info,
                    currentUser,
                    null
                );
            }
            else
            {
                return SaveIncentive(
                    businessName,
                    businessId,
                    incentiveAvailable,
                    type,
                    amount,
                    info,
                    currentUser,
                    DateTime.Now
                );
            }
        }

        public bool DeleteIncentive(string businessId, string incentiveType)
        {
            List<IncentiveDiscountEntity> incentives = GetAllIncentives();
            int indexToRemove = -1;

            string baseType = incentiveType;
            if (incentiveType.Contains(":"))
            {
                baseType = incentiveType.Substring(0, incentiveType.IndexOf(":"));
            }

            try
            {
                Enumerations.DiscountType typeEnum = (Enumerations.DiscountType)Enum.Parse(typeof(Enumerations.DiscountType), baseType);

                for (int i = 0; i < incentives.Count; i++)
                {
                    IncentiveDiscountEntity incentive = incentives[i];

                    bool isMatch = businessId != null &&
                                   businessId.Equals(incentive.BusinessId, StringComparison.OrdinalIgnoreCase) &&
                                   incentive.IncentiveType == typeEnum;

                    if (isMatch && typeEnum == Enumerations.DiscountType.Other && incentiveType.Contains(":"))
                    {
                        string customValue = incentiveType.Substring(incentiveType.IndexOf(":") + 1);
                        isMatch = customValue.Equals(incentive.CustomTypeValue, StringComparison.OrdinalIgnoreCase);
                    }

                    if (isMatch)
                    {
                        indexToRemove = i;
                        break;
                    }
                }

                if (indexToRemove != -1)
                {
                    incentives.RemoveAt(indexToRemove);
                    return SaveIncentivesToCsv(incentives);
                }
                else
                {
                    throw new ApplicationException("Incentive not found");
                }
            }
            catch (Exception ex) 
            {
                throw new ApplicationException("Invalid incentive type: " + baseType, ex);
            }
        }

        private bool SaveIncentivesToCsv(List<IncentiveDiscountEntity> incentives)
        {
            try
            {
                string directory = Path.GetDirectoryName(dataPath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                List<string> lines = new List<string>();
                lines.Add("businessName,businessId,incentiveAvailable,incentiveType,incentiveAmount,incentiveInfo,createdBy,dateCreated,updatedBy,updateDateTime,updateHistory");

                foreach (IncentiveDiscountEntity incentive in incentives)
                {
                    string businessName = EscapeCsvField(incentive.BusinessName);
                    string businessId = EscapeCsvField(incentive.BusinessId ?? "");
                    string incentiveType = incentive.GetTypeForStorage();
                    string incentiveAmount = incentive.IncentiveAmount.ToString();
                    string incentiveInfo = EscapeCsvField(incentive.IncentiveInfo);
                    string createdBy = EscapeCsvField(incentive.CreatedBy ?? "");
                    string updatedBy = EscapeCsvField(incentive.UpdatedBy ?? "");
                    string updateHistory = EscapeCsvField(incentive.UpdateHistory ?? "");

                    DateTime createdDate = incentive.DateCreated;
                    if (createdDate == DateTime.MinValue || createdDate == default(DateTime))
                    {
                        createdDate = DateTime.Now;
                    }

                    DateTime updatedDate = incentive.DateUpdated;
                    if (updatedDate == DateTime.MinValue || updatedDate == default(DateTime))
                    {
                        updatedDate = createdDate; 
                    }


                    string line = string.Join(",",
                        businessName,
                        businessId,
                        incentive.IncentiveAvailable.ToString(),
                        incentiveType,
                        incentiveAmount,
                        incentiveInfo,
                        createdBy,
                        incentive.DateCreated.ToString(),
                        updatedBy,
                        incentive.DateUpdated.ToString(),
                        updateHistory);

                    lines.Add(line);
                }

                File.WriteAllLines(dataPath, lines);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving incentives: " + ex.Message);
                return false;
            }
        }

        private static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            }
            return field;
        }
    }
}