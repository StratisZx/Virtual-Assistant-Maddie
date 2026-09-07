using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Mady
{
    public partial class LoginForm : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=D:\Mady\MaddieDatabase.accdb;";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter username and password.",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (OleDbConnection conn =
                    new OleDbConnection(connectionString))
                {
                    conn.Open();

                    string query =
                        @"SELECT ID, Username, PasswordHash, PasswordSalt
                          FROM Users
                          WHERE Username = ?";

                    using (OleDbCommand cmd =
                        new OleDbCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Username",
                            username);

                        using (OleDbDataReader reader =
                            cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Username or password is incorrect.",
                                    "Login",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            int userId =
                                Convert.ToInt32(reader["ID"]);

                            string storedUsername =
                                reader["Username"].ToString();

                            string storedHash =
                                reader["PasswordHash"].ToString();

                            string storedSalt =
                                reader["PasswordSalt"].ToString();

                            bool passwordCorrect =
                                PasswordHelper.VerifyPassword(
                                    password,
                                    storedHash,
                                    storedSalt);

                            if (!passwordCorrect)
                            {
                                MessageBox.Show(
                                    "Username or password is incorrect.",
                                    "Login",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            // Αποθήκευση ενεργού χρήστη
                            CurrentUser.ID = userId;
                            CurrentUser.Username = storedUsername;
                        }
                    }
                }

                // Άνοιγμα της κύριας εφαρμογής
                Form1 mainForm = new Form1();
                mainForm.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login error:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm =
                new RegisterForm();

            registerForm.ShowDialog();
        }

    }
}
