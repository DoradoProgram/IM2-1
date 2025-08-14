using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
namespace OE2
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=im1_db_dorado;Integrated Security=true;";
        public Form1()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true; // Masks the password input
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }
            try
            {
                using (SqlConnection conn =  new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM users_tbl WHERE username = @username and password = @password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        int count = (int)cmd.ExecuteScalar();

                        if(count > 0)
                        {
                            MessageBox.Show("Login successful! Welcome, " + username);
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if(result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
