using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace Diffie_ResponsiJunpro
{
    public partial class Form1 : Form // Inheritance
    {
        private NpgsqlConnection conn;
        private string connString = "Host=localhost;Port=5432;Username=postgres;Password=postgres;Database=JunproDiffie";
        private string sql = "";
        private NpgsqlCommand cmd;
        private DataTable dt;
        public Form1()
        {
            InitializeComponent();
        }

        private void EstablishConn(string connstring) // Polymorphism (method overloading)
        {
            try
            {
                this.connString = connstring;
                conn = new NpgsqlConnection(connString);

                // Test connection
                conn.Open();
                MessageBox.Show("Connection to PostgreSQL is successful!", "Connection Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to connect to PostgreSQL! Error: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EstablishConn() // Polymorphism (method overloading)
        {
            MessageBox.Show("Connection to PostgreSQL is success", "Initializing Connection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            EstablishConn();
            EstablishConn(connString);
            LoadProject();
            LoadData();
        }

        private void LoadProject()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT id_project, project_name FROM project";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        comboBox1.DisplayMember = "project_name";
                        comboBox1.ValueMember = "id_project";
                        comboBox1.DataSource = dt; 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void LoadData()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();
                    sql = "SELECT * FROM kr_select()";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgv_karyawan.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btn_Insert_Click(object sender, EventArgs e)
        {
            try
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();
                sql = "SELECT kr_insert(@nama, @id_dep)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nama", textBox1.Text);
                cmd.Parameters.AddWithValue("@id_dep", comboBox1.SelectedValue.ToString());
                if ((int)cmd.ExecuteScalar() == 1)
                {
                    MessageBox.Show("Data added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (lbl_KaryawanTerpilih.Text == "")
            {
                MessageBox.Show("Select the data to edit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn = new NpgsqlConnection(connString);
                conn.Open();
                sql = "SELECT kr_update(@id_karyawan, @nama, @id_dep)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id_karyawan", lbl_KaryawanTerpilih.Text);
                cmd.Parameters.AddWithValue("@nama", textBox1.Text);
                cmd.Parameters.AddWithValue("@id_dep", comboBox1.SelectedValue.ToString());
                if ((int)cmd.ExecuteScalar() == 1)
                {
                    MessageBox.Show("Data updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_karyawan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                lbl_KaryawanTerpilih.Text = dgv_karyawan.Rows[e.RowIndex].Cells["_id_karyawan"].Value.ToString();
                textBox1.Text = dgv_karyawan.Rows[e.RowIndex].Cells["_nama"].Value.ToString();
                comboBox1.SelectedValue = dgv_karyawan.Rows[e.RowIndex].Cells["_id_dep"].Value.ToString();
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (lbl_KaryawanTerpilih.Text == "")
            {
                MessageBox.Show("Select the data to delete!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this data?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        sql = "SELECT kr_delete(@id_karyawan)";
                        using (var cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@id_karyawan", lbl_KaryawanTerpilih.Text);

                            var result = (int)cmd.ExecuteScalar();
                            if (result == 1)
                            {
                                MessageBox.Show("Data deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                LoadData();
                            }
                            else
                            {
                                MessageBox.Show("Failed to delete data!", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
