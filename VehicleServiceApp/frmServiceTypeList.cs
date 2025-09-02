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
using System.Xml.Linq;

namespace VehicleServiceApp
{
    public partial class frmServiceTypeList : Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";

        /// <summary>
        /// Initializes a new instance of the frmServiceTypeList form.
        /// </summary>
        public frmServiceTypeList()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the save event for the service type binding navigator.
        /// </summary>
        private void serviceTypeBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.serviceTypeBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);
        }

        /// <summary>
        /// Handles the form load event and loads data into the grid.
        /// </summary>
        private void frmServiceTypeList_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        /// <summary>
        /// Loads all service types from the database and binds them to the DataGridView.
        /// </summary>
        private void LoadData()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllServiceTypes", conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                adapter.Fill(dt);
            }

            serviceTypeDataGridView.DataSource = dt;
        }

        /// <summary>
        /// Handles cell click events in the DataGridView, including deleting a service type.
        /// </summary>
        private void serviceTypeDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (serviceTypeDataGridView.Columns[e.ColumnIndex].Name == "Delete")
            {
                DataGridViewRow row = serviceTypeDataGridView.Rows[e.RowIndex];
                var idValue = row.Cells[0].Value;

                if (idValue == null || idValue == DBNull.Value)
                {
                    serviceTypeDataGridView.Rows.RemoveAt(e.RowIndex);
                    return;
                }

                int id = Convert.ToInt32(idValue);

                var confirm = MessageBox.Show("Are you sure you want to delete this line?", "Confirm?", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand("sp_DeleteServiceType", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ServiceTypeID", id);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                    LoadData();
                }
            }
        }

        /// <summary>
        /// Handles the save button click event, inserting or updating service types in the database.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                foreach (DataGridViewRow row in serviceTypeDataGridView.Rows)
                {
                    if (row.IsNewRow) continue;

                    string name = Convert.ToString(row.Cells[1].Value);
                    if (string.IsNullOrWhiteSpace(name)) continue;

                    if (!decimal.TryParse(Convert.ToString(row.Cells[2].Value), out decimal price))
                        continue;

                    object idValue = row.Cells[0].Value;
                    SqlCommand cmd;

                    if (idValue == DBNull.Value || idValue == null)
                    {
                        cmd = new SqlCommand("sp_InsertServiceType", con);
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@BasePrice", price);
                    }
                    else
                    {
                        cmd = new SqlCommand("sp_UpdateServiceType", con);
                        cmd.Parameters.AddWithValue("@ServiceTypeID", Convert.ToInt32(idValue));
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@BasePrice", price);
                    }

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                }

                con.Close();
            }
            LoadData();
            MessageBox.Show("Records updated successfully.", "Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
