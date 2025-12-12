using System.Reflection;
using System.Resources;
using LogicLayer;
using DataDomain;
using System.Security.Cryptography;

namespace PresentationLayer
{
    public partial class frmMain : Form
    {
        private ResourceManager _rm = new ResourceManager(
            "PresentationLayer.ImageResources", Assembly.GetExecutingAssembly());
        private Button btnExit;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            picMain1.Image = (Image)_rm.GetObject("flag3");
            picMain2.Image = (Image)_rm.GetObject("flag3");
            picMain1.SizeMode = PictureBoxSizeMode.Zoom;
            picMain2.SizeMode = PictureBoxSizeMode.Zoom;
            lblStatusMessage.Text = "Please select Registration if you are a new user, otherwise, login.";

        }


        private void btnRegister_Click(object sender, EventArgs e)
        {
            userRegistration registrationForm = new userRegistration();
            registrationForm.Owner = this;
            registrationForm.ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Owner = this;
            loginForm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the application?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            {
                var aboutForm = new frmAbout();

                aboutForm.ShowDialog();
            }
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var patriotHelpForm = new frmHelp();

            patriotHelpForm.ShowDialog();
        }
    }
}
