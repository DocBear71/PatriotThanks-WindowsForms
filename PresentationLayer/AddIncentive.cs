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

namespace PresentationLayer
{
    public partial class AddIncentive : Form
    {
        private Business selectedBusiness;
        private readonly IncentiveManager _incentiveManager;
        

        public AddIncentive()
        {
            InitializeComponent();
            _incentiveManager = new IncentiveManager();
        }

        public AddIncentive(Business business)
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


        private void AddIncentive_Load(object sender, EventArgs e)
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
            }
            else
            {
                MessageBox.Show("No business selected. Please select a business first.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            radIncentiveAvailable.Checked = true;
            radNoIncentiveAvailable.Checked = false;

            UpdateControlsAvailability();

            cboIncentiveType.Items.Clear();
            cboIncentiveType.Items.Add("Choose a Discount Type");

            foreach (Enumerations.DiscountType type in Enum.GetValues(typeof(Enumerations.DiscountType)))
            {
                if (type != Enumerations.DiscountType.Choose_a_Discount_Type)
                {
                    cboIncentiveType.Items.Add(type.GetDescription());
                }
            }

            cboIncentiveType.SelectedIndex = 0;

            txtCustomType.Enabled = false;
            nudDiscountAmount.Value = 10; 
            txtDetails.Text = string.Empty;

        }

        private void cboIncentiveType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboIncentiveType.SelectedItem != null &&
                cboIncentiveType.SelectedItem.ToString() == "Other")
            {
                txtCustomType.Enabled = true;
                lblCustomType.Visible = true;
                txtCustomType.Visible = true;
            }
            else
            {
                txtCustomType.Enabled = false;
                lblCustomType.Visible = false;
                txtCustomType.Visible = false;
                txtCustomType.Text = string.Empty;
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

                if (cboIncentiveType.SelectedItem.ToString() == "Other" &&
                    string.IsNullOrWhiteSpace(txtCustomType.Text))
                {
                    MessageBox.Show("Please specify the custom incentive type.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                IncentiveDiscount incentive = new IncentiveDiscount();
                incentive.BusinessName = selectedBusiness.BusinessName;
                incentive.BusinessId = selectedBusiness.BusinessId;

                incentive.IncentiveAvailable = radIncentiveAvailable.Checked;

                if (radIncentiveAvailable.Checked)
                {
                    string selectedType = cboIncentiveType.SelectedItem.ToString();
                    incentive.IncentiveType = Enumerations.GetEnumFromDescription<Enumerations.DiscountType>(selectedType);

                    if (incentive.IncentiveType == Enumerations.DiscountType.Other)
                    {
                        incentive.CustomTypeValue = txtCustomType.Text.Trim();
                    }

                    incentive.IncentiveAmount = (double)nudDiscountAmount.Value;
                    incentive.IncentiveInfo = txtDetails.Text.Trim();
                }
                else
                {
                    incentive.IncentiveType = Enumerations.DiscountType.Choose_a_Discount_Type;
                    incentive.IncentiveAmount = 0;
                    incentive.IncentiveInfo = "No discount or incentive available";
                }

                bool success = _incentiveManager.AddIncentive(incentive);

                if (success)
                {
                    MessageBox.Show($"Incentive successfully added for {selectedBusiness.BusinessName}.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add incentive. The incentive may already exist for this business.",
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