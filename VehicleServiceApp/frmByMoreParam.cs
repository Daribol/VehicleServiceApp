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
using Excel = Microsoft.Office.Interop.Excel;


namespace VehicleServiceApp
{
    public partial class frmByMoreParam : Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";
        private BindingSource bs = new BindingSource();
        private DataTable allRecords = new DataTable();

        public frmByMoreParam()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the save operation for the service record binding navigator.
        /// </summary>
        private void serviceRecordBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.serviceRecordBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);
        }

        /// <summary>
        /// Loads mechanics, service types, and all records on form load. Sets default date range.
        /// </summary>
        private void frmByMoreParam_Load(object sender, EventArgs e)
        {
            LoadMechanics();
            LoadServiceTypes();
            LoadAllRecords();
            dtFrom.Value = DateTime.Today.AddMonths(-1);
            dtTo.Value = DateTime.Today;
        }

        /// <summary>
        /// Loads mechanics from the database and binds them to the mechanic ComboBox.
        /// </summary>
        private void LoadMechanics()
        {
            using (var da = new SqlDataAdapter("SELECT MechanicID, FullName FROM Mechanic", connectionString))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbMechanic.DataSource = dt;
                cbMechanic.DisplayMember = "FullName";
                cbMechanic.ValueMember = "MechanicID";
                cbMechanic.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Loads service types from the database and binds them to the service type ComboBox.
        /// </summary>
        private void LoadServiceTypes()
        {
            using (var da = new SqlDataAdapter("SELECT ServiceTypeID, Name FROM ServiceType", connectionString))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cbServiceType.DataSource = dt;
                cbServiceType.DisplayMember = "Name";
                cbServiceType.ValueMember = "ServiceTypeID";
                cbServiceType.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Loads all service records from the database and binds them to the DataGridView.
        /// </summary>
        private void LoadAllRecords()
        {
            using (var con = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(@"
                    SELECT 
                        sr.RecordID,
                        sr.VehicleRegNumber,
                        sr.ServiceDate,
                        sr.ModelID,
                        sr.ServiceTypeID,
                        sr.MechanicID,
                        vm.Brand + ' ' + vm.ModelName AS VehicleModel,
                        st.Name AS ServiceType,
                        m.FullName AS Mechanic,
                        sr.Price,
                        sr.Notes
                    FROM ServiceRecord sr
                    JOIN VehicleModel vm ON sr.ModelID = vm.ModelID
                    JOIN ServiceType st ON sr.ServiceTypeID = st.ServiceTypeID
                    JOIN Mechanic m ON sr.MechanicID = m.MechanicID
                ", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(allRecords);
                bs.DataSource = allRecords;
                serviceRecordDataGridView.DataSource = bs;
                foreach (string col in new[] { "RecordID", "ModelID", "ServiceTypeID", "MechanicID" })
                    if (serviceRecordDataGridView.Columns.Contains(col))
                        serviceRecordDataGridView.Columns[col].Visible = false;
            }
        }

        /// <summary>
        /// Applies filters to the BindingSource based on user input for registration number, mechanic, service type, and date range.
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            StringBuilder sb = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(txtRegNumber.Text))
            {
                sb.AppendFormat("VehicleRegNumber LIKE '%{0}%'", txtRegNumber.Text.Trim());
            }
            if (cbMechanic.SelectedIndex != -1)
            {
                if (sb.Length > 0) sb.Append(" AND ");
                sb.AppendFormat("MechanicID = {0}", cbMechanic.SelectedValue);
            }
            if (cbServiceType.SelectedIndex != -1)
            {
                if (sb.Length > 0) sb.Append(" AND ");
                sb.AppendFormat("ServiceTypeID = {0}", cbServiceType.SelectedValue);
            }
            if (sb.Length > 0) sb.Append(" AND ");
            sb.AppendFormat("ServiceDate >= #{0}# AND ServiceDate <= #{1}#",
                dtFrom.Value.ToString("MM/dd/yyyy"),
                dtTo.Value.ToString("MM/dd/yyyy")
            );
            bs.Filter = sb.ToString();
        }

        /// <summary>
        /// Clears all filters and resets the search controls to their default values.
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            bs.Filter = null;
            txtRegNumber.Clear();
            cbMechanic.SelectedIndex = -1;
            cbServiceType.SelectedIndex = -1;
            dtFrom.Value = DateTime.Today.AddMonths(-1);
            dtTo.Value = DateTime.Today;
            serviceRecordDataGridView.ClearSelection();
        }

        /// <summary>
        /// Exports the data displayed in the DataGridView to an Excel file.
        /// </summary>
        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (serviceRecordDataGridView.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.");
                return;
            }
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Title = "Save Excel File",
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = "VehicleService.xlsx"
            };
            if (saveDialog.ShowDialog() != DialogResult.OK)
                return;
            string filePath = saveDialog.FileName;
            Excel.Application excelApp = new Excel.Application();
            Excel.Workbook workbook = excelApp.Workbooks.Add();
            Excel._Worksheet worksheet = workbook.Sheets[1];
            try
            {
                int colIndex = 0;
                for (int i = 0; i < serviceRecordDataGridView.Columns.Count; i++)
                {
                    if (serviceRecordDataGridView.Columns[i].Visible)
                    {
                        colIndex++;
                        worksheet.Cells[1, colIndex] = serviceRecordDataGridView.Columns[i].HeaderText;
                    }
                }
                for (int i = 0; i < serviceRecordDataGridView.Rows.Count; i++)
                {
                    colIndex = 0;
                    for (int j = 0; j < serviceRecordDataGridView.Columns.Count; j++)
                    {
                        if (serviceRecordDataGridView.Columns[j].Visible)
                        {
                            colIndex++;
                            var value = serviceRecordDataGridView.Rows[i].Cells[j].Value;
                            worksheet.Cells[i + 2, colIndex] = value?.ToString() ?? "";
                        }
                    }
                }
                workbook.SaveAs(filePath);
                workbook.Close(false);
                excelApp.Quit();
                MessageBox.Show("Excel file saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting to Excel: " + ex.Message);
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
            }
        }
    }
}
