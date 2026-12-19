using System;
using System.Windows.Forms;

namespace MediBook
{
    public partial class PatientForm : Form
    {
        public PatientForm()
        {
            InitializeComponent();
        }

        public PatientForm(string username) : this()
        {
            lblWelcome.AutoEllipsis = true;
            lblWelcome.Text = "Welcome, " + username;
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            pnlHome.Visible = false;
            pnlProfile.Visible = true;
            btnProfile.Enabled = false;
            txtFullName.Focus();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            // TODO: Book appointment
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnCancelAppointment_Click(object sender, EventArgs e)
        {
            // TODO: Cancel appointment
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Refresh
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            // TODO: Save changes
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            pnlProfile.Visible = false;
            pnlHome.Visible = true;
            btnProfile.Enabled = true;
            cmbDoctor.Focus();
        }
    }
}
