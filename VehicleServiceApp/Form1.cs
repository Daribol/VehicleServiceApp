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
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
        }

        private void serviceTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frmServiceType();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mechanicToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frmMechanic();
            frm.MdiParent = this;
            frm.Show();
        }

        private void vehicleModelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frmVehicleModel();
            frm.MdiParent = this;
            frm.Show();
        }

        private void serviceTypeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var frm = new frmServiceTypeList();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mechanicToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var frm = new frmMechanicList();
            frm.MdiParent = this;
            frm.Show();
        }

        private void vehicleModelToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var frm = new frmVehicleModelList();
            frm.MdiParent = this;
            frm.Show();
        }

        private void oneParameterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frmByOneParam();
            frm.MdiParent = this;
            frm.Show();
        }

        private void moreParametersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frmByMoreParam();
            frm.MdiParent = this;
            frm.Show();
        }

        private void recordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new frmServiceRecord();
            frm.MdiParent = this;
            frm.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void mechanicToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var frm = new MasterDetails_1();
            frm.MdiParent = this;
            frm.Show();
        }

        private void serviceTypeToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var frm = new MasterDetails_2();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
