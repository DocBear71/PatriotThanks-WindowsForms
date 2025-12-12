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
    public partial class ViewBusinessIncentives : Form
    {
        private Business selectedBusiness;
        private List<IncentiveDiscount> businessIncentives;
        private readonly IncentiveManager _incentiveManager;

        private IncentiveManager IncentiveManager
        {
            get
            {
                if (_incentiveManager == null)
                {
                    return new IncentiveManager();
                }
                return _incentiveManager;
            }
        }


        public ViewBusinessIncentives()
        {
            InitializeComponent();
            _incentiveManager = new IncentiveManager();
        }

        public ViewBusinessIncentives(Business business)
        {
            InitializeComponent();
            selectedBusiness = business;
            _incentiveManager = new IncentiveManager();
        }

        private void ViewBusinessIncentives_Load(object sender, EventArgs e)
        {
            if (selectedBusiness != null)
            {
                lblBusinessName.Text = selectedBusiness.BusinessName;
                lblBusinessId.Text = !string.IsNullOrEmpty(selectedBusiness.BusinessId)
                    ? selectedBusiness.BusinessId
                    : "N/A";
                lblAddress.Text = selectedBusiness.BusinessAddress1;
                lblPhone.Text = selectedBusiness.PhoneNumber;

                LoadBusinessIncentives(selectedBusiness);
            }
            else
            {
                MessageBox.Show("No business selected. Please select a business first.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void LoadBusinessIncentives(Business selectedBusiness)
        {
            try
            {
                businessIncentives = IncentiveManager.GetIncentivesForBusinessFlexible(selectedBusiness);

                if (lvIncentives.Columns.Count == 0)
                {
                    lvIncentives.View = View.Details;
                    lvIncentives.FullRowSelect = true;
                    lvIncentives.Columns.Add("Type", 150);
                    lvIncentives.Columns.Add("Amount", 80);
                    lvIncentives.Columns.Add("Active", 80);
                    lvIncentives.Columns.Add("Details", 250);
                }

                lvIncentives.Items.Clear();

                foreach (IncentiveDiscount incentive in businessIncentives)
                {
                    ListViewItem item = new ListViewItem(incentive.GetEffectiveTypeName());
                    item.SubItems.Add(incentive.IncentiveAmount.ToString() + "%");
                    item.SubItems.Add(incentive.IncentiveAvailable ? "Yes" : "No");
                    item.SubItems.Add(incentive.IncentiveInfo);

                    item.Tag = incentive;

                    lvIncentives.Items.Add(item);
                }

                lblCount.Text = $"Total Incentives: {businessIncentives.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading incentives: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                AddIncentive addForm = new AddIncentive(selectedBusiness);
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadBusinessIncentives(selectedBusiness); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding incentive: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateIncentive_Click(object sender, EventArgs e)
        {
            if (lvIncentives.SelectedItems.Count > 0)
            {
                try
                {
                    IncentiveDiscount selectedIncentive = (IncentiveDiscount)lvIncentives.SelectedItems[0].Tag;

                    UpdateIncentive updateForm = new UpdateIncentive(selectedBusiness);

                    if (updateForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadBusinessIncentives(selectedBusiness); 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error updating incentive: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select an incentive to update.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lvIncentives_DoubleClick(object sender, EventArgs e)
        {
            if (lvIncentives.SelectedItems.Count > 0)
            {
                try
                {
                    IncentiveDiscount selectedIncentive = (IncentiveDiscount)lvIncentives.SelectedItems[0].Tag;

                    IncentiveDetails detailsForm = new IncentiveDetails(selectedBusiness, selectedIncentive);
                    detailsForm.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error displaying incentive details: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}