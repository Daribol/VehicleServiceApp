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
    public partial class frmServiceRecord : Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";

        /// <summary>
        /// Initializes a new instance of the frmServiceRecord form.
        /// </summary>
        public frmServiceRecord()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the save event for the binding navigator, validating and saving changes.
        /// </summary>
        private void serviceRecordBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.serviceRecordBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);
        }

        /// <summary>
        /// Handles the form load event, loading combo boxes and service records.
        /// </summary>
        private void frmServiceRecord_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadServiceRecords();
            serviceTypeIDComboBox.SelectedIndexChanged += serviceTypeIDComboBox_SelectedIndexChanged;
        }

        /// <summary>
        /// Loads all service records into the DataGridView.
        /// </summary>
        private void LoadServiceRecords()
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("sp_GetAllServiceRecords", con))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                serviceRecordDataGridView.DataSource = dt;
                ConfigureComboBoxColumns();
            }
        }

        /// <summary>
        /// Configures the DataGridViewComboBoxColumns for the DataGridView.
        /// </summary>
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

        /// <summary>
        /// Loads data into the combo boxes for vehicle models, service types, and mechanics.
        /// </summary>
        private void LoadComboBoxes()
        {
            using (var con = new SqlConnection(connectionString))
            {
                var daModel = new SqlDataAdapter("SELECT ModelID, Brand + ' ' + ModelName AS FullModel FROM VehicleModel", con);
                var dtModel = new DataTable();
                daModel.Fill(dtModel);
                modelIDComboBox.DataSource = dtModel;
                modelIDComboBox.DisplayMember = "FullModel";
                modelIDComboBox.ValueMember = "ModelID";
                modelIDComboBox.SelectedIndex = -1;

                var daType = new SqlDataAdapter("SELECT ServiceTypeID, Name, BasePrice FROM ServiceType", con);
                var dtType = new DataTable();
                daType.Fill(dtType);
                serviceTypeIDComboBox.DataSource = dtType;
                serviceTypeIDComboBox.DisplayMember = "Name";
                serviceTypeIDComboBox.ValueMember = "ServiceTypeID";
                serviceTypeIDComboBox.SelectedIndex = -1;

                var daMech = new SqlDataAdapter("SELECT MechanicID, FullName FROM Mechanic", con);
                var dtMech = new DataTable();
                daMech.Fill(dtMech);
                mechanicIDComboBox.DataSource = dtMech;
                mechanicIDComboBox.DisplayMember = "FullName";
                mechanicIDComboBox.ValueMember = "MechanicID";
                mechanicIDComboBox.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event for the service type combo box, updating the price.
        /// </summary>
        private void serviceTypeIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (serviceTypeIDComboBox.SelectedIndex != -1)
            {
                if (serviceTypeIDComboBox.SelectedItem is DataRowView row)
                {
                    if (row["BasePrice"] != DBNull.Value)
                    {
                        decimal basePrice = Convert.ToDecimal(row["BasePrice"]);
                        priceTextBox.Text = basePrice.ToString("0.00");
                    }
                }
            }
        }

        /// <summary>
        /// Handles the save button click event, inserting a new service record.
        /// </summary>
        private void btnSaveDetais_Click(object sender, EventArgs e)
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("sp_InsertServiceRecord", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@VehicleRegNumber", vehicleRegNumberTextBox.Text.Trim());
                cmd.Parameters.AddWithValue("@ServiceDate", serviceDateDateTimePicker.Value.Date);
                cmd.Parameters.AddWithValue("@ModelID", modelIDComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@ServiceTypeID", serviceTypeIDComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@MechanicID", mechanicIDComboBox.SelectedValue);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(priceTextBox.Text.Trim()));
                cmd.Parameters.AddWithValue("@Notes", notesTextBox.Text.Trim());

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            LoadServiceRecords();
            MessageBox.Show("Record added successfully.");
        }

        /// <summary>
        /// Retrieves the vehicle model data table.
        /// </summary>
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

        /// <summary>
        /// Handles the save button click event for the DataGridView, inserting or updating service records.
        /// </summary>
        private void btnSaveGridView_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                foreach (DataGridViewRow row in serviceRecordDataGridView.Rows)
                {
                    if (row.IsNewRow) continue;

                    string regNumber = Convert.ToString(row.Cells[1].Value);
                    if (string.IsNullOrWhiteSpace(regNumber)) continue;

                    if (!DateTime.TryParse(Convert.ToString(row.Cells[2].Value), out DateTime serviceDate))
                        continue;

                    if (!int.TryParse(Convert.ToString(row.Cells[3].Value), out int modelId)) continue;
                    if (!int.TryParse(Convert.ToString(row.Cells[4].Value), out int serviceTypeId)) continue;
                    if (!int.TryParse(Convert.ToString(row.Cells[5].Value), out int mechanicId)) continue;
                    if (!decimal.TryParse(Convert.ToString(row.Cells[6].Value), out decimal price)) continue;

                    string notes = Convert.ToString(row.Cells[7].Value);
                    object idValue = row.Cells[0].Value;

                    SqlCommand cmd;

                    if (idValue == DBNull.Value || idValue == null)
                    {
                        cmd = new SqlCommand("sp_InsertServiceRecord", con);
                        cmd.Parameters.AddWithValue("@VehicleRegNumber", regNumber);
                        cmd.Parameters.AddWithValue("@ServiceDate", serviceDate);
                        cmd.Parameters.AddWithValue("@ModelID", modelId);
                        cmd.Parameters.AddWithValue("@ServiceTypeID", serviceTypeId);
                        cmd.Parameters.AddWithValue("@MechanicID", mechanicId);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Notes", notes);
                    }
                    else
                    {
                        cmd = new SqlCommand("sp_UpdateServiceRecord", con);
                        cmd.Parameters.AddWithValue("@RecordID", Convert.ToInt32(idValue));
                        cmd.Parameters.AddWithValue("@VehicleRegNumber", regNumber);
                        cmd.Parameters.AddWithValue("@ServiceDate", serviceDate);
                        cmd.Parameters.AddWithValue("@ModelID", modelId);
                        cmd.Parameters.AddWithValue("@ServiceTypeID", serviceTypeId);
                        cmd.Parameters.AddWithValue("@MechanicID", mechanicId);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Notes", notes);
                    }

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                }

                con.Close();
            }

            LoadServiceRecords();
            MessageBox.Show("Records updated successfully.", "Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Handles the cell click event for the DataGridView, deleting a service record if requested.
        /// </summary>
        private void serviceRecordDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (serviceRecordDataGridView.Columns[e.ColumnIndex].Name == "Delete")
            {
                var idValue = serviceRecordDataGridView.Rows[e.RowIndex].Cells[0].Value;
                if (idValue == null || idValue == DBNull.Value)
                {
                    serviceRecordDataGridView.Rows.RemoveAt(e.RowIndex);
                    return;
                }

                int recordID = Convert.ToInt32(idValue);
                var confirm = MessageBox.Show("Are you sure you want to delete the entry?", "Confirm?", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand("sp_DeleteServiceRecord", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@RecordID", recordID);
                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }

                    LoadServiceRecords();
                }
            }
        }

        /// <summary>
        /// Clears all input fields and resets the form controls.
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            vehicleRegNumberTextBox.Clear();
            priceTextBox.Clear();
            notesTextBox.Clear();

            modelIDComboBox.SelectedIndex = -1;
            serviceTypeIDComboBox.SelectedIndex = -1;
            mechanicIDComboBox.SelectedIndex = -1;

            serviceDateDateTimePicker.Value = DateTime.Today;

            serviceRecordDataGridView.ClearSelection();
        }
    }
}
