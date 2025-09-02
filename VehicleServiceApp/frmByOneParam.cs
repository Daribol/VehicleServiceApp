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
    public partial class frmByOneParam : Form
    {
        private string connectionString = "Data Source=DESKTOP-32PDDV2;Initial Catalog=VehicleServiceDB;Integrated Security=True;TrustServerCertificate=True";

        public frmByOneParam()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Saves changes to the service record data source.
        /// </summary>
        private void serviceRecordBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.serviceRecordBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);
        }

        /// <summary>
        /// Loads service record data when the form is loaded.
        /// </summary>
        private void frmByOneParam_Load(object sender, EventArgs e)
        {
            this.serviceRecordTableAdapter.Fill(this.vehicleServiceDBDataSet.ServiceRecord);
        }

        /// <summary>
        /// Searches for service records based on the entered keyword and updates the data grid view.
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtValue.Text.Trim();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Please enter a search term.");
                return;
            }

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
                    WHERE
                        sr.VehicleRegNumber LIKE @kw OR
                        vm.Brand LIKE @kw OR
                        vm.ModelName LIKE @kw OR
                        st.Name LIKE @kw OR
                        m.FullName LIKE @kw OR
                        sr.Notes LIKE @kw
                ", con))
            {
                cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                serviceRecordDataGridView.DataSource = dt;
            }

            HideTechnicalColumns();
        }

        /// <summary>
        /// Hides technical columns in the data grid view and adjusts column sizing.
        /// </summary>
        private void HideTechnicalColumns()
        {
            string[] hiddenCols = { "RecordID", "ModelID", "ServiceTypeID", "MechanicID" };
            foreach (string col in hiddenCols)
            {
                if (serviceRecordDataGridView.Columns.Contains(col))
                    serviceRecordDataGridView.Columns[col].Visible = false;
            }

            serviceRecordDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        /// <summary>
        /// Initiates a search when the Enter key is pressed in the search textbox.
        /// </summary>
        private void txtValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnSearch.PerformClick();
        }

        /// <summary>
        /// Exports the data grid view content to an Excel file.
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
