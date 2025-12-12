using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LogicLayer;
using DataDomain;
using System.Data;

namespace PresentationLayer
{
    public partial class ViewAllBusinesses : Form
    {
        private readonly BusinessManager _businessManager;
        private List<Business> _businesses;

        public ViewAllBusinesses()
        {
            InitializeComponent();
            _businessManager = new BusinessManager();
            LoadAllBusinesses();
        }

        private void LoadAllBusinesses()
        {
            try
            {
                _businesses = _businessManager.GetAllBusinesses();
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

            if (_businesses == null || _businesses.Count == 0)
            {
                MessageBox.Show("No businesses found in the system.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (Business business in _businesses)
            {
                lstBusinesses.Items.Add($"{business.BusinessName} - {business.BusinessCity}, {business.BusinessState}");
            }
        }

        private void lstBusinesses_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBusinesses.SelectedIndex != -1)
            {
                DisplayBusinessDetails(_businesses[lstBusinesses.SelectedIndex]);
            }
        }

        private void DisplayBusinessDetails(Business business)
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}