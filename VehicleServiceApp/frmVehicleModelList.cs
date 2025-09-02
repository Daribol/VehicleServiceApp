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
    public partial class frmVehicleModelList : Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";

        /// <summary>
        /// Initializes a new instance of the frmVehicleModelList form.
        /// </summary>
        public frmVehicleModelList()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the save event for the vehicle model binding navigator.
        /// </summary>
        private void vehicleModelBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.vehicleModelBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);
        }

        /// <summary>
        /// Handles the form load event and loads vehicle model data.
        /// </summary>
        private void frmVehicleModelList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        /// <summary>
        /// Loads all vehicle model data from the database and binds it to the DataGridView.
        /// </summary>
        private void LoadData()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllVehicleModels", conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                adapter.Fill(dt);
            }

            vehicleModelDataGridView.DataSource = dt;
        }

        /// <summary>
        /// Handles cell click events in the DataGridView, including delete operations.
        /// </summary>
        private void vehicleModelDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (vehicleModelDataGridView.Columns[e.ColumnIndex].Name == "Delete")
            {
                var row = vehicleModelDataGridView.Rows[e.RowIndex];
                var idValue = row.Cells[0].Value;

                if (idValue == null || idValue == DBNull.Value)
                {
                    vehicleModelDataGridView.Rows.RemoveAt(e.RowIndex);
                    return;
                }

                int id = Convert.ToInt32(idValue);
                var confirm = MessageBox.Show("Are you sure you want to delete this line?", "Confirm?", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand("sp_DeleteVehicleModel", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ModelID", id);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    LoadData();
                }
            }
        }

        /// <summary>
        /// Handles the save button click event to insert or update vehicle model records in the database.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                foreach (DataGridViewRow row in vehicleModelDataGridView.Rows)
                {
                    if (row.IsNewRow) continue;

                    string brand = Convert.ToString(row.Cells[1].Value);
                    string modelName = Convert.ToString(row.Cells[2].Value);

                    if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(modelName))
                        continue;

                    object idValue = row.Cells[0].Value;
                    SqlCommand cmd;

                    if (idValue == DBNull.Value || idValue == null)
                    {
                        cmd = new SqlCommand("sp_InsertVehicleModel", con);
                        cmd.Parameters.AddWithValue("@Brand", brand);
                        cmd.Parameters.AddWithValue("@ModelName", modelName);
                    }
                    else
                    {
                        cmd = new SqlCommand("sp_UpdateVehicleModel", con);
                        cmd.Parameters.AddWithValue("@ModelID", Convert.ToInt32(idValue));
                        cmd.Parameters.AddWithValue("@Brand", brand);
                        cmd.Parameters.AddWithValue("@ModelName", modelName);
                    }

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                }

                con.Close();
            }

            LoadData();
            MessageBox.Show("The models have been saved successfully.", "Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
