using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DataDomain;
using LogicLayer;

namespace PresentationLayer
{
    public partial class SelectIncentiveToDelete : Form
    {
        private Business _business;
        private List<IncentiveDiscount> _incentives;
        public IncentiveDiscount SelectedIncentive { get; private set; }

        public SelectIncentiveToDelete(Business business, List<IncentiveDiscount> incentives)
        {
            InitializeComponent();
            _business = business;
            _incentives = incentives;
        }

        private void SelectIncentiveToDelete_Load(object sender, EventArgs e)
        {
            lblBusinessName.Text = _business.BusinessName;
           
            foreach (var incentive in _incentives)
            {
                ListViewItem item = new ListViewItem(incentive.GetEffectiveTypeName());
                item.SubItems.Add(incentive.IncentiveAmount.ToString() + "%");
                item.SubItems.Add(incentive.IncentiveInfo);
                item.Tag = incentive;
                lvIncentives.Items.Add(item);
            }
        }

        private void lvIncentives_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvIncentives.SelectedItems.Count > 0)
            {
                btnDelete.Enabled = true;
                SelectedIncentive = (IncentiveDiscount)lvIncentives.SelectedItems[0].Tag;
            }
            else
            {
                btnDelete.Enabled = false;
                SelectedIncentive = null;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (SelectedIncentive != null)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}