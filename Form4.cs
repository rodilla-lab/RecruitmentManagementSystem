using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RecruitmentManagementSystem
{
    public partial class RequirementsForm : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=RecruitmentDB;Integrated Security=True;TrustServerCertificate=True";

        public RequirementsForm()
        {
            InitializeComponent();

            this.Load += RequirementsForm_Load;
            cmbJob.SelectedIndexChanged += cmbJob_SelectedIndexChanged;
            btnUpdate.Click += btnUpdate_Click;
            btnClear.Click += btnClear_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvRequirements.CellClick += dgvRequirements_CellClick;
        }

        // Inig abli sa Requirements Form
        private void RequirementsForm_Load(object sender, EventArgs e)
        {
            LoadJobVacancies();
            LoadRequirements();
        }

        // Pagkuha sa job vacancies gikan sa database
        private void LoadJobVacancies()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT JobID, JobTitle FROM JobVacancies ORDER BY JobTitle";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbJob.DataSource = null;
                        cmbJob.DataSource = table;
                        cmbJob.DisplayMember = "JobTitle";
                        cmbJob.ValueMember = "JobID";
                        cmbJob.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading job vacancies: " + ex.Message);
            }
        }

        // Pagpakita sa requirements sa DataGridView
        private void LoadRequirements()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT j.JobID, j.JobTitle, d.DepartmentName,
                                     j.Requirements, j.JobStatus
                                     FROM JobVacancies j
                                     INNER JOIN Departments d
                                     ON j.DepartmentID = d.DepartmentID
                                     ORDER BY j.JobID DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dgvRequirements.DataSource = table;

                        if (dgvRequirements.Columns["JobID"] != null)
                        {
                            dgvRequirements.Columns["JobID"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requirements: " + ex.Message);
            }
        }

        // Pagpakita sa requirements base sa napiling job vacancy
        private void cmbJob_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbJob.SelectedValue == null || !(cmbJob.SelectedValue is int))
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT Requirements FROM JobVacancies WHERE JobID = @JobID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@JobID", cmbJob.SelectedValue);

                        object result = command.ExecuteScalar();

                        txtRequirements.Text = result == null || result == DBNull.Value
                            ? ""
                            : result.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading job requirements: " + ex.Message);
            }
        }

        // Pag-update sa requirements sa napiling job vacancy
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cmbJob.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a job vacancy.");
                cmbJob.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRequirements.Text))
            {
                MessageBox.Show("Please enter the job requirements.");
                txtRequirements.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"UPDATE JobVacancies
                                     SET Requirements = @Requirements
                                     WHERE JobID = @JobID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Requirements", txtRequirements.Text.Trim());
                        command.Parameters.AddWithValue("@JobID", cmbJob.SelectedValue);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Job requirements successfully updated!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadRequirements();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating requirements: " + ex.Message);
            }
        }

        // Paglimpyo sa input fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            cmbJob.SelectedIndex = -1;
            txtRequirements.Clear();
            txtSearch.Clear();

            dgvRequirements.ClearSelection();

            cmbJob.Focus();
        }

        // Pag-search sa job title, department, ug requirements
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT j.JobID, j.JobTitle, d.DepartmentName,
                                     j.Requirements, j.JobStatus
                                     FROM JobVacancies j
                                     INNER JOIN Departments d
                                     ON j.DepartmentID = d.DepartmentID
                                     WHERE j.JobTitle LIKE @Search
                                     OR d.DepartmentName LIKE @Search
                                     OR j.Requirements LIKE @Search
                                     OR j.JobStatus LIKE @Search
                                     ORDER BY j.JobID DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Search", "%" + txtSearch.Text.Trim() + "%");

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            dgvRequirements.DataSource = table;

                            if (dgvRequirements.Columns["JobID"] != null)
                            {
                                dgvRequirements.Columns["JobID"].Visible = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching requirements: " + ex.Message);
            }
        }

        // Pagpili sa row aron makita ang job requirements
        private void dgvRequirements_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvRequirements.Rows[e.RowIndex];

            int jobID = Convert.ToInt32(row.Cells["JobID"].Value);

            cmbJob.SelectedValue = jobID;

            txtRequirements.Text = row.Cells["Requirements"].Value == DBNull.Value
                ? ""
                : row.Cells["Requirements"].Value.ToString();
        }
    }
}