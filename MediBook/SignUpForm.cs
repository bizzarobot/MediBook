using System;
using System.Windows.Forms;

namespace MediBook
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtConfirmPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            int age;

            if (name == "" || username == "" || phone == "" ||
                email == "" || cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (!int.TryParse(txtAge.Text, out age) ||
                age < 1 || age > 120)
            {
                MessageBox.Show("Enter a valid age between 1 and 120.");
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

            if (password.Length < 6)
            {
                MessageBox.Show("Password must contain at least 6 characters.");
                return;
            }

            if (password != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            try
            {
                UserRepository repository = new UserRepository();

                Patient patient = new Patient(
    0, name, phone, age, cmbGender.Text, email);

                repository.Register(username, password,
                                    patient.FullName, patient.Age,
                                    patient.Gender, patient.Phone,
                                    patient.Email);

                Person person = patient;

                MessageBox.Show(person.GetSummary() + "\nRegistration successful!");

                Close();
            }
            catch (System.Data.SqlClient.SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Username already exists.");
                }
                else
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }
    }
}
