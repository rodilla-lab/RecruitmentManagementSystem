
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RecruitmentManagementSystem
{
    public partial class Form2 : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=RecruitmentDB;Integrated Security=True;TrustServerCertificate=True";

        public Form2()
        {
            InitializeComponent();
            this.Load += Form2_Load;
            btnLogout.Click += btnLogout_Click;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void LoadDashboard()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string vacancyQuery = "SELECT COUNT(*) FROM JobVacancies";
                    string applicantQuery = "SELECT COUNT(*) FROM Applicants";
                    string hiredQuery = "SELECT COUNT(*) FROM Applications WHERE ApplicationStatus = 'Hired'";
                    string pendingQuery = "SELECT COUNT(*) FROM Applications WHERE ApplicationStatus = 'Pending'";

                    lblVacancyCount.Text = GetCount(connection, vacancyQuery).ToString();
                    lblApplicantCount.Text = GetCount(connection, applicantQuery).ToString();
                    lblHiredCount.Text = GetCount(connection, hiredQuery).ToString();
                    lblPendingCount.Text = GetCount(connection, pendingQuery).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message,
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int GetCount(SqlConnection connection, string query)
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
