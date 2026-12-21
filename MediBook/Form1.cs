using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MediBook
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lnkSignup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenScreen(new SignUpForm());
        }

        private void OpenScreen(Form screen)
        {
            txtPassword.Clear();
            Hide();
            try
            {
                using (screen)
                {
                    screen.ShowDialog();
                }
            }
            finally
            {
                Show();
                txtUsername.Focus();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                string role;
                using (SqlConnection con = DatabaseConnection.GetConnection())
                {
                    con.Open();

                    string query = @"SELECT Role FROM Users
                                     WHERE Username = @Username
                                     AND PasswordHash = CONVERT(VARCHAR(64),
                                     HASHBYTES('SHA2_256', @Password), 2)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@Username",
                            System.Data.SqlDbType.NVarChar, 50).Value = username;

                        cmd.Parameters.Add("@Password",
                            System.Data.SqlDbType.VarChar, -1).Value = password;

                        object result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Invalid username or password.");
                            return;
                        }

                        role = result.ToString();
                    }
                }

                // Release the database connection before opening a dashboard.
                if (role == UserRole.Admin.ToString())
                    OpenScreen(new AdminForm());
                else if (role == UserRole.Patient.ToString())
                    OpenScreen(new PatientForm(username));
                else
                    MessageBox.Show("Unknown account role.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}