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
    public partial class MasterDetails_1 : Form
    {
        public MasterDetails_1()
        {
            InitializeComponent();
        }

        private void mechanicBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.mechanicBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);

        }

        private void MasterDetails_1_Load(object sender, EventArgs e)
        {
            this.vehicleModelTableAdapter.Fill(this.vehicleServiceDBDataSet.VehicleModel);
            this.serviceTypeTableAdapter.Fill(this.vehicleServiceDBDataSet.ServiceType);
            this.serviceRecordTableAdapter.Fill(this.vehicleServiceDBDataSet.ServiceRecord);
            this.mechanicTableAdapter.Fill(this.vehicleServiceDBDataSet.Mechanic);
        }
    }
}
