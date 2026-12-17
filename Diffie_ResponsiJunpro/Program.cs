using Npgsql;
using NpgsqlTypes;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Diffie_ResponsiJunpro
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TrackerForm());
        }
    }

    internal abstract class TrackerBaseForm : Form
    {
        protected string ConnectionString { get; private set; }

        protected TrackerBaseForm(string connectionString)
        {
            ConnectionString = connectionString;
        }

        protected abstract void LoadProjects();
        protected abstract void LoadDevelopers();

        protected void LoadTrackerData()
        {
            LoadProjects();
            LoadDevelopers();
        }
    }

    internal sealed class TrackerForm : TrackerBaseForm
    {
        private readonly TextBox nameBox = new TextBox();
        private readonly ComboBox projectBox = new ComboBox();
        private readonly ComboBox statusBox = new ComboBox();
        private readonly TextBox featuresBox = new TextBox();
        private readonly TextBox bugsBox = new TextBox();
        private readonly DataGridView grid = new DataGridView();
        private readonly Label selectedLabel = new Label();
        private long? selectedDeveloperId;

        internal TrackerForm() : base(Form1.GetConnectionStringForTracker())
        {
            BuildInterface();
            Load += Form_Load;
        }

        private void BuildInterface()
        {
            Text = "Developer Team Performance Tracker";
            ClientSize = new Size(1120, 735);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            ForeColor = Color.Black;
            Font = new Font("Segoe UI", 9F);

            Controls.Add(new Label
            {
                Text = "DEVELOPER TEAM PERFORMANCE TRACKER",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, 16)
            });

            var developerGroup = CreateGroup("Developer Data", 25, 55);
            nameBox.BorderStyle = BorderStyle.FixedSingle;
            projectBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusBox.Items.AddRange(new object[] { "Fulltime", "Freelance" });
            statusBox.SelectedIndex = 0;
            AddField(developerGroup, "Developer Name:", nameBox, 30);
            AddField(developerGroup, "Select Project:", projectBox, 70);
            AddField(developerGroup, "Contract Status:", statusBox, 110);
            Controls.Add(developerGroup);

            var performanceGroup = CreateGroup("Performance Data", 560, 55);
            featuresBox.Text = "0";
            bugsBox.Text = "0";
            featuresBox.BorderStyle = BorderStyle.FixedSingle;
            bugsBox.BorderStyle = BorderStyle.FixedSingle;
            AddField(performanceGroup, "Features Done:", featuresBox, 50);
            AddField(performanceGroup, "Bug Count:", bugsBox, 100);
            Controls.Add(performanceGroup);

            AddButton("Add Developer", 25, AddDeveloper);
            AddButton("Update", 160, UpdateDeveloper);
            AddButton("Delete", 270, DeleteDeveloper);
            AddButton("Clear", 380, ClearForm_Click);
            AddButton("Refresh", 490, RefreshData);
            selectedLabel.Text = "Selected developer: None";
            selectedLabel.AutoSize = true;
            selectedLabel.Location = new Point(650, 246);
            Controls.Add(selectedLabel);

            Controls.Add(new Label
            {
                Text = "Team Performance List",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, 282)
            });
            grid.Location = new Point(25, 312);
            grid.Size = new Size(1055, 365);
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.Black;
            grid.DefaultCellStyle.SelectionBackColor = Color.LightGray;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
            grid.GridColor = Color.LightGray;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.CellClick += Grid_CellClick;
            Controls.Add(grid);

        }

        private static GroupBox CreateGroup(string title, int x, int y)
        {
            return new GroupBox
            {
                Text = title,
                Location = new Point(x, y),
                Size = new Size(520, 165),
                ForeColor = Color.Black,
                BackColor = Color.White
            };
        }

        private static void AddField(Control parent, string caption, Control input, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = caption,
                Location = new Point(18, y + 3),
                Size = new Size(130, 23),
                ForeColor = Color.Black
            });
            input.Location = new Point(158, y);
            input.Size = new Size(335, 25);
            input.BackColor = Color.White;
            input.ForeColor = Color.Black;
            parent.Controls.Add(input);
        }

        private void AddButton(string text, int x, EventHandler handler)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, 238),
                Size = new Size(text == "Add Developer" ? 125 : 100, 32),
                BackColor = Color.White,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderColor = Color.Gray;
            button.Click += handler;
            Controls.Add(button);
        }

        private void Form_Load(object sender, EventArgs e)
        {
            LoadTrackerData();
        }

        protected override void LoadProjects()
        {
            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                using (var command = new NpgsqlCommand("SELECT * FROM tracker_list_projects()", connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    var data = new DataTable();
                    adapter.Fill(data);
                    projectBox.DisplayMember = "project_name";
                    projectBox.ValueMember = "id_project";
                    projectBox.DataSource = data;
                    projectBox.SelectedIndex = data.Rows.Count == 0 ? -1 : 0;
                }
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        protected override void LoadDevelopers()
        {
            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                using (var command = new NpgsqlCommand("SELECT * FROM tracker_list_performance()", connection))
                using (var adapter = new NpgsqlDataAdapter(command))
                {
                    var data = new DataTable();
                    adapter.Fill(data);
                    grid.DataSource = data;
                }

                grid.Columns["id_dev"].Visible = false;
                grid.Columns["id_project"].Visible = false;
                grid.Columns["name"].HeaderText = "Name";
                grid.Columns["project"].HeaderText = "Project";
                grid.Columns["status"].HeaderText = "Status";
                grid.Columns["features"].HeaderText = "Features";
                grid.Columns["bugs"].HeaderText = "Bugs";
                grid.Columns["score"].HeaderText = "Score";
                grid.Columns["salary"].HeaderText = "Salary";
                grid.Columns["score"].DefaultCellStyle.Format = "0.##";
                grid.Columns["salary"].DefaultCellStyle.Format = "\"Rp \"#,##0";
                grid.ClearSelection();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private bool TryGetValues(out string name, out long projectId, out string status, out int features, out int bugs)
        {
            name = nameBox.Text.Trim();
            projectId = 0;
            status = statusBox.SelectedItem as string;
            features = 0;
            bugs = 0;
            if (name.Length == 0)
            {
                MessageBox.Show("Enter a developer name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (projectBox.SelectedValue == null || projectBox.SelectedValue is DataRowView)
            {
                MessageBox.Show("Select a project. Add a project row to the project table if the list is empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            projectId = Convert.ToInt64(projectBox.SelectedValue);
            if (String.IsNullOrEmpty(status))
            {
                MessageBox.Show("Select a contract status.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!Int32.TryParse(featuresBox.Text, out features) || features < 0)
            {
                MessageBox.Show("Features Done must be a nonnegative whole number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!Int32.TryParse(bugsBox.Text, out bugs) || bugs < 0)
            {
                MessageBox.Show("Bug Count must be a nonnegative whole number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void AddDeveloper(object sender, EventArgs e)
        {
            SaveDeveloper(false);
        }

        private void UpdateDeveloper(object sender, EventArgs e)
        {
            if (!selectedDeveloperId.HasValue)
            {
                MessageBox.Show("Select a developer row to update.", "Selection required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveDeveloper(true);
        }

        private void SaveDeveloper(bool update)
        {
            string name;
            string status;
            long projectId;
            int features;
            int bugs;
            if (!TryGetValues(out name, out projectId, out status, out features, out bugs))
            {
                return;
            }

            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                {
                    connection.Open();
                    const string query = @"SELECT tracker_save_developer(
                        @id_dev, @dev_name, @project_id, @contract_status, @features, @bugs)";
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        var idParameter = command.Parameters.Add("id_dev", NpgsqlDbType.Bigint);
                        idParameter.Value = update ? (object)selectedDeveloperId.Value : DBNull.Value;
                        command.Parameters.AddWithValue("dev_name", name);
                        command.Parameters.AddWithValue("project_id", projectId);
                        command.Parameters.AddWithValue("contract_status", status);
                        command.Parameters.AddWithValue("features", features);
                        command.Parameters.AddWithValue("bugs", bugs);
                        var savedId = command.ExecuteScalar();
                        if (savedId == null || savedId == DBNull.Value)
                            throw new InvalidOperationException("The database did not return the saved developer ID.");
                    }
                }
                LoadDevelopers();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void DeleteDeveloper(object sender, EventArgs e)
        {
            if (!selectedDeveloperId.HasValue)
            {
                MessageBox.Show("Select a developer row to delete.", "Selection required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Delete this developer and all project assignments?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var connection = new NpgsqlConnection(ConnectionString))
                using (var command = new NpgsqlCommand("SELECT tracker_delete_developer(@id_dev)", connection))
                {
                    command.Parameters.AddWithValue("id_dev", selectedDeveloperId.Value);
                    connection.Open();
                    if (!Convert.ToBoolean(command.ExecuteScalar()))
                        throw new InvalidOperationException("The selected developer no longer exists.");
                }
                LoadDevelopers();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            var row = grid.Rows[e.RowIndex];
            selectedDeveloperId = Convert.ToInt64(row.Cells["id_dev"].Value);
            selectedLabel.Text = "Selected developer: " + selectedDeveloperId.Value;
            nameBox.Text = Convert.ToString(row.Cells["name"].Value);
            statusBox.SelectedItem = Convert.ToString(row.Cells["status"].Value);
            featuresBox.Text = Convert.ToString(row.Cells["features"].Value);
            bugsBox.Text = Convert.ToString(row.Cells["bugs"].Value);
            var project = row.Cells["id_project"].Value;
            projectBox.SelectedValue = project == DBNull.Value ? (object)-1 : Convert.ToInt64(project);
        }

        private void ClearForm_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            selectedDeveloperId = null;
            selectedLabel.Text = "Selected developer: None";
            nameBox.Clear();
            featuresBox.Text = "0";
            bugsBox.Text = "0";
            if (projectBox.Items.Count > 0)
                projectBox.SelectedIndex = 0;
            statusBox.SelectedIndex = 0;
            grid.ClearSelection();
            nameBox.Focus();
        }

        private void RefreshData(object sender, EventArgs e)
        {
            LoadTrackerData();
        }

        private static void ShowDatabaseError(Exception ex)
        {
            MessageBox.Show("Database operation failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public partial class Form1
    {
        internal static string GetConnectionStringForTracker()
        {
            using (var settingsForm = new Form1())
            {
                return settingsForm.connString;
            }
        }
    }
}
