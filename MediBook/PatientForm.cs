using System;
using System.Data;
using System.Windows.Forms;

namespace MediBook
{
    public partial class PatientForm : Form
    {
        private int patientId;

        public PatientForm()
        {
            InitializeComponent();
        }

        public PatientForm(string username) : this()
        {
            UserRepository repository = new UserRepository();

            patientId = repository.GetPatientId(username);

            lblWelcome.AutoEllipsis = true;
            lblWelcome.Text = "Welcome, " + username;

            LoadDoctors();
            LoadAppointments();

            cmbDoctor.SelectionChangeCommitted +=
                cmbDoctor_SelectionChangeCommitted;
        }

        private void LoadAppointments()
        {
            AppointmentRepository repository = new AppointmentRepository();

            dgvMyAppointments.AutoGenerateColumns = false;

            dgvMyAppointments.Columns[0].DataPropertyName = "AppointmentId";
            dgvMyAppointments.Columns[1].DataPropertyName = "FullName";
            dgvMyAppointments.Columns[2].DataPropertyName = "Specialty";
            dgvMyAppointments.Columns[3].DataPropertyName = "SlotDate";
            dgvMyAppointments.Columns[4].DataPropertyName = "SlotTime";
            dgvMyAppointments.Columns[5].DataPropertyName = "Status";

            dgvMyAppointments.DataSource =
                repository.GetMyAppointments(patientId);
        }

        private void cmbDoctor_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataRowView doctor = cmbDoctor.SelectedItem as DataRowView;

            if (doctor == null)
            {
                return;
            }

            lblSpecialty.Text = "Specialty: " + doctor["Specialty"];
            lblFee.Text = "Fee: Tk " + doctor["Fee"];

            int doctorId = Convert.ToInt32(doctor["DoctorId"]);

            SlotRepository repository = new SlotRepository();

            cmbAvailableSlots.DataSource = repository.GetAvailable(doctorId);
            cmbAvailableSlots.DisplayMember = "SlotDetails";
            cmbAvailableSlots.ValueMember = "SlotId";
            cmbAvailableSlots.SelectedIndex = -1;
        }
        private void LoadDoctors()
        {
            DoctorRepository repository = new DoctorRepository();

            cmbDoctor.DataSource = repository.GetAll();
            cmbDoctor.DisplayMember = "FullName";
            cmbDoctor.ValueMember = "DoctorId";
            cmbDoctor.SelectedIndex = -1;
        }
        private void btnProfile_Click(object sender, EventArgs e)
        {
            try
            {
                UserRepository repository = new UserRepository();

                DataRow row = repository.GetProfile(patientId);

                if (row == null)
                {
                    MessageBox.Show("Patient profile not found.");
                    return;
                }

                txtFullName.Text = row["FullName"].ToString();
                txtAge.Text = row["Age"].ToString();
                cmbGender.SelectedItem = row["Gender"].ToString();
                txtPhone.Text = row["Phone"].ToString();
                txtEmail.Text = row["Email"].ToString();

                pnlHome.Visible = false;
                pnlProfile.Visible = true;
                btnProfile.Enabled = false;
                txtFullName.Focus();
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

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            if (cmbDoctor.SelectedIndex == -1 ||
                cmbAvailableSlots.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a doctor and appointment slot.");
                return;
            }

            int slotId = Convert.ToInt32(cmbAvailableSlots.SelectedValue);

            try
            {
                AppointmentRepository repository = new AppointmentRepository();

                if (repository.Book(patientId, slotId))
                {
                    MessageBox.Show("Appointment booked successfully!");

                    LoadAppointments(); // NEW LINE
                }
                else
                {
                    MessageBox.Show("This appointment slot is no longer available.");
                }

                cmbDoctor_SelectionChangeCommitted(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancelAppointment_Click(object sender, EventArgs e)
        {
            if (dgvMyAppointments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an appointment.");
                return;
            }

            int appointmentId = Convert.ToInt32(
                dgvMyAppointments.SelectedRows[0].Cells[0].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to cancel this appointment?",
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                AppointmentRepository repository = new AppointmentRepository();

                if (repository.Cancel(appointmentId, patientId))
                {
                    MessageBox.Show("Appointment cancelled successfully!");

                    LoadAppointments();

                    cmbDoctor_SelectionChangeCommitted(sender, e);
                }
                else
                {
                    MessageBox.Show("This appointment cannot be cancelled.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAppointments();

            if (cmbDoctor.SelectedIndex != -1)
            {
                cmbDoctor_SelectionChangeCommitted(sender, e);
            }
        }

        private void btnSaveChanges_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            int age;

            if (name == "" || cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!int.TryParse(txtAge.Text, out age) ||
                age < 1 || age > 120)
            {
                MessageBox.Show("Enter a valid age.");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                phone, @"^01[0-9]{9}$"))
            {
                MessageBox.Show("Enter a valid phone number.");
                return;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid email address.");
                return;
            }

            try
            {
                UserRepository repository = new UserRepository();

                repository.UpdateProfile(patientId, name, age,
                                         cmbGender.Text, phone, email);

                MessageBox.Show("Profile updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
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
