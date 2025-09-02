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
    public partial class Form2: Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";

        public Form2()
        {
            InitializeComponent();
        }

        private void serviceTypeBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.serviceTypeBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);

        }
        
        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'vehicleServiceDBDataSet.VehicleModel' table. You can move, or remove it, as needed.
            this.vehicleModelTableAdapter.Fill(this.vehicleServiceDBDataSet.VehicleModel);
            // TODO: This line of code loads data into the 'vehicleServiceDBDataSet.Mechanic' table. You can move, or remove it, as needed.
            this.mechanicTableAdapter.Fill(this.vehicleServiceDBDataSet.Mechanic);
            // TODO: This line of code loads data into the 'vehicleServiceDBDataSet.ServiceRecord' table. You can move, or remove it, as needed.
            this.serviceRecordTableAdapter.Fill(this.vehicleServiceDBDataSet.ServiceRecord);
            // TODO: This line of code loads data into the 'vehicleServiceDBDataSet.ServiceType' table. You can move, or remove it, as needed.
            this.serviceTypeTableAdapter.Fill(this.vehicleServiceDBDataSet.ServiceType);
            ConfigureComboBoxColumns();
        }
        private void ConfigureComboBoxColumns()
        {
            var modelCol = (DataGridViewComboBoxColumn)serviceRecordDataGridView.Columns["ModelID"];
            modelCol.DataSource = GetVehicleModelTable();
            modelCol.DisplayMember = "FullModel";
            modelCol.ValueMember = "ModelID";
            modelCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;

            var serviceCol = (DataGridViewComboBoxColumn)serviceRecordDataGridView.Columns["ServiceTypeID"];
            serviceCol.DataSource = GetServiceTypeTable();
            serviceCol.DisplayMember = "Name";
            serviceCol.ValueMember = "ServiceTypeID";
            serviceCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;

            var mechCol = (DataGridViewComboBoxColumn)serviceRecordDataGridView.Columns["MechanicID"];
            mechCol.DataSource = GetMechanicTable();
            mechCol.DisplayMember = "FullName";
            mechCol.ValueMember = "MechanicID";
            mechCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
        }

        private DataTable GetVehicleModelTable()
        {
            var dt = new DataTable();
            using (var da = new SqlDataAdapter("SELECT ModelID, Brand + ' ' + ModelName AS FullModel FROM VehicleModel", connectionString))
            {
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Retrieves the service type data table.
        /// </summary>
        private DataTable GetServiceTypeTable()
        {
            var dt = new DataTable();
            using (var da = new SqlDataAdapter("SELECT ServiceTypeID, Name FROM ServiceType", connectionString))
            {
                da.Fill(dt);
            }
            return dt;
        }

        /// <summary>
        /// Retrieves the mechanic data table.
        /// </summary>
        private DataTable GetMechanicTable()
        {
            var dt = new DataTable();
            using (var da = new SqlDataAdapter("SELECT MechanicID, FullName FROM Mechanic", connectionString))
            {
                da.Fill(dt);
            }
            return dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("sp_InsertServiceRecord", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", nameTextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(basePriceTextBox.Text.Trim()));

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            MessageBox.Show("Record added successfully.");
        }
    }
}
