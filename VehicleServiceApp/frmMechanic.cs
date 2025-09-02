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
    public partial class frmMechanic : Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";

        public frmMechanic()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the save event for the mechanic binding navigator, validating and saving changes to the dataset.
        /// </summary>
        private void mechanicBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.mechanicBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);
        }

        /// <summary>
        /// Handles the click event for the Save button, validates input, and inserts a new mechanic into the database.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = fullNameTextBox.Text.Trim();
            if (!int.TryParse(experienceYearsTextBox.Text.Trim(), out int experience))
            {
                MessageBox.Show("Please enter a valid number of years of experience.");
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Name cannot be empty.");
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_InsertMechanic", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@ExperienceYears", experience);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            fullNameTextBox.Clear();
            experienceYearsTextBox.Clear();
            MessageBox.Show("Mechanic added successfully.");
        }
    }
}
