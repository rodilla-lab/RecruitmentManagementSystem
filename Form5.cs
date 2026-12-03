
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RecruitmentManagementSystem
{
    public partial class Form5 : Form
    {
        private string connectionString =
            @"Server=localhost\SQLEXPRESS;Database=RecruitmentManagementDB;Integrated Security=True;TrustServerCertificate=True;";

        private int selectedApplicantID = 0;

        public Form5()
        {
            InitializeComponent();
        }

        
        private void LoadApplicants()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT
                                     ApplicantID AS ID,
                                     FullName AS [Full Name],
                                     Email
                                     FROM Applicants";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, conn);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading applicants: " + ex.Message);
            }
        }

        
        private void Form5_Load(object sender, EventArgs e)
        {
            LoadApplicants();
        }

       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (btnAdd.Text.Trim() == "" ||
                btnAdd.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Full Name and Email.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO Applicants
                                    (FullName, Email, Phone, Address)
                                    VALUES
                                    (@FullName, @Email, @Phone, @Address)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Applicant added successfully!");

                    ClearFields();
                    LoadApplicants();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding applicant: " + ex.Message);
            }
        }

        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedApplicantID == 0)
            {
                MessageBox.Show("Please select an applicant first.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"UPDATE Applicants
                                    SET FullName = @FullName,
                                        Email = @Email,
                                        Phone = @Phone,
                                        Address = @Address
                                    WHERE ApplicantID = @ID";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@ID", selectedApplicantID);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Applicant updated successfully!");

                    ClearFields();
                    LoadApplicants();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating applicant: " + ex.Message);
            }
        }

        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedApplicantID == 0)
            {
                MessageBox.Show("Please select an applicant first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this applicant?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query =
                            "DELETE FROM Applicants WHERE ApplicantID = @ID";

                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@ID", selectedApplicantID);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Applicant deleted successfully!");

                        ClearFields();
                        LoadApplicants();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting applicant: " + ex.Message);
                }
            }
        }

       
        private void ClearFields()
        {
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();

            selectedApplicantID = 0;
            dataGridView1.ClearSelection();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }


        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedApplicantID =
                    Convert.ToInt32(row.Cells["ID"].Value);

                txtFullName.Text =
                    row.Cells["Full Name"].Value?.ToString();

                txtEmail.Text =
                    row.Cells["Email"].Value?.ToString();
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void txtFullName_TextChanged(object sender, EventArgs e) { }
        private void txtAddress_TextChanged(object sender, EventArgs e) { }
    }
}
