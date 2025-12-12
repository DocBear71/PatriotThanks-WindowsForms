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
    public partial class IncentiveDetails : Form
    {
        private Business business;
        private LogicLayer.IncentiveDiscount incentive;

        public IncentiveDetails()
        {
            InitializeComponent();
        }

        public IncentiveDetails(Business business, LogicLayer.IncentiveDiscount incentive)
        {
            InitializeComponent();
            this.business = business;
            this.incentive = incentive;
        }

        private void IncentiveDetails_Load(object sender, EventArgs e)
        {
            if (business != null && incentive != null)
            {
                lblBusinessName.Text = business.BusinessName;
                lblBusinessId.Text = !string.IsNullOrEmpty(business.BusinessId)
                    ? business.BusinessId
                    : "N/A";

                lblType.Text = incentive.GetEffectiveTypeName();
                lblAmount.Text = incentive.IncentiveAmount.ToString() + "%";
                lblStatus.Text = incentive.IncentiveAvailable ? "Active" : "Inactive";
                txtDetails.Text = incentive.IncentiveInfo;
            }
            else
            {
                MessageBox.Show("Error: Missing business or incentive information.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}