using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RecruitmentManagementSystem
{
    public partial class JobVacancyForm : Form
    {
        string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=RecruitmentDB;Integrated Security=True;TrustServerCertificate=True";

        int selectedJobID = 0;

        public JobVacancyForm()
        {
            InitializeComponent();

            this.Load += JobVacancyForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvJobs.CellClick += dgvJobs_CellClick;
            btnRequirements.Click += btnManageRequirements_Click;
        }

        // Inig abli sa Job Vacancy Form
        private void JobVacancyForm_Load(object sender, EventArgs e)
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Open");
            cmbStatus.Items.Add("Closed");
            cmbStatus.Items.Add("On Hold");
            cmbStatus.SelectedIndex = 0;

            LoadDepartments();
            LoadJobs();
        }

        // Pagkuha sa departments gikan sa database
        private void LoadDepartments()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT DepartmentID, DepartmentName FROM Departments";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        cmbDepartment.DataSource = table;
                        cmbDepartment.DisplayMember = "DepartmentName";
                        cmbDepartment.ValueMember = "DepartmentID";
                        cmbDepartment.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading departments: " + ex.Message);
            }
        }

        // Pagpakita sa tanang job vacancies
        private void LoadJobs()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT j.JobID, j.JobTitle, d.DepartmentName,
                                     j.JobDescription, j.Requirements, j.Salary,
                                     j.DatePosted, j.JobStatus
                                     FROM JobVacancies j
                                     INNER JOIN Departments d
                                     ON j.DepartmentID = d.DepartmentID
                                     ORDER BY j.JobID DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        dgvJobs.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading job vacancies: " + ex.Message);
            }
        }

        // Pag-check kung kompleto ug valid ang inputs
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtJobTitle.Text))
            {
                MessageBox.Show("Please enter a Job Title.");
                txtJobTitle.Focus();
                return false;
            }

            if (cmbDepartment.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Department.");
                cmbDepartment.Focus();
                return false;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Status.");
                cmbStatus.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtSalary.Text))
            {
                decimal salary;

                if (!decimal.TryParse(txtSalary.Text, out salary) || salary < 0)
                {
                    MessageBox.Show("Please enter a valid Salary.");
                    txtSalary.Focus();
                    return false;
                }
            }

            return true;
        }

        // Pagkuha sa salary value
        private object GetSalary()
        {
            if (string.IsNullOrWhiteSpace(txtSalary.Text))
                return DBNull.Value;

            return Convert.ToDecimal(txtSalary.Text);
        }

        // Pagdugang ug bag-ong job vacancy
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"INSERT INTO JobVacancies
                                     (JobTitle, DepartmentID, JobDescription,
                                     Requirements, Salary, JobStatus)
                                     VALUES
                                     (@JobTitle, @DepartmentID, @Description,
                                     @Requirements, @Salary, @Status)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@JobTitle", txtJobTitle.Text.Trim());
                        command.Parameters.AddWithValue("@DepartmentID", cmbDepartment.SelectedValue);
                        command.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                        command.Parameters.AddWithValue("@Requirements", txtRequirements.Text.Trim());
                        command.Parameters.AddWithValue("@Salary", GetSalary());
                        command.Parameters.AddWithValue("@Status", cmbStatus.Text);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Job vacancy successfully added!");
                LoadJobs();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding job vacancy: " + ex.Message);
            }
        }

        // Pag-update sa napiling job vacancy
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedJobID == 0)
            {
                MessageBox.Show("Please select a job vacancy to update.");
                return;
            }

            if (!ValidateInputs())
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"UPDATE JobVacancies SET
                                     JobTitle = @JobTitle,
                                     DepartmentID = @DepartmentID,
                                     JobDescription = @Description,
                                     Requirements = @Requirements,
                                     Salary = @Salary,
                                     JobStatus = @Status
                                     WHERE JobID = @JobID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@JobTitle", txtJobTitle.Text.Trim());
                        command.Parameters.AddWithValue("@DepartmentID", cmbDepartment.SelectedValue);
                        command.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                        command.Parameters.AddWithValue("@Requirements", txtRequirements.Text.Trim());
                        command.Parameters.AddWithValue("@Salary", GetSalary());
                        command.Parameters.AddWithValue("@Status", cmbStatus.Text);
                        command.Parameters.AddWithValue("@JobID", selectedJobID);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Job vacancy successfully updated!");
                LoadJobs();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating job vacancy: " + ex.Message);
            }
        }

        // Pag-delete sa napiling job vacancy
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedJobID == 0)
            {
                MessageBox.Show("Please select a job vacancy to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this job vacancy?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "DELETE FROM JobVacancies WHERE JobID = @JobID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@JobID", selectedJobID);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Job vacancy successfully deleted!");
                LoadJobs();
                ClearFields();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("This job vacancy cannot be deleted because it may still be used in the Applications table.\n\n" + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting job vacancy: " + ex.Message);
            }
        }

        // Paglimpyo sa tanang input fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedJobID = 0;

            txtJobTitle.Clear();
            txtDescription.Clear();
            txtRequirements.Clear();
            txtSalary.Clear();
            txtSearch.Clear();

            cmbDepartment.SelectedIndex = -1;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            dgvJobs.ClearSelection();
            txtJobTitle.Focus();
        }

        // Pag-search sa job vacancies
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"SELECT j.JobID, j.JobTitle, d.DepartmentName,
                                     j.JobDescription, j.Requirements, j.Salary,
                                     j.DatePosted, j.JobStatus
                                     FROM JobVacancies j
                                     INNER JOIN Departments d
                                     ON j.DepartmentID = d.DepartmentID
                                     WHERE j.JobTitle LIKE @Search
                                     OR d.DepartmentName LIKE @Search
                                     OR j.JobStatus LIKE @Search
                                     ORDER BY j.JobID DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Search", "%" + txtSearch.Text.Trim() + "%");

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            dgvJobs.DataSource = table;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching job vacancies: " + ex.Message);
            }
        }

        // Pagpili sa row aron ma-edit ang job vacancy
        private void dgvJobs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvJobs.Rows[e.RowIndex];

            selectedJobID = Convert.ToInt32(row.Cells["JobID"].Value);

            txtJobTitle.Text = row.Cells["JobTitle"].Value.ToString();

            string departmentName = row.Cells["DepartmentName"].Value.ToString();
            cmbDepartment.SelectedIndex = cmbDepartment.FindStringExact(departmentName);

            txtDescription.Text = row.Cells["JobDescription"].Value == DBNull.Value
                ? ""
                : row.Cells["JobDescription"].Value.ToString();

            txtRequirements.Text = row.Cells["Requirements"].Value == DBNull.Value
                ? ""
                : row.Cells["Requirements"].Value.ToString();

            txtSalary.Text = row.Cells["Salary"].Value == DBNull.Value
                ? ""
                : row.Cells["Salary"].Value.ToString();

            cmbStatus.Text = row.Cells["JobStatus"].Value.ToString();
        }

        // Pag-abli sa Job Requirements Form
        private void btnManageRequirements_Click(object sender, EventArgs e)
        {
            RequirementsForm requirementsForm = new RequirementsForm();

            requirementsForm.FormClosed += (s, args) => this.Show();

            requirementsForm.Show();
            this.Hide();
        }
    }
}