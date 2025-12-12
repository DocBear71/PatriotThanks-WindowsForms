using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataDomain;
using LogicLayer;
using static DataDomain.Enumerations;

namespace PresentationLayer
{
    public partial class NewBusiness : Form
    {
        private Business _existingBusiness;
        private bool _isEditMode = false;

        public NewBusiness()
        {
            InitializeComponent();
            lblStatusMessage.Text = "Please complete all fields to add a business to the database.";
        }

        public NewBusiness(Business existingBusiness)
        {
            InitializeComponent();
            _existingBusiness = existingBusiness;
            _isEditMode = true;

            this.Text = "Update Business";
            lblNewBusiness.Text = "Patriot Thanks: Update a Business";
            lblStatusMessage.Text = "Update the business information as needed.";
            btnSubmit.Text = "Update";

            PopulateBusinessData();
        }

        private void PopulateBusinessData()
        {
            if (_existingBusiness == null) return;

            txtBusinessName.Text = _existingBusiness.BusinessName;
            txtBusinessAddress1.Text = _existingBusiness.BusinessAddress1;
            txtBusinessAddress2.Text = _existingBusiness.BusinessAddress2;
            txtBusinessCity.Text = _existingBusiness.BusinessCity;
            txtBusinessZip.Text = _existingBusiness.BusinessZip;
            txtPhoneNumber.Text = _existingBusiness.PhoneNumber;

            try
            {
                State stateEnum = Enumerations.GetEnumFromDescription<State>(_existingBusiness.BusinessState);
                string stateDesc = stateEnum.GetDescription();

                for (int i = 0; i < cboChooseBusinessState.Items.Count; i++)
                {
                    if (cboChooseBusinessState.Items[i].ToString().Equals(stateDesc, StringComparison.OrdinalIgnoreCase))
                    {
                        cboChooseBusinessState.SelectedIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting state: {ex.Message}");
                if (cboChooseBusinessState.Items.Count > 0)
                    cboChooseBusinessState.SelectedIndex = 0;
            }

            try
            {
                string typeDesc = _existingBusiness.Type.GetDescription();

                for (int i = 0; i < cboChooseBusinessType.Items.Count; i++)
                {
                    if (cboChooseBusinessType.Items[i].ToString().Equals(typeDesc, StringComparison.OrdinalIgnoreCase))
                    {
                        cboChooseBusinessType.SelectedIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting business type: {ex.Message}");
                if (cboChooseBusinessType.Items.Count > 0)
                    cboChooseBusinessType.SelectedIndex = 0;
            }
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            if (_isEditMode)
            {
                PopulateBusinessData();
            }
            else
            {
                resetScreen();
            }
        }

        private void resetScreen()
        {
            txtBusinessName.Text = "";
            txtBusinessAddress1.Text = "";
            txtBusinessAddress2.Text = "";
            txtBusinessCity.Text = "";
            cboChooseBusinessState.SelectedIndex = 0;
            txtBusinessZip.Text = "";
            cboChooseBusinessType.SelectedIndex = 0;
            txtPhoneNumber.Text = "";
        }

        private void btnReturnToPrevious_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var validator = new BusinessInputValidator();
            var errors = validator.ValidateAllFields(
            txtBusinessName.Text,
            txtBusinessAddress1.Text,
            txtBusinessAddress2.Text,
            txtBusinessCity.Text,
            cboChooseBusinessState.Text,
            txtBusinessZip.Text,
            cboChooseBusinessType.Text,
            txtPhoneNumber.Text,
            !_isEditMode
                );

            if (errors.Count > 0)
            {
                string firstError = errors.First().Value;
                MessageBox.Show(firstError, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string confirmationMessage =
                $"Please confirm the following information is correct:\n\n" +
                $"Business Name: {txtBusinessName.Text}\n" +
                $"Address: {txtBusinessAddress1.Text}\n" +
                (string.IsNullOrEmpty(txtBusinessAddress2.Text) ? "" : $"Address 2: {txtBusinessAddress2.Text}\n") +
                $"City: {txtBusinessCity.Text}\n" +
                $"State: {cboChooseBusinessState.Text}\n" +
                $"ZIP: {txtBusinessZip.Text}\n" +
                $"Business Type: {cboChooseBusinessType.Text}\n" +
                $"Phone Number: {txtPhoneNumber.Text}\n\n" +
                (_isEditMode ? "Do you want to update this business?" : "Do you want to submit this registration?");

            DialogResult result = MessageBox.Show(
                confirmationMessage,
                _isEditMode ? "Confirm Update" : "Confirm Registration",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    BusinessAdd business = new BusinessAdd();

                    State selectedState = Enumerations.GetEnumFromDescription<State>(cboChooseBusinessState.Text);
                    BusinessType selectedType = Enumerations.GetEnumFromDescription<BusinessType>(cboChooseBusinessType.Text);

                    bool saved;

                    if (_isEditMode)
                    {
                        Business updatedBusiness = new Business
                        {
                            BusinessId = _existingBusiness.BusinessId,
                            BusinessName = txtBusinessName.Text,
                            BusinessAddress1 = txtBusinessAddress1.Text,
                            BusinessAddress2 = txtBusinessAddress2.Text,
                            BusinessCity = txtBusinessCity.Text,
                            BusinessState = selectedState.ToString(),
                            BusinessZip = txtBusinessZip.Text,
                            Type = selectedType,
                            PhoneNumber = txtPhoneNumber.Text,
                            BusinessDateAdded = _existingBusiness.BusinessDateAdded
                        };

                        saved = business.ForceUpdateBusiness(_existingBusiness.BusinessId, updatedBusiness);
                    }
                    else
                    {
                        saved = business.SaveBusiness(
                            txtBusinessName.Text,
                            txtBusinessAddress1.Text,
                            txtBusinessAddress2.Text,
                            txtBusinessCity.Text,
                            selectedState.ToString(),
                            txtBusinessZip.Text,
                            selectedType,
                            txtPhoneNumber.Text
                        );
                    }

                    if (saved)
                    {
                        MessageBox.Show(_isEditMode ? "Business Update Successful!" : "Business Add Successful!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        if (!_isEditMode)
                        {
                            this.Close();
                        }
                        else
                        {
                            this.Close();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Failed to save Business data. Please try again.",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                catch (ApplicationException ex)
                {
                    MessageBox.Show($"Business operation failed: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Operation failed: {ex.Message}\n\nPlease try again or contact support.",
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);

                    Console.WriteLine($"Exception details: {ex}");
                }
            }
        }

        private void btnDiagnostics_Click(object sender, EventArgs e)
        {
            string dataPath = AppEnvironment.DataFolder + "business.csv";

            try
            {
                if (!File.Exists(dataPath))
                {
                    MessageBox.Show("Business data file not found.", "Diagnostics", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string[] lines = File.ReadAllLines(dataPath);
                StringBuilder report = new StringBuilder();

                report.AppendLine($"CSV File: {dataPath}");
                report.AppendLine($"Total lines: {lines.Length}");
                report.AppendLine();
                report.AppendLine("Header:");
                report.AppendLine(lines[0]);
                report.AppendLine();

                if (_existingBusiness != null)
                {
                    report.AppendLine("Current Business Record:");
                    for (int i = 1; i < lines.Length; i++)
                    {
                        string[] fields = lines[i].Split(',');
                        if (fields.Length > 1 && fields[1] == _existingBusiness.BusinessId)
                        {
                            report.AppendLine(lines[i]);
                            report.AppendLine();
                            report.AppendLine("Fields analysis:");
                            for (int j = 0; j < fields.Length; j++)
                            {
                                report.AppendLine($"Field {j}: '{fields[j]}'");
                            }
                            break;
                        }
                    }
                }

                MessageBox.Show(report.ToString(), "CSV Diagnostics", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Diagnostics failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NewBusiness_Load(object sender, EventArgs e)
        {
            cboChooseBusinessState.Items.Clear();
            foreach (State state in Enum.GetValues(typeof(State)))
            {
                cboChooseBusinessState.Items.Add(state.GetDescription());
            }
            cboChooseBusinessState.SelectedIndex = 0;

            cboChooseBusinessType.Items.Clear();
            foreach (BusinessType type in Enum.GetValues(typeof(BusinessType)))
            {
                cboChooseBusinessType.Items.Add(type.GetDescription());
            }
            cboChooseBusinessType.SelectedIndex = 0;

            if (_isEditMode && _existingBusiness != null)
            {
                PopulateBusinessData();
            }

            BusinessManager business = new BusinessManager();
            bool filesAccessible = business.CheckForFileLocks();

            if (!filesAccessible)
            {
                MessageBox.Show("Warning: The business .csv file appears to be locked by another process. " +
                                "This might cause update operations to fail.",
                                "File Lock Warning",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }
    }
}