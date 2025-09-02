using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VehicleServiceApp
{
    public partial class MasterDetails_2: Form
    {
        public MasterDetails_2()
        {
            InitializeComponent();
        }

        private void serviceTypeBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.serviceTypeBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.vehicleServiceDBDataSet);

        }

        private void MasterDetails_2_Load(object sender, EventArgs e)
        {
            this.mechanicTableAdapter.Fill(this.vehicleServiceDBDataSet.Mechanic);
            this.vehicleModelTableAdapter.Fill(this.vehicleServiceDBDataSet.VehicleModel);
            this.serviceRecordTableAdapter.Fill(this.vehicleServiceDBDataSet.ServiceRecord);
            this.serviceTypeTableAdapter.Fill(this.vehicleServiceDBDataSet.ServiceType);
        }
    }
}
