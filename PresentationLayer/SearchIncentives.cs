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
    public partial class SearchIncentives : Form
    {
        private List<IncentiveDiscount> allIncentives;
        private List<IncentiveDiscount> filteredIncentives;
        private readonly IncentiveManager _incentiveManager;

        public IncentiveDiscount SelectedIncentive { get; private set; }

        public enum ActionMode { View, Add, Update, Delete }
        public ActionMode CurrentMode { get; private set; } = ActionMode.View;

        public SearchIncentives()
        {
            InitializeComponent();
            _incentiveManager = new IncentiveManager();
        }

        public SearchIncentives(Business business) : this()
        {
            txtBusinessName.Text = business.BusinessName;
            txtBusinessName.Enabled = false;
            this.Text = $"Incentives for {business.BusinessName}";
        }

        public SearchIncentives(ActionMode mode) : this()
        {
            CurrentMode = mode;
            UpdateUIForMode(mode);
        }

        private void UpdateUIForMode(ActionMode mode)
        {
            switch (mode)
            {
                case ActionMode.Add:
                    lblTitle.Text = "Add New Incentive";
                    this.Text = "Add New Incentive";
                    break;
                case ActionMode.Update:
                    lblTitle.Text = "Update Incentive";
                    this.Text = "Select Incentive to Update";
                    break;
                case ActionMode.Delete:
                    lblTitle.Text = "Delete Incentive";
                    this.Text = "Select Incentive to Delete";
                    break;
                default:
                    lblTitle.Text = "Search Incentives";
                    this.Text = "Search Incentives";
                    break;
            }
        }

        private void SearchIncentives_Load(object sender, EventArgs e)
        {
            allIncentives = _incentiveManager.GetAllIncentives();

            ConfigureListView();

            LoadFilterOptions();

            if (!string.IsNullOrEmpty(txtBusinessName.Text))
            {
                ApplyFilters();
            }
        }

        private void ConfigureListView()
        {
            lvIncentives.View = View.Details;
            lvIncentives.FullRowSelect = true;

            if (lvIncentives.Columns.Count == 0)
            {
                lvIncentives.Columns.Add("Business Name", 200);
                lvIncentives.Columns.Add("Business ID", 100);
                lvIncentives.Columns.Add("Type", 120);
                lvIncentives.Columns.Add("Amount", 70);
                lvIncentives.Columns.Add("Active", 70);
                lvIncentives.Columns.Add("Details", 200);
            }
        }

        private void LoadFilterOptions()
        {
            cboType.Items.Clear();
            cboType.Items.Add("All Types");

            HashSet<string> uniqueTypes = new HashSet<string>();

            foreach (IncentiveDiscountEntity incentive in allIncentives)
            {
                string typeName = incentive.GetEffectiveTypeName();
                if (!uniqueTypes.Contains(typeName))
                {
                    uniqueTypes.Add(typeName);
                    cboType.Items.Add(typeName);
                }
            }

            cboType.SelectedIndex = 0;

            cboStatus.Items.Clear();
            cboStatus.Items.Add("All");
            cboStatus.Items.Add("Active");
            cboStatus.Items.Add("Inactive");
            cboStatus.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            try
            {
                string businessNameFilter = txtBusinessName.Text.Trim().ToLower();
                string typeFilter = cboType.SelectedItem.ToString();
                string statusFilter = cboStatus.SelectedItem.ToString();

                filteredIncentives = allIncentives.Where(i =>
                    (string.IsNullOrEmpty(businessNameFilter) ||
                     i.BusinessName.ToLower().Contains(businessNameFilter)) &&
                    (typeFilter == "All Types" || i.GetEffectiveTypeName() == typeFilter) &&
                    (statusFilter == "All" ||
                     (statusFilter == "Active" && i.IncentiveAvailable) ||
                     (statusFilter == "Inactive" && !i.IncentiveAvailable))
                ).ToList();

                DisplayFilteredIncentives();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying filters: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayFilteredIncentives()
        {
            lvIncentives.Items.Clear();

            foreach (IncentiveDiscountEntity incentive in filteredIncentives)
            {
                ListViewItem item = new ListViewItem(incentive.BusinessName);
                item.SubItems.Add(incentive.BusinessId ?? "N/A");
                item.SubItems.Add(incentive.GetEffectiveTypeName());
                item.SubItems.Add(incentive.IncentiveAmount.ToString() + "%");
                item.SubItems.Add(incentive.IncentiveAvailable ? "Yes" : "No");
                item.SubItems.Add(incentive.IncentiveInfo);

                item.Tag = incentive;

                lvIncentives.Items.Add(item);
            }

            lblResults.Text = $"Results: {filteredIncentives.Count}";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBusinessName.Text = string.Empty;
            cboType.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;

            filteredIncentives = allIncentives;
            DisplayFilteredIncentives();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void lvIncentives_DoubleClick(object sender, EventArgs e)
        {
            if (lvIncentives.SelectedItems.Count > 0)
            {
                IncentiveDiscount selectedIncentive = (IncentiveDiscount)lvIncentives.SelectedItems[0].Tag;

                var businessMgr = new BusinessManager();
                Business business = businessMgr.GetBusinessById(selectedIncentive.BusinessId);
                if (business == null && !string.IsNullOrEmpty(selectedIncentive.BusinessName))
                {
                    business = businessMgr.GetBusiness(selectedIncentive.BusinessName);
                }

                if (business != null)
                {
                    IncentiveDetails detailsForm = new IncentiveDetails(business, selectedIncentive);
                    detailsForm.ShowDialog(this);
                }
                else
                {
                    MessageBox.Show("Could not find the business associated with this incentive.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lvIncentives_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool hasSelection = lvIncentives.SelectedItems.Count > 0;

            btnUpdateIncentive.Enabled = hasSelection;
            btnDeleteIncentive.Enabled = hasSelection;

            if (hasSelection)
            {
                SelectedIncentive = (IncentiveDiscount)lvIncentives.SelectedItems[0].Tag;
            }
            else
            {
                SelectedIncentive = null;
            }
        }

        private void btnAddIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                Business selectedBusiness = null;

                if (SelectedIncentive != null)
                {
                    var businessMgr = new BusinessManager();
                    selectedBusiness = businessMgr.GetBusinessById(SelectedIncentive.BusinessId);
                }

                if (selectedBusiness == null)
                {
                    using (var searchForm = new SearchBusiness(true))
                    {
                        if (searchForm.ShowDialog() == DialogResult.OK && searchForm.SelectedBusiness != null)
                        {
                            selectedBusiness = searchForm.SelectedBusiness;
                        }
                        else
                        {
                            return;
                        }
                    }
                }

                using (var addForm = new AddIncentive(selectedBusiness))
                {
                    if (addForm.ShowDialog(this) == DialogResult.OK)
                    {
                        allIncentives = _incentiveManager.GetAllIncentives();
                        ApplyFilters();
                        MessageBox.Show("Incentive added successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding incentive: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedIncentive == null)
                {
                    MessageBox.Show("Please select an incentive to update.", "Selection Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var businessMgr = new BusinessManager();
                Business business = businessMgr.GetBusinessById(SelectedIncentive.BusinessId);

                if (business == null)
                {
                    MessageBox.Show("Could not find the business associated with this incentive.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var updateForm = new UpdateIncentive(business))
                {
                    updateForm.PreSelectedIncentive = SelectedIncentive;

                    if (updateForm.ShowDialog(this) == DialogResult.OK)
                    {
                        // Refresh the incentives list
                        allIncentives = _incentiveManager.GetAllIncentives();
                        ApplyFilters();
                        MessageBox.Show("Incentive updated successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating incentive: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteIncentive_Click(object sender, EventArgs e)
        {
            try
            {
                if (SelectedIncentive == null)
                {
                    MessageBox.Show("Please select an incentive to delete.", "Selection Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirmResult = MessageBox.Show(
                    $"Are you sure you want to delete the {SelectedIncentive.GetEffectiveTypeName()} incentive for {SelectedIncentive.BusinessName}?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    bool deleted = _incentiveManager.DeleteIncentive(
                        SelectedIncentive.BusinessId,
                        SelectedIncentive.GetTypeForStorage());

                    if (deleted)
                    {
                        allIncentives = _incentiveManager.GetAllIncentives();
                        ApplyFilters();
                        MessageBox.Show("Incentive deleted successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete the incentive.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting incentive: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}