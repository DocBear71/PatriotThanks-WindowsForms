using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LogicLayer;
using DataDomain;
using System.Data;

namespace PresentationLayer
{
    public partial class SearchBusiness : Form
    {
        private readonly BusinessAdd _businessAdd;
        private List<Business> _businesses;
        private List<Business> _filteredBusinesses;

        public bool IsForUpdate { get; set; } = false;
        public Business SelectedBusiness { get; private set; }

        public SearchBusiness()
        {
            InitializeComponent();
            _businessAdd = new BusinessAdd();
            LoadAllBusinesses();
        }

        public SearchBusiness(bool isForSelection) : this()
        {
            IsForUpdate = isForSelection;

            btnSelect.Visible = isForSelection;
            this.Text = isForSelection ? "Select a Business" : "Search Business";
        }

        private void LoadAllBusinesses()
        {
            try
            {
                _businesses = _businessAdd.RestoreBusiness();
                _filteredBusinesses = new List<Business>(_businesses);
                DisplayBusinesses();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading businesses: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayBusinesses()
        {
            lstBusinesses.Items.Clear();

            if (_filteredBusinesses == null || _filteredBusinesses.Count == 0)
            {
                MessageBox.Show("No businesses found matching your search criteria.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (Business business in _filteredBusinesses)
            {
                lstBusinesses.Items.Add($"{business.BusinessName} - {business.BusinessCity}, {business.BusinessState}");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        private void ApplySearchFilter()
        {
            string searchText = txtSearch.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                _filteredBusinesses = new List<Business>(_businesses);
            }
            else
            {
                _filteredBusinesses = _businesses.Where(b =>
                    b.BusinessName.ToLower().Contains(searchText) ||
                    b.BusinessCity.ToLower().Contains(searchText) ||
                    b.BusinessState.ToLower().Contains(searchText) ||
                    b.BusinessZip.ToLower().Contains(searchText) ||
                    b.PhoneNumber.ToLower().Contains(searchText)
                ).ToList();
            }

            DisplayBusinesses();
        }

        private void lstBusinesses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBusinesses.SelectedIndex != -1)
            {
                Business selectedBusiness = _filteredBusinesses[lstBusinesses.SelectedIndex];
                UpdateDetailsPanelWithBusinessInfo(selectedBusiness);
            }
        }

        private void UpdateDetailsPanelWithBusinessInfo(Business business)
        {
            lblBusinessName.Text = business.BusinessName;
            lblAddress.Text = business.BusinessAddress1;
            if (!string.IsNullOrEmpty(business.BusinessAddress2))
                lblAddress.Text += ", " + business.BusinessAddress2;
            lblCityStateZip.Text = $"{business.BusinessCity}, {business.BusinessState} {business.BusinessZip}";
            lblType.Text = $"Type: {business.Type.ToString().Replace("_", " ")}";
            lblPhone.Text = $"Phone: {business.PhoneNumber}";
            lblDateAdded.Text = $"Added: {business.BusinessDateAdded:MM/dd/yyyy}";
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (lstBusinesses.SelectedIndex != -1)
            {
                SelectedBusiness = _filteredBusinesses[lstBusinesses.SelectedIndex];

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Please select a business from the list.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void lstBusinesses_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lstBusinesses.SelectedIndex != -1)
            {
                SelectedBusiness = _filteredBusinesses[lstBusinesses.SelectedIndex];

                if (IsForUpdate)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    var BusinessDetails = new BusinessDetails(SelectedBusiness);
                    BusinessDetails.ShowDialog();
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}