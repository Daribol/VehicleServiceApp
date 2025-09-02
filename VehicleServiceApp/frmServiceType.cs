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
    public partial class frmServiceType : Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";
        public frmServiceType()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the save event for the service type binding navigator and updates the dataset.
        /// </summary>
        private void serviceTypeBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.serviceTypeBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);
        }

        /// <summary>
        /// Handles the save button click event, inserts a new service type into the database, and clears input fields.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();
            string priceText = basePriceTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Service name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price))
            {
                MessageBox.Show("Please enter a valid base price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_InsertServiceType", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@BasePrice", price);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }

                ClearInputs();
                MessageBox.Show("Service type added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while saving: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Clears the input fields for name and base price.
        /// </summary>
        private void ClearInputs()
        {
            nameTextBox.Text = "";
            basePriceTextBox.Text = "";
        }
    }
}
