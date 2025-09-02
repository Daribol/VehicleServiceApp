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
    public partial class frmVehicleModel : Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";

        public frmVehicleModel()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the save event for the vehicle model binding navigator and updates the dataset.
        /// </summary>
        private void vehicleModelBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.vehicleModelBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);
        }

        /// <summary>
        /// Handles the click event for the Save button, validates input, inserts a new vehicle model into the database, and clears the input fields.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            string brand = brandTextBox.Text.Trim();
            string model = modelNameTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model))
            {
                MessageBox.Show("Please enter valid values ​​for make and model..");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_InsertVehicleModel", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Brand", brand);
                cmd.Parameters.AddWithValue("@ModelName", model);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            brandTextBox.Clear();
            modelNameTextBox.Clear();

            MessageBox.Show("Model added successfully.");
        }
    }
}
