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
    public partial class BusinessDetails : Form
    {
        private Business business;

        public BusinessDetails()
        {
            InitializeComponent();
        }

        public BusinessDetails(Business business)
        {
            InitializeComponent();
            this.business = business;
        }

        private void BusinessDetails_Load(object sender, EventArgs e)
        {
            if (business != null)
            {
                lblBusinessName.Text = business.BusinessName;
                lblBusinessId.Text = !string.IsNullOrEmpty(business.BusinessId)
                    ? business.BusinessId
                    : "N/A";

                lblAddress1.Text = business.BusinessAddress1;
                lblAddress2.Text = !string.IsNullOrEmpty(business.BusinessAddress2)
                    ? business.BusinessAddress2
                    : "N/A";
                lblCity.Text = business.BusinessCity;
                lblState.Text = business.BusinessState;
                lblZip.Text = business.BusinessZip;
                lblPhone.Text = business.PhoneNumber;
                lblType.Text = business.Type.GetDescription();
                lblDateAdded.Text = business.BusinessDateAdded.ToShortDateString();

                LoadIncentives();
            }
            else
            {
                MessageBox.Show("Error: Missing business information.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void LoadIncentives()
        {
            try
            {
                IncentiveManager incentiveManager = new IncentiveManager();
                var incentives = incentiveManager.GetIncentivesForBusiness(business);

                if (incentives != null && incentives.Any())
                {
                    lblActiveIncentives.Text = incentives.Count(i => i.IncentiveAvailable).ToString();

                    var activeIncentive = incentives.FirstOrDefault(i => i.IncentiveAvailable);
                    if (activeIncentive != null)
                    {
                        lblCurrentDiscount.Text = activeIncentive.IncentiveAmount.ToString() + "%";
                        txtIncentiveDetails.Text = activeIncentive.IncentiveInfo;
                    }
                    else
                    {
                        lblCurrentDiscount.Text = "None";
                        txtIncentiveDetails.Text = "No active incentives available.";
                    }
                }
                else
                {
                    lblActiveIncentives.Text = "0";
                    lblCurrentDiscount.Text = "None";
                    txtIncentiveDetails.Text = "No incentives available for this business.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading incentives: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                NewBusiness editForm = new NewBusiness(business);
                editForm.ShowDialog();

                if (editForm.DialogResult == DialogResult.OK)
                {
                    BusinessManager businessManager = new BusinessManager();
                    business = businessManager.GetBusinessById(business.BusinessId);

                    BusinessDetails_Load(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening edit form: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}