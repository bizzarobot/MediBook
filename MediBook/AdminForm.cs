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
            this.Load += LoadDashboard;
            txtAppointmentSearch.TextChanged += FilterAppointments;
            cmbStatusFilter.SelectedIndexChanged += FilterAppointments;

            dgvDoctors.CellClick += dgvDoctors_CellClick;
            dgvSlots.CellClick += dgvSlots_CellClick;
            txtDoctorSearch.TextChanged += txtDoctorSearch_TextChanged;

            cmbSlotTime.Items.Clear();

            cmbSlotTime.Items.AddRange(new object[]
            {
        "09:00 AM",
        "10:00 AM",
        "11:00 AM",
        "12:00 PM",
        "01:00 PM",
        "02:00 PM",
        "03:00 PM",
        "04:00 PM",
        "05:00 PM"
            });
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
        private void LoadSlotDoctors()
        {
            DoctorRepository repository = new DoctorRepository();

            cmbSlotDoctor.DataSource = repository.GetAll();
            cmbSlotDoctor.DisplayMember = "FullName";
            cmbSlotDoctor.ValueMember = "DoctorId";
            cmbSlotDoctor.SelectedIndex = -1;
        }
        private void dgvSlots_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvSlots.Rows[e.RowIndex];
            DataRowView data = row.DataBoundItem as DataRowView;

            if (data == null)
            {
                return;
            }

            cmbSlotDoctor.SelectedValue = data["DoctorId"];

            dtpSlotDate.Value = Convert.ToDateTime(data["SlotDate"]);

            cmbSlotTime.SelectedItem = data["SlotTime"].ToString();
        }
        private void LoadSlots()
        {
            try
            {
                SlotRepository repository = new SlotRepository();

                dgvSlots.AutoGenerateColumns = false;

                dgvSlots.Columns[0].DataPropertyName = "SlotId";
                dgvSlots.Columns[1].DataPropertyName = "FullName";
                dgvSlots.Columns[2].DataPropertyName = "SlotDate";
                dgvSlots.Columns[3].DataPropertyName = "SlotTime";
                dgvSlots.Columns[4].DataPropertyName = "IsBooked";

                dgvSlots.DataSource = repository.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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
            LoadDashboard(sender, e);
        }

        private void LoadDashboard(object sender, EventArgs e)
        {
            try
            {
                DashboardRepository repository = new DashboardRepository();

                DataTable table = repository.GetCounts();
                DataRow row = table.Rows[0];

                lblDoctorCount.Text = row["DoctorCount"].ToString();
                lblPatientCount.Text = row["PatientCount"].ToString();
                lblAppointmentCount.Text = row["AppointmentCount"].ToString();
                lblFreeSlotCount.Text = row["FreeSlotCount"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            ShowSection(pnlDoctors, btnDoctors);
            LoadDoctors();
        }

        private void btnSlots_Click(object sender, EventArgs e)
        {
            ShowSection(pnlSlots, btnSlots);
            LoadSlotDoctors();
            LoadSlots();
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            ShowSection(pnlAppointments, btnAppointments);
            LoadAppointments();
        }

        private void FilterAppointments(object sender, EventArgs e)
        {
            DataTable table = dgvAppointments.DataSource as DataTable;

            if (table == null)
            {
                return;
            }

            string search = txtAppointmentSearch.Text.Trim()
                .Replace("'", "''");

            search = System.Text.RegularExpressions.Regex.Replace(
                search, @"[\[\]%*]", "[$0]");

            string filter =
                "(PatientName LIKE '%" + search + "%' OR " +
                "DoctorName LIKE '%" + search + "%')";

            string status = cmbStatusFilter.Text;

            if (status == AppointmentStatus.Booked.ToString() ||
                status == AppointmentStatus.Cancelled.ToString() ||
                status == AppointmentStatus.Completed.ToString())
            {
                filter += " AND Status = '" + status + "'";
            }

            table.DefaultView.RowFilter = filter;
        }
        private void LoadAppointments()
        {
            try
            {
                AppointmentRepository repository = new AppointmentRepository();

                dgvAppointments.AutoGenerateColumns = false;

                dgvAppointments.Columns[0].DataPropertyName = "AppointmentId";
                dgvAppointments.Columns[1].DataPropertyName = "PatientName";
                dgvAppointments.Columns[2].DataPropertyName = "DoctorName";
                dgvAppointments.Columns[3].DataPropertyName = "SlotDate";
                dgvAppointments.Columns[4].DataPropertyName = "SlotTime";
                dgvAppointments.Columns[5].DataPropertyName = "Status";

                dgvAppointments.DataSource = repository.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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

                Doctor doctor = new Doctor(0, name, phone, specialty, fee);

                repository.Add(doctor);
                LoadDoctors();

                Person person = doctor;

                MessageBox.Show(person.GetSummary() + " added successfully!");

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

                Doctor doctor = new Doctor(
     doctorId, name, phone, specialty, fee);

                repository.Update(doctor);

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
            if (cmbSlotDoctor.SelectedIndex == -1 ||
                cmbSlotTime.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a doctor and time.");
                return;
            }

            int doctorId = Convert.ToInt32(cmbSlotDoctor.SelectedValue);
            DateTime date = dtpSlotDate.Value.Date;
            string time = cmbSlotTime.Text;

            if (date < DateTime.Today)
            {
                MessageBox.Show("Please select a valid future or today's date.");
                return;
            }

            try
            {
                SlotRepository repository = new SlotRepository();

                Slot slot = new Slot(0, doctorId, date, time);

                repository.Add(slot);

                LoadSlots();

                MessageBox.Show("Slot added successfully!");

                btnClearSlot_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdateSlot_Click(object sender, EventArgs e)
        {
            if (dgvSlots.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a slot.");
                return;
            }

            if (cmbSlotDoctor.SelectedIndex == -1 ||
                cmbSlotTime.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a doctor and time.");
                return;
            }

            int slotId = Convert.ToInt32(
                dgvSlots.SelectedRows[0].Cells[0].Value);

            int doctorId = Convert.ToInt32(cmbSlotDoctor.SelectedValue);
            DateTime date = dtpSlotDate.Value.Date;
            string time = cmbSlotTime.Text;

            if (date < DateTime.Today)
            {
                MessageBox.Show("Please select a valid date.");
                return;
            }

            try
            {
                SlotRepository repository = new SlotRepository();

                Slot slot = new Slot(slotId, doctorId, date, time);

                bool updated = repository.Update(slot);
               

                if (updated)
                {
                    LoadSlots();

                    MessageBox.Show("Slot updated successfully!");

                    btnClearSlot_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("This slot cannot be modified.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDeleteSlot_Click(object sender, EventArgs e)
        {
            if (dgvSlots.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a slot.");
                return;
            }

            int slotId = Convert.ToInt32(
                dgvSlots.SelectedRows[0].Cells[0].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this slot?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                SlotRepository repository = new SlotRepository();

                if (repository.Delete(slotId))
                {
                    LoadSlots();

                    btnClearSlot_Click(sender, e);

                    MessageBox.Show("Slot deleted successfully!");
                }
                else
                {
                    MessageBox.Show("This slot cannot be deleted.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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
