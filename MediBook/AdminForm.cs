using System;
using System.Windows.Forms;

namespace MediBook
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void ShowSection(Panel section, Button activeButton)
        {
            pnlDashboard.Visible = false;
            pnlDoctors.Visible = false;
            pnlSlots.Visible = false;
            pnlAppointments.Visible = false;
            section.Visible = true;
            section.BringToFront();

            btnDashboard.BackColor = pnlSidebar.BackColor;
            btnDoctors.BackColor = pnlSidebar.BackColor;
            btnSlots.BackColor = pnlSidebar.BackColor;
            btnAppointments.BackColor = pnlSidebar.BackColor;
            activeButton.BackColor = System.Drawing.Color.FromArgb(13, 148, 136);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowSection(pnlDashboard, btnDashboard);
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            ShowSection(pnlDoctors, btnDoctors);
        }

        private void btnSlots_Click(object sender, EventArgs e)
        {
            ShowSection(pnlSlots, btnSlots);
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            ShowSection(pnlAppointments, btnAppointments);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddDoctor_Click(object sender, EventArgs e)
        {
            // TODO: Add
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnUpdateDoctor_Click(object sender, EventArgs e)
        {
            // TODO: Update
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnDeleteDoctor_Click(object sender, EventArgs e)
        {
            // TODO: Delete
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnClearDoctor_Click(object sender, EventArgs e)
        {
            txtDoctorName.Clear();
            txtSpecialty.Clear();
            txtDoctorPhone.Clear();
            txtFee.Clear();
            dgvDoctors.ClearSelection();
            txtDoctorName.Focus();
        }

        private void btnAddSlot_Click(object sender, EventArgs e)
        {
            // TODO: Add
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnUpdateSlot_Click(object sender, EventArgs e)
        {
            // TODO: Update
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnDeleteSlot_Click(object sender, EventArgs e)
        {
            // TODO: Delete
            MessageBox.Show("This action needs database logic. No changes were made.", "MediBook");
        }

        private void btnClearSlot_Click(object sender, EventArgs e)
        {
            cmbSlotDoctor.SelectedIndex = -1;
            dtpSlotDate.Value = DateTime.Today;
            cmbSlotTime.SelectedIndex = -1;
            dgvSlots.ClearSelection();
            cmbSlotDoctor.Focus();
        }
    }
}
