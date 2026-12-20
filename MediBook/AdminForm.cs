using System;
using System.Data;
using System.Windows.Forms;

namespace MediBook
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            dgvDoctors.CellClick += dgvDoctors_CellClick;
            txtDoctorSearch.TextChanged += txtDoctorSearch_TextChanged;
        }
        private void dgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvDoctors.Rows[e.RowIndex];

            txtDoctorName.Text = Convert.ToString(row.Cells[1].Value);
            txtSpecialty.Text = Convert.ToString(row.Cells[2].Value);
            txtDoctorPhone.Text = Convert.ToString(row.Cells[3].Value);
            txtFee.Text = Convert.ToString(row.Cells[4].Value);
        }
        private void txtDoctorSearch_TextChanged(object sender, EventArgs e)
        {
            DataTable table = dgvDoctors.DataSource as DataTable;

            if (table == null)
            {
                return;
            }

            string search = txtDoctorSearch.Text.Trim()
                .Replace("[", "[[]")
                .Replace("'", "''")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            table.DefaultView.RowFilter =
                "FullName LIKE '%" + search + "%' OR " +
                "Specialty LIKE '%" + search + "%' OR " +
                "Phone LIKE '%" + search + "%'";

            dgvDoctors.ClearSelection();
        }
        private void LoadDoctors()
        {
            try
            {
                DoctorRepository repository = new DoctorRepository();

                dgvDoctors.AutoGenerateColumns = false;

                dgvDoctors.Columns[0].DataPropertyName = "DoctorId";
                dgvDoctors.Columns[1].DataPropertyName = "FullName";
                dgvDoctors.Columns[2].DataPropertyName = "Specialty";
                dgvDoctors.Columns[3].DataPropertyName = "Phone";
                dgvDoctors.Columns[4].DataPropertyName = "Fee";

                dgvDoctors.DataSource = repository.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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
            LoadDoctors();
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
            string name = txtDoctorName.Text.Trim();
            string specialty = txtSpecialty.Text.Trim();
            string phone = txtDoctorPhone.Text.Trim();
            decimal fee;

            if (name == "" || specialty == "" || phone == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (phone.Length != 11 ||
                !phone.StartsWith("01") ||
                !System.Text.RegularExpressions.Regex.IsMatch(phone, @"^[0-9]+$"))
            {
                MessageBox.Show("Enter a valid 11-digit phone number.");
                return;
            }

            if (!decimal.TryParse(txtFee.Text, out fee) ||
                fee < 0 || fee > 99999999.99m)
            {
                MessageBox.Show("Enter a valid consultation fee.");
                return;
            }

            try
            {
                DoctorRepository repository = new DoctorRepository();

                repository.Add(name, specialty, phone, fee);

                LoadDoctors();

                MessageBox.Show("Doctor added successfully!");

                txtDoctorName.Clear();
                txtSpecialty.Clear();
                txtDoctorPhone.Clear();
                txtFee.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdateDoctor_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a doctor.");
                return;
            }

            int doctorId = Convert.ToInt32(
                dgvDoctors.SelectedRows[0].Cells[0].Value);

            string name = txtDoctorName.Text.Trim();
            string specialty = txtSpecialty.Text.Trim();
            string phone = txtDoctorPhone.Text.Trim();
            decimal fee;

            if (name == "" || specialty == "" || phone == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (phone.Length != 11 ||
                !phone.StartsWith("01") ||
                !System.Text.RegularExpressions.Regex.IsMatch(phone, @"^[0-9]+$"))
            {
                MessageBox.Show("Enter a valid 11-digit phone number.");
                return;
            }

            if (!decimal.TryParse(txtFee.Text, out fee) ||
                fee < 0 || fee > 99999999.99m)
            {
                MessageBox.Show("Enter a valid consultation fee.");
                return;
            }

            try
            {
                DoctorRepository repository = new DoctorRepository();

                repository.Update(doctorId, name, specialty, phone, fee);

                LoadDoctors();

                MessageBox.Show("Doctor updated successfully!");

                btnClearDoctor_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteDoctor_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a doctor.");
                return;
            }

            int doctorId = Convert.ToInt32(
                dgvDoctors.SelectedRows[0].Cells[0].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this doctor?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                DoctorRepository repository = new DoctorRepository();

                repository.Delete(doctorId);

                LoadDoctors();

                btnClearDoctor_Click(sender, e);

                MessageBox.Show("Doctor deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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
