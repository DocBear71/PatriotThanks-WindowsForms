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
    public partial class ViewAllIncentives : Form
    {
        private List<IncentiveDiscount> allIncentives;
        private readonly IncentiveManager _incentiveManager;

        public ViewAllIncentives()
        {
            InitializeComponent();
            _incentiveManager = new IncentiveManager();
        }

        private void ViewAllIncentives_Load(object sender, EventArgs e)
        {
            LoadAllIncentives();
        }

        private void LoadAllIncentives()
        {
            try
            {
                lvIncentives.Items.Clear();

                allIncentives = _incentiveManager.GetAllIncentives();

                if (lvIncentives.Columns.Count == 0)
                {
                    lvIncentives.Columns.Add("Business Name", 200);
                    lvIncentives.Columns.Add("Business ID", 100);
                    lvIncentives.Columns.Add("Type", 120);
                    lvIncentives.Columns.Add("Amount", 70);
                    lvIncentives.Columns.Add("Active", 70);
                    lvIncentives.Columns.Add("Details", 200);
                }

                foreach (IncentiveDiscountEntity incentive in allIncentives)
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

                lblCount.Text = $"Total Incentives: {allIncentives.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading incentives: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllIncentives();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}