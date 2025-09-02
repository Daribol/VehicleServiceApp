using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VehicleServiceApp
{
    public partial class frmMechanicList : Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";
        public frmMechanicList()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the save operation for the mechanic binding navigator.
        /// </summary>
        private void mechanicBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.mechanicBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);
        }

        /// <summary>
        /// Loads mechanic data when the form is loaded.
        /// </summary>
        private void frmMechanicList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        /// <summary>
        /// Loads all mechanics from the database and binds them to the DataGridView.
        /// </summary>
        private void LoadData()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllMechanics", conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                adapter.Fill(dt);
            }

            mechanicDataGridView.DataSource = dt;
        }

        /// <summary>
        /// Handles cell click events in the DataGridView, including deleting a mechanic.
        /// </summary>
        private void mechanicDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (mechanicDataGridView.Columns[e.ColumnIndex].Name == "Delete")
            {
                DataGridViewRow row = mechanicDataGridView.Rows[e.RowIndex];
                var idValue = row.Cells[0].Value;

                if (idValue == null || idValue == DBNull.Value)
                {
                    mechanicDataGridView.Rows.RemoveAt(e.RowIndex);
                    return;
                }

                int id = Convert.ToInt32(idValue);

                var confirm = MessageBox.Show("Are you sure you want to delete this mechanic?", "Confirm?", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand("sp_DeleteMechanic", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MechanicID", id);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                    LoadData();
                }
            }
        }

        /// <summary>
        /// Saves changes made in the DataGridView to the database, including insert and update operations.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                foreach (DataGridViewRow row in mechanicDataGridView.Rows)
                {
                    if (row.IsNewRow) continue;

                    string name = Convert.ToString(row.Cells[1].Value);
                    if (string.IsNullOrWhiteSpace(name)) continue;

                    if (!int.TryParse(Convert.ToString(row.Cells[2].Value), out int years))
                        continue;

                    object idValue = row.Cells[0].Value;
                    SqlCommand cmd;

                    if (idValue == DBNull.Value || idValue == null)
                    {
                        cmd = new SqlCommand("sp_InsertMechanic", con);
                        cmd.Parameters.AddWithValue("@FullName", name);
                        cmd.Parameters.AddWithValue("@ExperienceYears", years);
                    }
                    else
                    {
                        cmd = new SqlCommand("sp_UpdateMechanic", con);
                        cmd.Parameters.AddWithValue("@MechanicID", Convert.ToInt32(idValue));
                        cmd.Parameters.AddWithValue("@FullName", name);
                        cmd.Parameters.AddWithValue("@ExperienceYears", years);
                    }

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                }

                con.Close();
            }

            LoadData();
            MessageBox.Show("The mechanics have been successfully updated.", "Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
