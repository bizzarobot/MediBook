namespace MediBook
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnDoctors = new System.Windows.Forms.Button();
            this.btnSlots = new System.Windows.Forms.Button();
            this.btnAppointments = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.lblDashboardHeading = new System.Windows.Forms.Label();
            this.lblOverview = new System.Windows.Forms.Label();
            this.pnlDoctorCard = new System.Windows.Forms.Panel();
            this.lblDoctorTitle = new System.Windows.Forms.Label();
            this.lblDoctorCount = new System.Windows.Forms.Label();
            this.pnlPatientCard = new System.Windows.Forms.Panel();
            this.lblPatientTitle = new System.Windows.Forms.Label();
            this.lblPatientCount = new System.Windows.Forms.Label();
            this.pnlAppointmentCard = new System.Windows.Forms.Panel();
            this.lblAppointmentTitle = new System.Windows.Forms.Label();
            this.lblAppointmentCount = new System.Windows.Forms.Label();
            this.pnlFreeSlotCard = new System.Windows.Forms.Panel();
            this.lblFreeSlotTitle = new System.Windows.Forms.Label();
            this.lblFreeSlotCount = new System.Windows.Forms.Label();
            this.lblDataNote = new System.Windows.Forms.Label();
            this.pnlDoctors = new System.Windows.Forms.Panel();
            this.lblDoctorsHeading = new System.Windows.Forms.Label();
            this.lblDoctorSearchCaption = new System.Windows.Forms.Label();
            this.txtDoctorSearch = new System.Windows.Forms.TextBox();
            this.dgvDoctors = new System.Windows.Forms.DataGridView();
            this.colDoctorsDoctorId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoctorsFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoctorsSpecialty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoctorsPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoctorsFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDoctorNameCaption = new System.Windows.Forms.Label();
            this.txtDoctorName = new System.Windows.Forms.TextBox();
            this.lblSpecialtyCaption = new System.Windows.Forms.Label();
            this.txtSpecialty = new System.Windows.Forms.TextBox();
            this.lblDoctorPhoneCaption = new System.Windows.Forms.Label();
            this.txtDoctorPhone = new System.Windows.Forms.TextBox();
            this.lblFeeCaption = new System.Windows.Forms.Label();
            this.txtFee = new System.Windows.Forms.TextBox();
            this.btnAddDoctor = new System.Windows.Forms.Button();
            this.btnUpdateDoctor = new System.Windows.Forms.Button();
            this.btnDeleteDoctor = new System.Windows.Forms.Button();
            this.btnClearDoctor = new System.Windows.Forms.Button();
            this.pnlSlots = new System.Windows.Forms.Panel();
            this.lblSlotsHeading = new System.Windows.Forms.Label();
            this.lblSlotDoctorCaption = new System.Windows.Forms.Label();
            this.cmbSlotDoctor = new System.Windows.Forms.ComboBox();
            this.lblSlotDateCaption = new System.Windows.Forms.Label();
            this.dtpSlotDate = new System.Windows.Forms.DateTimePicker();
            this.lblSlotTimeCaption = new System.Windows.Forms.Label();
            this.cmbSlotTime = new System.Windows.Forms.ComboBox();
            this.dgvSlots = new System.Windows.Forms.DataGridView();
            this.colSlotsSlotId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSlotsDoctor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSlotsSlotDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSlotsSlotTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSlotsIsBooked = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAddSlot = new System.Windows.Forms.Button();
            this.btnUpdateSlot = new System.Windows.Forms.Button();
            this.btnDeleteSlot = new System.Windows.Forms.Button();
            this.btnClearSlot = new System.Windows.Forms.Button();
            this.pnlAppointments = new System.Windows.Forms.Panel();
            this.lblAppointmentsHeading = new System.Windows.Forms.Label();
            this.lblAppointmentSearchCaption = new System.Windows.Forms.Label();
            this.txtAppointmentSearch = new System.Windows.Forms.TextBox();
            this.lblStatusFilterCaption = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.colAppointmentsAppointmentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppointmentsPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppointmentsDoctor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppointmentsSlotDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppointmentsSlotTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAppointmentsStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlSidebar.SuspendLayout();
            this.pnlDashboard.SuspendLayout();
            this.pnlDoctorCard.SuspendLayout();
            this.pnlPatientCard.SuspendLayout();
            this.pnlAppointmentCard.SuspendLayout();
            this.pnlFreeSlotCard.SuspendLayout();
            this.pnlDoctors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).BeginInit();
            this.pnlSlots.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSlots)).BeginInit();
            this.pnlAppointments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnDoctors);
            this.pnlSidebar.Controls.Add(this.btnSlots);
            this.pnlSidebar.Controls.Add(this.btnAppointments);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(180, 640);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblBrand.Location = new System.Drawing.Point(18, 15);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(160, 51);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "MediBook";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDashboard.Location = new System.Drawing.Point(0, 94);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(180, 53);
            this.btnDashboard.TabIndex = 1;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnDoctors
            // 
            this.btnDoctors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnDoctors.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoctors.FlatAppearance.BorderSize = 0;
            this.btnDoctors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoctors.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnDoctors.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDoctors.Location = new System.Drawing.Point(0, 147);
            this.btnDoctors.Name = "btnDoctors";
            this.btnDoctors.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnDoctors.Size = new System.Drawing.Size(180, 53);
            this.btnDoctors.TabIndex = 2;
            this.btnDoctors.Text = "Doctors";
            this.btnDoctors.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoctors.UseVisualStyleBackColor = false;
            this.btnDoctors.Click += new System.EventHandler(this.btnDoctors_Click);
            // 
            // btnSlots
            // 
            this.btnSlots.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnSlots.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSlots.FlatAppearance.BorderSize = 0;
            this.btnSlots.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSlots.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnSlots.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSlots.Location = new System.Drawing.Point(0, 200);
            this.btnSlots.Name = "btnSlots";
            this.btnSlots.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnSlots.Size = new System.Drawing.Size(180, 53);
            this.btnSlots.TabIndex = 3;
            this.btnSlots.Text = "Slots";
            this.btnSlots.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSlots.UseVisualStyleBackColor = false;
            this.btnSlots.Click += new System.EventHandler(this.btnSlots_Click);
            // 
            // btnAppointments
            // 
            this.btnAppointments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnAppointments.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAppointments.FlatAppearance.BorderSize = 0;
            this.btnAppointments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAppointments.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnAppointments.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAppointments.Location = new System.Drawing.Point(0, 253);
            this.btnAppointments.Name = "btnAppointments";
            this.btnAppointments.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnAppointments.Size = new System.Drawing.Size(180, 53);
            this.btnAppointments.TabIndex = 4;
            this.btnAppointments.Text = "Appointments";
            this.btnAppointments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAppointments.UseVisualStyleBackColor = false;
            this.btnAppointments.Click += new System.EventHandler(this.btnAppointments_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnLogout.Location = new System.Drawing.Point(0, 565);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(180, 54);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Log out";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlDashboard.Controls.Add(this.lblDashboardHeading);
            this.pnlDashboard.Controls.Add(this.lblOverview);
            this.pnlDashboard.Controls.Add(this.pnlDoctorCard);
            this.pnlDashboard.Controls.Add(this.pnlPatientCard);
            this.pnlDashboard.Controls.Add(this.pnlAppointmentCard);
            this.pnlDashboard.Controls.Add(this.pnlFreeSlotCard);
            this.pnlDashboard.Controls.Add(this.lblDataNote);
            this.pnlDashboard.Location = new System.Drawing.Point(180, 0);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(820, 640);
            this.pnlDashboard.TabIndex = 1;
            // 
            // lblDashboardHeading
            // 
            this.lblDashboardHeading.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblDashboardHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblDashboardHeading.Location = new System.Drawing.Point(26, 15);
            this.lblDashboardHeading.Name = "lblDashboardHeading";
            this.lblDashboardHeading.Size = new System.Drawing.Size(600, 51);
            this.lblDashboardHeading.TabIndex = 0;
            this.lblDashboardHeading.Text = "Dashboard";
            this.lblDashboardHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOverview
            // 
            this.lblOverview.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblOverview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblOverview.Location = new System.Drawing.Point(28, 72);
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Size = new System.Drawing.Size(690, 26);
            this.lblOverview.TabIndex = 1;
            this.lblOverview.Text = "Appointment and practice overview";
            this.lblOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDoctorCard
            // 
            this.pnlDoctorCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlDoctorCard.Controls.Add(this.lblDoctorTitle);
            this.pnlDoctorCard.Controls.Add(this.lblDoctorCount);
            this.pnlDoctorCard.Location = new System.Drawing.Point(28, 122);
            this.pnlDoctorCard.Name = "pnlDoctorCard";
            this.pnlDoctorCard.Size = new System.Drawing.Size(372, 176);
            this.pnlDoctorCard.TabIndex = 2;
            // 
            // lblDoctorTitle
            // 
            this.lblDoctorTitle.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblDoctorTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDoctorTitle.Location = new System.Drawing.Point(22, 22);
            this.lblDoctorTitle.Name = "lblDoctorTitle";
            this.lblDoctorTitle.Size = new System.Drawing.Size(325, 36);
            this.lblDoctorTitle.TabIndex = 0;
            this.lblDoctorTitle.Text = "Total doctors";
            this.lblDoctorTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDoctorCount
            // 
            this.lblDoctorCount.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblDoctorCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.lblDoctorCount.Location = new System.Drawing.Point(22, 67);
            this.lblDoctorCount.Name = "lblDoctorCount";
            this.lblDoctorCount.Size = new System.Drawing.Size(325, 76);
            this.lblDoctorCount.TabIndex = 1;
            this.lblDoctorCount.Text = "—";
            this.lblDoctorCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlPatientCard
            // 
            this.pnlPatientCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlPatientCard.Controls.Add(this.lblPatientTitle);
            this.pnlPatientCard.Controls.Add(this.lblPatientCount);
            this.pnlPatientCard.Location = new System.Drawing.Point(420, 122);
            this.pnlPatientCard.Name = "pnlPatientCard";
            this.pnlPatientCard.Size = new System.Drawing.Size(372, 176);
            this.pnlPatientCard.TabIndex = 3;
            // 
            // lblPatientTitle
            // 
            this.lblPatientTitle.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblPatientTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPatientTitle.Location = new System.Drawing.Point(22, 22);
            this.lblPatientTitle.Name = "lblPatientTitle";
            this.lblPatientTitle.Size = new System.Drawing.Size(325, 36);
            this.lblPatientTitle.TabIndex = 0;
            this.lblPatientTitle.Text = "Total patients";
            this.lblPatientTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPatientCount
            // 
            this.lblPatientCount.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblPatientCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.lblPatientCount.Location = new System.Drawing.Point(22, 67);
            this.lblPatientCount.Name = "lblPatientCount";
            this.lblPatientCount.Size = new System.Drawing.Size(325, 76);
            this.lblPatientCount.TabIndex = 1;
            this.lblPatientCount.Text = "—";
            this.lblPatientCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlAppointmentCard
            // 
            this.pnlAppointmentCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlAppointmentCard.Controls.Add(this.lblAppointmentTitle);
            this.pnlAppointmentCard.Controls.Add(this.lblAppointmentCount);
            this.pnlAppointmentCard.Location = new System.Drawing.Point(28, 318);
            this.pnlAppointmentCard.Name = "pnlAppointmentCard";
            this.pnlAppointmentCard.Size = new System.Drawing.Size(372, 176);
            this.pnlAppointmentCard.TabIndex = 4;
            // 
            // lblAppointmentTitle
            // 
            this.lblAppointmentTitle.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblAppointmentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAppointmentTitle.Location = new System.Drawing.Point(22, 22);
            this.lblAppointmentTitle.Name = "lblAppointmentTitle";
            this.lblAppointmentTitle.Size = new System.Drawing.Size(325, 36);
            this.lblAppointmentTitle.TabIndex = 0;
            this.lblAppointmentTitle.Text = "Today\'s appointments";
            this.lblAppointmentTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAppointmentCount
            // 
            this.lblAppointmentCount.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblAppointmentCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.lblAppointmentCount.Location = new System.Drawing.Point(22, 67);
            this.lblAppointmentCount.Name = "lblAppointmentCount";
            this.lblAppointmentCount.Size = new System.Drawing.Size(325, 76);
            this.lblAppointmentCount.TabIndex = 1;
            this.lblAppointmentCount.Text = "—";
            this.lblAppointmentCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFreeSlotCard
            // 
            this.pnlFreeSlotCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlFreeSlotCard.Controls.Add(this.lblFreeSlotTitle);
            this.pnlFreeSlotCard.Controls.Add(this.lblFreeSlotCount);
            this.pnlFreeSlotCard.Location = new System.Drawing.Point(420, 318);
            this.pnlFreeSlotCard.Name = "pnlFreeSlotCard";
            this.pnlFreeSlotCard.Size = new System.Drawing.Size(372, 176);
            this.pnlFreeSlotCard.TabIndex = 5;
            // 
            // lblFreeSlotTitle
            // 
            this.lblFreeSlotTitle.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblFreeSlotTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblFreeSlotTitle.Location = new System.Drawing.Point(22, 22);
            this.lblFreeSlotTitle.Name = "lblFreeSlotTitle";
            this.lblFreeSlotTitle.Size = new System.Drawing.Size(325, 36);
            this.lblFreeSlotTitle.TabIndex = 0;
            this.lblFreeSlotTitle.Text = "Available slots";
            this.lblFreeSlotTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFreeSlotCount
            // 
            this.lblFreeSlotCount.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblFreeSlotCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.lblFreeSlotCount.Location = new System.Drawing.Point(22, 67);
            this.lblFreeSlotCount.Name = "lblFreeSlotCount";
            this.lblFreeSlotCount.Size = new System.Drawing.Size(325, 76);
            this.lblFreeSlotCount.TabIndex = 1;
            this.lblFreeSlotCount.Text = "—";
            this.lblFreeSlotCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDataNote
            // 
            this.lblDataNote.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDataNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDataNote.Location = new System.Drawing.Point(28, 534);
            this.lblDataNote.Name = "lblDataNote";
            this.lblDataNote.Size = new System.Drawing.Size(750, 26);
            this.lblDataNote.TabIndex = 6;
            this.lblDataNote.Text = "Counts will appear when the database is connected.";
            this.lblDataNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDoctors
            // 
            this.pnlDoctors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlDoctors.Controls.Add(this.lblDoctorsHeading);
            this.pnlDoctors.Controls.Add(this.lblDoctorSearchCaption);
            this.pnlDoctors.Controls.Add(this.txtDoctorSearch);
            this.pnlDoctors.Controls.Add(this.dgvDoctors);
            this.pnlDoctors.Controls.Add(this.lblDoctorNameCaption);
            this.pnlDoctors.Controls.Add(this.txtDoctorName);
            this.pnlDoctors.Controls.Add(this.lblSpecialtyCaption);
            this.pnlDoctors.Controls.Add(this.txtSpecialty);
            this.pnlDoctors.Controls.Add(this.lblDoctorPhoneCaption);
            this.pnlDoctors.Controls.Add(this.txtDoctorPhone);
            this.pnlDoctors.Controls.Add(this.lblFeeCaption);
            this.pnlDoctors.Controls.Add(this.txtFee);
            this.pnlDoctors.Controls.Add(this.btnAddDoctor);
            this.pnlDoctors.Controls.Add(this.btnUpdateDoctor);
            this.pnlDoctors.Controls.Add(this.btnDeleteDoctor);
            this.pnlDoctors.Controls.Add(this.btnClearDoctor);
            this.pnlDoctors.Location = new System.Drawing.Point(180, 0);
            this.pnlDoctors.Name = "pnlDoctors";
            this.pnlDoctors.Size = new System.Drawing.Size(820, 640);
            this.pnlDoctors.TabIndex = 2;
            this.pnlDoctors.Visible = false;
            // 
            // lblDoctorsHeading
            // 
            this.lblDoctorsHeading.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblDoctorsHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblDoctorsHeading.Location = new System.Drawing.Point(26, 15);
            this.lblDoctorsHeading.Name = "lblDoctorsHeading";
            this.lblDoctorsHeading.Size = new System.Drawing.Size(600, 51);
            this.lblDoctorsHeading.TabIndex = 0;
            this.lblDoctorsHeading.Text = "Doctors";
            this.lblDoctorsHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDoctorSearchCaption
            // 
            this.lblDoctorSearchCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDoctorSearchCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDoctorSearchCaption.Location = new System.Drawing.Point(28, 75);
            this.lblDoctorSearchCaption.Name = "lblDoctorSearchCaption";
            this.lblDoctorSearchCaption.Size = new System.Drawing.Size(764, 26);
            this.lblDoctorSearchCaption.TabIndex = 1;
            this.lblDoctorSearchCaption.Text = "Search doctors";
            this.lblDoctorSearchCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDoctorSearch
            // 
            this.txtDoctorSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDoctorSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDoctorSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDoctorSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtDoctorSearch.Location = new System.Drawing.Point(28, 104);
            this.txtDoctorSearch.MaxLength = 100;
            this.txtDoctorSearch.Name = "txtDoctorSearch";
            this.txtDoctorSearch.Size = new System.Drawing.Size(764, 27);
            this.txtDoctorSearch.TabIndex = 2;
            // 
            // dgvDoctors
            // 
            this.dgvDoctors.AllowUserToAddRows = false;
            this.dgvDoctors.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvDoctors.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDoctors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoctors.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvDoctors.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDoctors.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDoctors.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvDoctors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDoctors.ColumnHeadersHeight = 42;
            this.dgvDoctors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDoctors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDoctorsDoctorId,
            this.colDoctorsFullName,
            this.colDoctorsSpecialty,
            this.colDoctorsPhone,
            this.colDoctorsFee});
            this.dgvDoctors.EnableHeadersVisualStyles = false;
            this.dgvDoctors.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dgvDoctors.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.dgvDoctors.Location = new System.Drawing.Point(28, 150);
            this.dgvDoctors.MultiSelect = false;
            this.dgvDoctors.Name = "dgvDoctors";
            this.dgvDoctors.ReadOnly = true;
            this.dgvDoctors.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvDoctors.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDoctors.RowTemplate.Height = 34;
            this.dgvDoctors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoctors.Size = new System.Drawing.Size(764, 252);
            this.dgvDoctors.TabIndex = 3;
            // 
            // colDoctorsDoctorId
            // 
            this.colDoctorsDoctorId.DataPropertyName = "DoctorId";
            this.colDoctorsDoctorId.FillWeight = 15F;
            this.colDoctorsDoctorId.HeaderText = "Doctor ID";
            this.colDoctorsDoctorId.Name = "colDoctorsDoctorId";
            this.colDoctorsDoctorId.ReadOnly = true;
            this.colDoctorsDoctorId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDoctorsFullName
            // 
            this.colDoctorsFullName.DataPropertyName = "FullName";
            this.colDoctorsFullName.FillWeight = 29F;
            this.colDoctorsFullName.HeaderText = "Full Name";
            this.colDoctorsFullName.Name = "colDoctorsFullName";
            this.colDoctorsFullName.ReadOnly = true;
            this.colDoctorsFullName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDoctorsSpecialty
            // 
            this.colDoctorsSpecialty.DataPropertyName = "Specialty";
            this.colDoctorsSpecialty.FillWeight = 23F;
            this.colDoctorsSpecialty.HeaderText = "Specialty";
            this.colDoctorsSpecialty.Name = "colDoctorsSpecialty";
            this.colDoctorsSpecialty.ReadOnly = true;
            this.colDoctorsSpecialty.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDoctorsPhone
            // 
            this.colDoctorsPhone.DataPropertyName = "Phone";
            this.colDoctorsPhone.FillWeight = 11F;
            this.colDoctorsPhone.HeaderText = "Phone";
            this.colDoctorsPhone.Name = "colDoctorsPhone";
            this.colDoctorsPhone.ReadOnly = true;
            this.colDoctorsPhone.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDoctorsFee
            // 
            this.colDoctorsFee.DataPropertyName = "Fee";
            this.colDoctorsFee.FillWeight = 13F;
            this.colDoctorsFee.HeaderText = "Fee";
            this.colDoctorsFee.Name = "colDoctorsFee";
            this.colDoctorsFee.ReadOnly = true;
            this.colDoctorsFee.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // lblDoctorNameCaption
            // 
            this.lblDoctorNameCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDoctorNameCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDoctorNameCaption.Location = new System.Drawing.Point(28, 420);
            this.lblDoctorNameCaption.Name = "lblDoctorNameCaption";
            this.lblDoctorNameCaption.Size = new System.Drawing.Size(372, 26);
            this.lblDoctorNameCaption.TabIndex = 4;
            this.lblDoctorNameCaption.Text = "Full name";
            this.lblDoctorNameCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDoctorName
            // 
            this.txtDoctorName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDoctorName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDoctorName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDoctorName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtDoctorName.Location = new System.Drawing.Point(28, 449);
            this.txtDoctorName.MaxLength = 100;
            this.txtDoctorName.Name = "txtDoctorName";
            this.txtDoctorName.Size = new System.Drawing.Size(372, 27);
            this.txtDoctorName.TabIndex = 5;
            // 
            // lblSpecialtyCaption
            // 
            this.lblSpecialtyCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSpecialtyCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSpecialtyCaption.Location = new System.Drawing.Point(420, 420);
            this.lblSpecialtyCaption.Name = "lblSpecialtyCaption";
            this.lblSpecialtyCaption.Size = new System.Drawing.Size(372, 26);
            this.lblSpecialtyCaption.TabIndex = 6;
            this.lblSpecialtyCaption.Text = "Specialty";
            this.lblSpecialtyCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSpecialty
            // 
            this.txtSpecialty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtSpecialty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSpecialty.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSpecialty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtSpecialty.Location = new System.Drawing.Point(420, 449);
            this.txtSpecialty.MaxLength = 100;
            this.txtSpecialty.Name = "txtSpecialty";
            this.txtSpecialty.Size = new System.Drawing.Size(372, 27);
            this.txtSpecialty.TabIndex = 7;
            // 
            // lblDoctorPhoneCaption
            // 
            this.lblDoctorPhoneCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDoctorPhoneCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDoctorPhoneCaption.Location = new System.Drawing.Point(28, 491);
            this.lblDoctorPhoneCaption.Name = "lblDoctorPhoneCaption";
            this.lblDoctorPhoneCaption.Size = new System.Drawing.Size(372, 26);
            this.lblDoctorPhoneCaption.TabIndex = 8;
            this.lblDoctorPhoneCaption.Text = "Phone";
            this.lblDoctorPhoneCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDoctorPhone
            // 
            this.txtDoctorPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtDoctorPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDoctorPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDoctorPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtDoctorPhone.Location = new System.Drawing.Point(28, 520);
            this.txtDoctorPhone.MaxLength = 11;
            this.txtDoctorPhone.Name = "txtDoctorPhone";
            this.txtDoctorPhone.Size = new System.Drawing.Size(372, 27);
            this.txtDoctorPhone.TabIndex = 9;
            // 
            // lblFeeCaption
            // 
            this.lblFeeCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblFeeCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblFeeCaption.Location = new System.Drawing.Point(420, 491);
            this.lblFeeCaption.Name = "lblFeeCaption";
            this.lblFeeCaption.Size = new System.Drawing.Size(372, 26);
            this.lblFeeCaption.TabIndex = 10;
            this.lblFeeCaption.Text = "Consultation fee";
            this.lblFeeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFee
            // 
            this.txtFee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtFee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFee.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtFee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtFee.Location = new System.Drawing.Point(420, 520);
            this.txtFee.MaxLength = 12;
            this.txtFee.Name = "txtFee";
            this.txtFee.Size = new System.Drawing.Size(372, 27);
            this.txtFee.TabIndex = 11;
            // 
            // btnAddDoctor
            // 
            this.btnAddDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnAddDoctor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddDoctor.FlatAppearance.BorderSize = 0;
            this.btnAddDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDoctor.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnAddDoctor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAddDoctor.Location = new System.Drawing.Point(28, 572);
            this.btnAddDoctor.Name = "btnAddDoctor";
            this.btnAddDoctor.Size = new System.Drawing.Size(182, 41);
            this.btnAddDoctor.TabIndex = 12;
            this.btnAddDoctor.Text = "Add";
            this.btnAddDoctor.UseVisualStyleBackColor = false;
            this.btnAddDoctor.Click += new System.EventHandler(this.btnAddDoctor_Click);
            // 
            // btnUpdateDoctor
            // 
            this.btnUpdateDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnUpdateDoctor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateDoctor.FlatAppearance.BorderSize = 0;
            this.btnUpdateDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateDoctor.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnUpdateDoctor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnUpdateDoctor.Location = new System.Drawing.Point(222, 572);
            this.btnUpdateDoctor.Name = "btnUpdateDoctor";
            this.btnUpdateDoctor.Size = new System.Drawing.Size(182, 41);
            this.btnUpdateDoctor.TabIndex = 13;
            this.btnUpdateDoctor.Text = "Update";
            this.btnUpdateDoctor.UseVisualStyleBackColor = false;
            this.btnUpdateDoctor.Click += new System.EventHandler(this.btnUpdateDoctor_Click);
            // 
            // btnDeleteDoctor
            // 
            this.btnDeleteDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeleteDoctor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteDoctor.FlatAppearance.BorderSize = 0;
            this.btnDeleteDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteDoctor.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnDeleteDoctor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDeleteDoctor.Location = new System.Drawing.Point(416, 572);
            this.btnDeleteDoctor.Name = "btnDeleteDoctor";
            this.btnDeleteDoctor.Size = new System.Drawing.Size(182, 41);
            this.btnDeleteDoctor.TabIndex = 14;
            this.btnDeleteDoctor.Text = "Delete";
            this.btnDeleteDoctor.UseVisualStyleBackColor = false;
            this.btnDeleteDoctor.Click += new System.EventHandler(this.btnDeleteDoctor_Click);
            // 
            // btnClearDoctor
            // 
            this.btnClearDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnClearDoctor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearDoctor.FlatAppearance.BorderSize = 0;
            this.btnClearDoctor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearDoctor.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnClearDoctor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnClearDoctor.Location = new System.Drawing.Point(610, 572);
            this.btnClearDoctor.Name = "btnClearDoctor";
            this.btnClearDoctor.Size = new System.Drawing.Size(182, 41);
            this.btnClearDoctor.TabIndex = 15;
            this.btnClearDoctor.Text = "Clear";
            this.btnClearDoctor.UseVisualStyleBackColor = false;
            this.btnClearDoctor.Click += new System.EventHandler(this.btnClearDoctor_Click);
            // 
            // pnlSlots
            // 
            this.pnlSlots.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlSlots.Controls.Add(this.lblSlotsHeading);
            this.pnlSlots.Controls.Add(this.lblSlotDoctorCaption);
            this.pnlSlots.Controls.Add(this.cmbSlotDoctor);
            this.pnlSlots.Controls.Add(this.lblSlotDateCaption);
            this.pnlSlots.Controls.Add(this.dtpSlotDate);
            this.pnlSlots.Controls.Add(this.lblSlotTimeCaption);
            this.pnlSlots.Controls.Add(this.cmbSlotTime);
            this.pnlSlots.Controls.Add(this.dgvSlots);
            this.pnlSlots.Controls.Add(this.btnAddSlot);
            this.pnlSlots.Controls.Add(this.btnUpdateSlot);
            this.pnlSlots.Controls.Add(this.btnDeleteSlot);
            this.pnlSlots.Controls.Add(this.btnClearSlot);
            this.pnlSlots.Location = new System.Drawing.Point(180, 0);
            this.pnlSlots.Name = "pnlSlots";
            this.pnlSlots.Size = new System.Drawing.Size(820, 640);
            this.pnlSlots.TabIndex = 3;
            this.pnlSlots.Visible = false;
            // 
            // lblSlotsHeading
            // 
            this.lblSlotsHeading.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblSlotsHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSlotsHeading.Location = new System.Drawing.Point(26, 15);
            this.lblSlotsHeading.Name = "lblSlotsHeading";
            this.lblSlotsHeading.Size = new System.Drawing.Size(600, 51);
            this.lblSlotsHeading.TabIndex = 0;
            this.lblSlotsHeading.Text = "Slots";
            this.lblSlotsHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSlotDoctorCaption
            // 
            this.lblSlotDoctorCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSlotDoctorCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSlotDoctorCaption.Location = new System.Drawing.Point(28, 80);
            this.lblSlotDoctorCaption.Name = "lblSlotDoctorCaption";
            this.lblSlotDoctorCaption.Size = new System.Drawing.Size(304, 26);
            this.lblSlotDoctorCaption.TabIndex = 1;
            this.lblSlotDoctorCaption.Text = "Doctor";
            this.lblSlotDoctorCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSlotDoctor
            // 
            this.cmbSlotDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cmbSlotDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSlotDoctor.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbSlotDoctor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbSlotDoctor.Location = new System.Drawing.Point(28, 109);
            this.cmbSlotDoctor.Name = "cmbSlotDoctor";
            this.cmbSlotDoctor.Size = new System.Drawing.Size(304, 28);
            this.cmbSlotDoctor.TabIndex = 2;
            // 
            // lblSlotDateCaption
            // 
            this.lblSlotDateCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSlotDateCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSlotDateCaption.Location = new System.Drawing.Point(350, 80);
            this.lblSlotDateCaption.Name = "lblSlotDateCaption";
            this.lblSlotDateCaption.Size = new System.Drawing.Size(214, 26);
            this.lblSlotDateCaption.TabIndex = 3;
            this.lblSlotDateCaption.Text = "Appointment date";
            this.lblSlotDateCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpSlotDate
            // 
            this.dtpSlotDate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dtpSlotDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpSlotDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dtpSlotDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpSlotDate.Location = new System.Drawing.Point(350, 109);
            this.dtpSlotDate.Name = "dtpSlotDate";
            this.dtpSlotDate.Size = new System.Drawing.Size(214, 27);
            this.dtpSlotDate.TabIndex = 4;
            // 
            // lblSlotTimeCaption
            // 
            this.lblSlotTimeCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSlotTimeCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblSlotTimeCaption.Location = new System.Drawing.Point(582, 80);
            this.lblSlotTimeCaption.Name = "lblSlotTimeCaption";
            this.lblSlotTimeCaption.Size = new System.Drawing.Size(210, 26);
            this.lblSlotTimeCaption.TabIndex = 5;
            this.lblSlotTimeCaption.Text = "Appointment time";
            this.lblSlotTimeCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSlotTime
            // 
            this.cmbSlotTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cmbSlotTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSlotTime.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbSlotTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbSlotTime.Location = new System.Drawing.Point(582, 109);
            this.cmbSlotTime.Name = "cmbSlotTime";
            this.cmbSlotTime.Size = new System.Drawing.Size(210, 28);
            this.cmbSlotTime.TabIndex = 6;
            // 
            // dgvSlots
            // 
            this.dgvSlots.AllowUserToAddRows = false;
            this.dgvSlots.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvSlots.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvSlots.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSlots.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvSlots.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSlots.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvSlots.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvSlots.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvSlots.ColumnHeadersHeight = 42;
            this.dgvSlots.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvSlots.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSlotsSlotId,
            this.colSlotsDoctor,
            this.colSlotsSlotDate,
            this.colSlotsSlotTime,
            this.colSlotsIsBooked});
            this.dgvSlots.EnableHeadersVisualStyles = false;
            this.dgvSlots.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dgvSlots.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.dgvSlots.Location = new System.Drawing.Point(28, 162);
            this.dgvSlots.MultiSelect = false;
            this.dgvSlots.Name = "dgvSlots";
            this.dgvSlots.ReadOnly = true;
            this.dgvSlots.RowHeadersVisible = false;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvSlots.RowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvSlots.RowTemplate.Height = 34;
            this.dgvSlots.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSlots.Size = new System.Drawing.Size(764, 388);
            this.dgvSlots.TabIndex = 7;
            // 
            // colSlotsSlotId
            // 
            this.colSlotsSlotId.DataPropertyName = "SlotId";
            this.colSlotsSlotId.FillWeight = 12F;
            this.colSlotsSlotId.HeaderText = "Slot ID";
            this.colSlotsSlotId.Name = "colSlotsSlotId";
            this.colSlotsSlotId.ReadOnly = true;
            this.colSlotsSlotId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSlotsDoctor
            // 
            this.colSlotsDoctor.DataPropertyName = "Doctor";
            this.colSlotsDoctor.FillWeight = 30F;
            this.colSlotsDoctor.HeaderText = "Doctor";
            this.colSlotsDoctor.Name = "colSlotsDoctor";
            this.colSlotsDoctor.ReadOnly = true;
            this.colSlotsDoctor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSlotsSlotDate
            // 
            this.colSlotsSlotDate.DataPropertyName = "SlotDate";
            this.colSlotsSlotDate.FillWeight = 15F;
            this.colSlotsSlotDate.HeaderText = "Date";
            this.colSlotsSlotDate.Name = "colSlotsSlotDate";
            this.colSlotsSlotDate.ReadOnly = true;
            this.colSlotsSlotDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSlotsSlotTime
            // 
            this.colSlotsSlotTime.DataPropertyName = "SlotTime";
            this.colSlotsSlotTime.FillWeight = 13F;
            this.colSlotsSlotTime.HeaderText = "Time";
            this.colSlotsSlotTime.Name = "colSlotsSlotTime";
            this.colSlotsSlotTime.ReadOnly = true;
            this.colSlotsSlotTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSlotsIsBooked
            // 
            this.colSlotsIsBooked.DataPropertyName = "IsBooked";
            this.colSlotsIsBooked.FillWeight = 13F;
            this.colSlotsIsBooked.HeaderText = "Booked";
            this.colSlotsIsBooked.Name = "colSlotsIsBooked";
            this.colSlotsIsBooked.ReadOnly = true;
            this.colSlotsIsBooked.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnAddSlot
            // 
            this.btnAddSlot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            this.btnAddSlot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddSlot.FlatAppearance.BorderSize = 0;
            this.btnAddSlot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSlot.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnAddSlot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAddSlot.Location = new System.Drawing.Point(28, 572);
            this.btnAddSlot.Name = "btnAddSlot";
            this.btnAddSlot.Size = new System.Drawing.Size(182, 41);
            this.btnAddSlot.TabIndex = 8;
            this.btnAddSlot.Text = "Add";
            this.btnAddSlot.UseVisualStyleBackColor = false;
            this.btnAddSlot.Click += new System.EventHandler(this.btnAddSlot_Click);
            // 
            // btnUpdateSlot
            // 
            this.btnUpdateSlot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnUpdateSlot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateSlot.FlatAppearance.BorderSize = 0;
            this.btnUpdateSlot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateSlot.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnUpdateSlot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnUpdateSlot.Location = new System.Drawing.Point(222, 572);
            this.btnUpdateSlot.Name = "btnUpdateSlot";
            this.btnUpdateSlot.Size = new System.Drawing.Size(182, 41);
            this.btnUpdateSlot.TabIndex = 9;
            this.btnUpdateSlot.Text = "Update";
            this.btnUpdateSlot.UseVisualStyleBackColor = false;
            this.btnUpdateSlot.Click += new System.EventHandler(this.btnUpdateSlot_Click);
            // 
            // btnDeleteSlot
            // 
            this.btnDeleteSlot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnDeleteSlot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteSlot.FlatAppearance.BorderSize = 0;
            this.btnDeleteSlot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSlot.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnDeleteSlot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDeleteSlot.Location = new System.Drawing.Point(416, 572);
            this.btnDeleteSlot.Name = "btnDeleteSlot";
            this.btnDeleteSlot.Size = new System.Drawing.Size(182, 41);
            this.btnDeleteSlot.TabIndex = 10;
            this.btnDeleteSlot.Text = "Delete";
            this.btnDeleteSlot.UseVisualStyleBackColor = false;
            this.btnDeleteSlot.Click += new System.EventHandler(this.btnDeleteSlot_Click);
            // 
            // btnClearSlot
            // 
            this.btnClearSlot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnClearSlot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearSlot.FlatAppearance.BorderSize = 0;
            this.btnClearSlot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSlot.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnClearSlot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnClearSlot.Location = new System.Drawing.Point(610, 572);
            this.btnClearSlot.Name = "btnClearSlot";
            this.btnClearSlot.Size = new System.Drawing.Size(182, 41);
            this.btnClearSlot.TabIndex = 11;
            this.btnClearSlot.Text = "Clear";
            this.btnClearSlot.UseVisualStyleBackColor = false;
            this.btnClearSlot.Click += new System.EventHandler(this.btnClearSlot_Click);
            // 
            // pnlAppointments
            // 
            this.pnlAppointments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlAppointments.Controls.Add(this.lblAppointmentsHeading);
            this.pnlAppointments.Controls.Add(this.lblAppointmentSearchCaption);
            this.pnlAppointments.Controls.Add(this.txtAppointmentSearch);
            this.pnlAppointments.Controls.Add(this.lblStatusFilterCaption);
            this.pnlAppointments.Controls.Add(this.cmbStatusFilter);
            this.pnlAppointments.Controls.Add(this.dgvAppointments);
            this.pnlAppointments.Location = new System.Drawing.Point(180, 0);
            this.pnlAppointments.Name = "pnlAppointments";
            this.pnlAppointments.Size = new System.Drawing.Size(820, 640);
            this.pnlAppointments.TabIndex = 4;
            this.pnlAppointments.Visible = false;
            // 
            // lblAppointmentsHeading
            // 
            this.lblAppointmentsHeading.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblAppointmentsHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblAppointmentsHeading.Location = new System.Drawing.Point(26, 15);
            this.lblAppointmentsHeading.Name = "lblAppointmentsHeading";
            this.lblAppointmentsHeading.Size = new System.Drawing.Size(600, 51);
            this.lblAppointmentsHeading.TabIndex = 0;
            this.lblAppointmentsHeading.Text = "Appointments";
            this.lblAppointmentsHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAppointmentSearchCaption
            // 
            this.lblAppointmentSearchCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAppointmentSearchCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAppointmentSearchCaption.Location = new System.Drawing.Point(28, 80);
            this.lblAppointmentSearchCaption.Name = "lblAppointmentSearchCaption";
            this.lblAppointmentSearchCaption.Size = new System.Drawing.Size(516, 26);
            this.lblAppointmentSearchCaption.TabIndex = 1;
            this.lblAppointmentSearchCaption.Text = "Search appointments";
            this.lblAppointmentSearchCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAppointmentSearch
            // 
            this.txtAppointmentSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtAppointmentSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAppointmentSearch.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAppointmentSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtAppointmentSearch.Location = new System.Drawing.Point(28, 109);
            this.txtAppointmentSearch.MaxLength = 100;
            this.txtAppointmentSearch.Name = "txtAppointmentSearch";
            this.txtAppointmentSearch.Size = new System.Drawing.Size(516, 27);
            this.txtAppointmentSearch.TabIndex = 2;
            // 
            // lblStatusFilterCaption
            // 
            this.lblStatusFilterCaption.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStatusFilterCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblStatusFilterCaption.Location = new System.Drawing.Point(564, 80);
            this.lblStatusFilterCaption.Name = "lblStatusFilterCaption";
            this.lblStatusFilterCaption.Size = new System.Drawing.Size(228, 26);
            this.lblStatusFilterCaption.TabIndex = 3;
            this.lblStatusFilterCaption.Text = "Status";
            this.lblStatusFilterCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbStatusFilter.Items.AddRange(new object[] {
            "All",
            "Booked",
            "Cancelled",
            "Completed"});
            this.cmbStatusFilter.Location = new System.Drawing.Point(564, 109);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(228, 28);
            this.cmbStatusFilter.TabIndex = 4;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvAppointments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvAppointments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAppointments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAppointments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(148)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvAppointments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvAppointments.ColumnHeadersHeight = 42;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAppointmentsAppointmentId,
            this.colAppointmentsPatient,
            this.colAppointmentsDoctor,
            this.colAppointmentsSlotDate,
            this.colAppointmentsSlotTime,
            this.colAppointmentsStatus});
            this.dgvAppointments.EnableHeadersVisualStyles = false;
            this.dgvAppointments.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dgvAppointments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.dgvAppointments.Location = new System.Drawing.Point(28, 162);
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dgvAppointments.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvAppointments.RowTemplate.Height = 34;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(764, 450);
            this.dgvAppointments.TabIndex = 5;
            // 
            // colAppointmentsAppointmentId
            // 
            this.colAppointmentsAppointmentId.DataPropertyName = "AppointmentId";
            this.colAppointmentsAppointmentId.FillWeight = 20F;
            this.colAppointmentsAppointmentId.HeaderText = "Appointment ID";
            this.colAppointmentsAppointmentId.Name = "colAppointmentsAppointmentId";
            this.colAppointmentsAppointmentId.ReadOnly = true;
            this.colAppointmentsAppointmentId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAppointmentsPatient
            // 
            this.colAppointmentsPatient.DataPropertyName = "Patient";
            this.colAppointmentsPatient.FillWeight = 19F;
            this.colAppointmentsPatient.HeaderText = "Patient";
            this.colAppointmentsPatient.Name = "colAppointmentsPatient";
            this.colAppointmentsPatient.ReadOnly = true;
            this.colAppointmentsPatient.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAppointmentsDoctor
            // 
            this.colAppointmentsDoctor.DataPropertyName = "Doctor";
            this.colAppointmentsDoctor.FillWeight = 19F;
            this.colAppointmentsDoctor.HeaderText = "Doctor";
            this.colAppointmentsDoctor.Name = "colAppointmentsDoctor";
            this.colAppointmentsDoctor.ReadOnly = true;
            this.colAppointmentsDoctor.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAppointmentsSlotDate
            // 
            this.colAppointmentsSlotDate.DataPropertyName = "SlotDate";
            this.colAppointmentsSlotDate.FillWeight = 15F;
            this.colAppointmentsSlotDate.HeaderText = "Date";
            this.colAppointmentsSlotDate.Name = "colAppointmentsSlotDate";
            this.colAppointmentsSlotDate.ReadOnly = true;
            this.colAppointmentsSlotDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAppointmentsSlotTime
            // 
            this.colAppointmentsSlotTime.DataPropertyName = "SlotTime";
            this.colAppointmentsSlotTime.FillWeight = 13F;
            this.colAppointmentsSlotTime.HeaderText = "Time";
            this.colAppointmentsSlotTime.Name = "colAppointmentsSlotTime";
            this.colAppointmentsSlotTime.ReadOnly = true;
            this.colAppointmentsSlotTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAppointmentsStatus
            // 
            this.colAppointmentsStatus.DataPropertyName = "Status";
            this.colAppointmentsStatus.FillWeight = 15F;
            this.colAppointmentsStatus.HeaderText = "Status";
            this.colAppointmentsStatus.Name = "colAppointmentsStatus";
            this.colAppointmentsStatus.ReadOnly = true;
            this.colAppointmentsStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlDashboard);
            this.Controls.Add(this.pnlDoctors);
            this.Controls.Add(this.pnlSlots);
            this.Controls.Add(this.pnlAppointments);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MediBook - Admin";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlDashboard.ResumeLayout(false);
            this.pnlDoctorCard.ResumeLayout(false);
            this.pnlPatientCard.ResumeLayout(false);
            this.pnlAppointmentCard.ResumeLayout(false);
            this.pnlFreeSlotCard.ResumeLayout(false);
            this.pnlDoctors.ResumeLayout(false);
            this.pnlDoctors.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).EndInit();
            this.pnlSlots.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSlots)).EndInit();
            this.pnlAppointments.ResumeLayout(false);
            this.pnlAppointments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnDoctors;
        private System.Windows.Forms.Button btnSlots;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Label lblDashboardHeading;
        private System.Windows.Forms.Label lblOverview;
        private System.Windows.Forms.Panel pnlDoctorCard;
        private System.Windows.Forms.Label lblDoctorTitle;
        private System.Windows.Forms.Label lblDoctorCount;
        private System.Windows.Forms.Panel pnlPatientCard;
        private System.Windows.Forms.Label lblPatientTitle;
        private System.Windows.Forms.Label lblPatientCount;
        private System.Windows.Forms.Panel pnlAppointmentCard;
        private System.Windows.Forms.Label lblAppointmentTitle;
        private System.Windows.Forms.Label lblAppointmentCount;
        private System.Windows.Forms.Panel pnlFreeSlotCard;
        private System.Windows.Forms.Label lblFreeSlotTitle;
        private System.Windows.Forms.Label lblFreeSlotCount;
        private System.Windows.Forms.Label lblDataNote;
        private System.Windows.Forms.Panel pnlDoctors;
        private System.Windows.Forms.Label lblDoctorsHeading;
        private System.Windows.Forms.Label lblDoctorSearchCaption;
        private System.Windows.Forms.TextBox txtDoctorSearch;
        private System.Windows.Forms.DataGridView dgvDoctors;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoctorsDoctorId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoctorsFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoctorsSpecialty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoctorsPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoctorsFee;
        private System.Windows.Forms.Label lblDoctorNameCaption;
        private System.Windows.Forms.TextBox txtDoctorName;
        private System.Windows.Forms.Label lblSpecialtyCaption;
        private System.Windows.Forms.TextBox txtSpecialty;
        private System.Windows.Forms.Label lblDoctorPhoneCaption;
        private System.Windows.Forms.TextBox txtDoctorPhone;
        private System.Windows.Forms.Label lblFeeCaption;
        private System.Windows.Forms.TextBox txtFee;
        private System.Windows.Forms.Button btnAddDoctor;
        private System.Windows.Forms.Button btnUpdateDoctor;
        private System.Windows.Forms.Button btnDeleteDoctor;
        private System.Windows.Forms.Button btnClearDoctor;
        private System.Windows.Forms.Panel pnlSlots;
        private System.Windows.Forms.Label lblSlotsHeading;
        private System.Windows.Forms.Label lblSlotDoctorCaption;
        private System.Windows.Forms.ComboBox cmbSlotDoctor;
        private System.Windows.Forms.Label lblSlotDateCaption;
        private System.Windows.Forms.DateTimePicker dtpSlotDate;
        private System.Windows.Forms.Label lblSlotTimeCaption;
        private System.Windows.Forms.ComboBox cmbSlotTime;
        private System.Windows.Forms.DataGridView dgvSlots;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlotsSlotId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlotsDoctor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlotsSlotDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlotsSlotTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSlotsIsBooked;
        private System.Windows.Forms.Button btnAddSlot;
        private System.Windows.Forms.Button btnUpdateSlot;
        private System.Windows.Forms.Button btnDeleteSlot;
        private System.Windows.Forms.Button btnClearSlot;
        private System.Windows.Forms.Panel pnlAppointments;
        private System.Windows.Forms.Label lblAppointmentsHeading;
        private System.Windows.Forms.Label lblAppointmentSearchCaption;
        private System.Windows.Forms.TextBox txtAppointmentSearch;
        private System.Windows.Forms.Label lblStatusFilterCaption;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppointmentsAppointmentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppointmentsPatient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppointmentsDoctor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppointmentsSlotDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppointmentsSlotTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAppointmentsStatus;
    }
}
