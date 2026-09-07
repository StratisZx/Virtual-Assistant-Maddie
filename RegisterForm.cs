using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Mady
{
    public partial class RegisterForm : Form
    {
        private readonly string connectionString =
            @"Provider=Microsoft.ACE.OLEDB.16.0;Data Source=D:\Mady\MaddieDatabase.accdb;";

        public RegisterForm()
        {
            InitializeComponent();
        }


        private void btnRegister_Click_1(object sender, EventArgs e)
        {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;
                string confirmPassword = txtConfPassword.Text;

                // Έλεγχος κενών πεδίων
                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(confirmPassword))
                {
                    MessageBox.Show(
                        "Please fill in all fields.",
                        "Registration",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Έλεγχος password
                if (password != confirmPassword)
                {
                    MessageBox.Show(
                        "Passwords do not match.",
                        "Registration",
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

                        // Έλεγχος αν υπάρχει ήδη το username
                        string checkQuery =
                            "SELECT COUNT(*) FROM Users WHERE Username = ?";

                        using (OleDbCommand checkCmd =
                            new OleDbCommand(checkQuery, conn))
                        {
                            checkCmd.Parameters.AddWithValue(
                                "@Username",
                                username);

                            int existingUsers =
                                Convert.ToInt32(
                                    checkCmd.ExecuteScalar());

                            if (existingUsers > 0)
                            {
                                MessageBox.Show(
                                    "This username already exists.",
                                    "Registration",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }
                        }

                        // Δημιουργία salt
                        string salt =
                            PasswordHelper.CreateSalt();

                        // Δημιουργία password hash
                        string passwordHash =
                            PasswordHelper.HashPassword(
                                password,
                                salt);

                        // Αποθήκευση χρήστη
                        string insertQuery =
                            @"INSERT INTO Users
                          (Username, PasswordHash, PasswordSalt)
                          VALUES (?, ?, ?)";

                        using (OleDbCommand cmd =
                            new OleDbCommand(insertQuery, conn))
                        {
                            cmd.Parameters.AddWithValue(
                                "@Username",
                                username);

                            cmd.Parameters.AddWithValue(
                                "@PasswordHash",
                                passwordHash);

                            cmd.Parameters.AddWithValue(
                                "@PasswordSalt",
                                salt);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        "Registration completed successfully!",
                        "Registration",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Επιστροφή στο Login
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Registration error:\n" + ex.Message,
                        "Database Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}