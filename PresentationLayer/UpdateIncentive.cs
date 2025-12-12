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
    public partial class UpdateIncentive : Form
    {
        private Business selectedBusiness;
        private List<IncentiveDiscount> businessIncentives;
        private IncentiveDiscount selectedIncentive;
        private DiscountType IncentiveType;
        private readonly IncentiveManager _incentiveManager;


        public IncentiveDiscount PreSelectedIncentive { get; set; }


        public UpdateIncentive()
        {
            InitializeComponent();
            _incentiveManager = new IncentiveManager();
        }

        public UpdateIncentive(Business business)
        {
            InitializeComponent();
            selectedBusiness = business;
            _incentiveManager = new IncentiveManager();
        }

        private void radIncentiveAvailable_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlsAvailability();
        }

        private void radNoIncentiveAvailable_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlsAvailability();
        }

        private void UpdateIncentive_Load(object sender, EventArgs e)
        {
            if (selectedBusiness != null)
            {
                lblBusinessName.Text = selectedBusiness.BusinessName;

                if (!string.IsNullOrEmpty(selectedBusiness.BusinessId))
                {
                    lblBusinessId.Text = selectedBusiness.BusinessId;
                }
                else
                {
                    lblBusinessId.Text = "N/A";
                }

                SetupIncentiveTypeComboBox();

                LoadBusinessIncentives();
            }
            else
            {
                MessageBox.Show("No business selected. Please select a business first.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if (PreSelectedIncentive != null)
            {
                for (int i = 0; i < businessIncentives.Count; i++)
                {
                    var incentive = businessIncentives[i];
                    if (incentive.BusinessId == PreSelectedIncentive.BusinessId &&
                        incentive.GetTypeForStorage() == PreSelectedIncentive.GetTypeForStorage())
                    {
                        cboExistingIncentives.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void LoadBusinessIncentives()
        {
            try
            {
                businessIncentives = _incentiveManager.GetIncentivesForBusinessFlexible(selectedBusiness);

                cboExistingIncentives.Items.Clear();
                foreach (LogicLayer.IncentiveDiscount incentive in businessIncentives)
                {
                    cboExistingIncentives.Items.Add(incentive.ToString());
                }

                if (cboExistingIncentives.Items.Count > 0)
                {
                    SetComboBoxValues();
                }
                else
                {
                    MessageBox.Show("No incentives found for this business.",
                        "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading incentives: {ex.Message}\nStack Trace: {ex.StackTrace}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupIncentiveTypeComboBox()
        {
            cboIncentiveType.Items.Clear();
            cboIncentiveType.Items.Add("Choose a Discount Type");

            foreach (Enumerations.DiscountType type in Enum.GetValues(typeof(Enumerations.DiscountType)))
            {
                if (type != Enumerations.DiscountType.Choose_a_Discount_Type)
                {
                    cboIncentiveType.Items.Add(new KeyValuePair<Enumerations.DiscountType, string>(
                        type, type.GetDescription()));
                }
            }

            cboIncentiveType.DisplayMember = "Value"; 
            cboIncentiveType.ValueMember = "Key";    
            cboIncentiveType.SelectedIndex = 0;
        }

        private void SetComboBoxValues()
        {
            if (cboExistingIncentives.Items.Count > 0)
            {
                cboExistingIncentives.SelectedIndex = 0;
                selectedIncentive = businessIncentives[0];

                DisplayIncentiveDetails();
            }
        }

        private void SetIncentiveTypeInComboBox(DiscountType incentiveType)
        {
            try
            {
                if (cboIncentiveType.Items.Count == 0)
                {
                    return;
                }

                cboIncentiveType.SelectedIndex = 0;

                for (int i = 1; i < cboIncentiveType.Items.Count; i++)
                {
                    var item = cboIncentiveType.Items[i];

                    if (item is KeyValuePair<DiscountType, string> pair)
                    {
                        if (pair.Key == incentiveType)
                        {
                            cboIncentiveType.SelectedIndex = i;
                            break;
                        }
                    }
                    else if (i == 0 && incentiveType == DiscountType.Choose_a_Discount_Type)
                    {
                        cboIncentiveType.SelectedIndex = 0;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error setting incentive type: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void cboExistingIncentives_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboExistingIncentives.SelectedIndex >= 0 && cboExistingIncentives.SelectedIndex < businessIncentives.Count)
            {
                selectedIncentive = businessIncentives[cboExistingIncentives.SelectedIndex];
                DisplayIncentiveDetails();
            }
        }

        private void DisplayIncentiveDetails()
        {
            if (selectedIncentive != null)
            {
                radIncentiveAvailable.Checked = selectedIncentive.IncentiveAvailable;
                radNoIncentiveAvailable.Checked = !selectedIncentive.IncentiveAvailable;

                UpdateControlsAvailability();

                if (selectedIncentive.IncentiveAvailable)
                {
                    if (cboIncentiveType.Items.Count > 0)
                    {
                        SetIncentiveTypeInComboBox(selectedIncentive.IncentiveType);
                    }

                    if (selectedIncentive.IncentiveType == Enumerations.DiscountType.Other)
                    {
                        txtCustomType.Text = selectedIncentive.CustomTypeValue;
                        txtCustomType.Enabled = true;
                        lblCustomType.Visible = true;
                        txtCustomType.Visible = true;
                    }
                    else
                    {
                        txtCustomType.Text = string.Empty;
                        txtCustomType.Enabled = false;
                        lblCustomType.Visible = false;
                        txtCustomType.Visible = false;
                    }

                    nudDiscountAmount.Value = (decimal)selectedIncentive.IncentiveAmount;

                    txtDetails.Text = selectedIncentive.IncentiveInfo;
                }
            }
        }


        private void cboIncentiveType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboIncentiveType.SelectedIndex > 0)
            {
                string selectedTypeName = cboIncentiveType.SelectedItem.ToString();
                Enumerations.DiscountType selectedType =
                    Enumerations.GetEnumFromDescription<Enumerations.DiscountType>(selectedTypeName);

                bool isOtherType = selectedType == Enumerations.DiscountType.Other;

                txtCustomType.Enabled = isOtherType;
                lblCustomType.Visible = isOtherType;
                txtCustomType.Visible = isOtherType;

                if (!isOtherType)
                {
                    txtCustomType.Text = string.Empty;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (radIncentiveAvailable.Checked)
            {
                if (cboIncentiveType.SelectedIndex == 0)
                {
                    MessageBox.Show("Please select an incentive type.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selectedTypeName = cboIncentiveType.SelectedItem.ToString();
                Enumerations.DiscountType selectedType =
                    Enumerations.GetEnumFromDescription<Enumerations.DiscountType>(selectedTypeName);

                if (selectedType == Enumerations.DiscountType.Other &&
                    string.IsNullOrWhiteSpace(txtCustomType.Text))
                {
                    MessageBox.Show("Please specify the custom incentive type.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDetails.Text))
                {
                    MessageBox.Show("Please enter details about the incentive.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }


            try
            {
                IncentiveDiscount updatedIncentive = IncentiveDiscount.DeepCopy(selectedIncentive);

                updatedIncentive.IncentiveAvailable = radIncentiveAvailable.Checked;

                if (radIncentiveAvailable.Checked)
                {
                    string selectedTypeName = cboIncentiveType.SelectedItem.ToString();
                    updatedIncentive.IncentiveType =
                        Enumerations.GetEnumFromDescription<Enumerations.DiscountType>(selectedTypeName);

                    if (updatedIncentive.IncentiveType == Enumerations.DiscountType.Other)
                    {
                        updatedIncentive.CustomTypeValue = txtCustomType.Text.Trim();
                    }
                    else
                    {
                        updatedIncentive.CustomTypeValue = null;
                    }

                    updatedIncentive.IncentiveAmount = (double)nudDiscountAmount.Value;
                    updatedIncentive.IncentiveInfo = txtDetails.Text.Trim();
                }
                else
                {
                    updatedIncentive.IncentiveType = Enumerations.DiscountType.Choose_a_Discount_Type;
                    updatedIncentive.IncentiveAmount = 0;
                    updatedIncentive.IncentiveInfo = "No discount or incentive available";
                }

                bool success = _incentiveManager.UpdateIncentive(
                    selectedIncentive.BusinessId,
                    selectedIncentive.GetTypeForStorage(),
                    updatedIncentive);

                if (success)
                {
                    MessageBox.Show($"Incentive successfully updated for {selectedBusiness.BusinessName}.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update incentive.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void UpdateControlsAvailability()
        {
            bool incentiveAvailable = radIncentiveAvailable.Checked;

            cboIncentiveType.Enabled = incentiveAvailable;
            nudDiscountAmount.Enabled = incentiveAvailable;
            txtCustomType.Enabled = incentiveAvailable &&
                (cboIncentiveType.SelectedItem != null &&
                 cboIncentiveType.SelectedItem.ToString() == "Other");

            if (!incentiveAvailable)
            {
                txtDetails.Text = "No discount or incentive available";
                txtDetails.Enabled = false;
            }
            else
            {
                if (txtDetails.Text == "No discount or incentive available")
                {
                    txtDetails.Text = string.Empty;
                }
                txtDetails.Enabled = true;
            }
        }
    }
}