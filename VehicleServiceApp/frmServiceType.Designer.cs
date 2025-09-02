namespace VehicleServiceApp
{
    partial class frmServiceType
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label nameLabel;
            System.Windows.Forms.Label basePriceLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmServiceType));
            this.serviceTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vehicleServiceDBDataSet = new VehicleServiceApp.VehicleServiceDBDataSet();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.basePriceTextBox = new System.Windows.Forms.TextBox();
            this.serviceTypeTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.ServiceTypeTableAdapter();
            this.tableAdapterManager = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.TableAdapterManager();
            this.btnSave = new System.Windows.Forms.Button();
            nameLabel = new System.Windows.Forms.Label();
            basePriceLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.serviceTypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(25, 109);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(60, 23);
            nameLabel.TabIndex = 1;
            nameLabel.Text = "Name:";
            // 
            // basePriceLabel
            // 
            basePriceLabel.AutoSize = true;
            basePriceLabel.Location = new System.Drawing.Point(25, 150);
            basePriceLabel.Name = "basePriceLabel";
            basePriceLabel.Size = new System.Drawing.Size(91, 23);
            basePriceLabel.TabIndex = 3;
            basePriceLabel.Text = "Base Price:";
            // 
            // serviceTypeBindingSource
            // 
            this.serviceTypeBindingSource.DataMember = "ServiceType";
            this.serviceTypeBindingSource.DataSource = this.vehicleServiceDBDataSet;
            // 
            // vehicleServiceDBDataSet
            // 
            this.vehicleServiceDBDataSet.DataSetName = "VehicleServiceDBDataSet";
            this.vehicleServiceDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // nameTextBox
            // 
            this.nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.serviceTypeBindingSource, "Name", true));
            this.nameTextBox.Location = new System.Drawing.Point(117, 105);
            this.nameTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(277, 30);
            this.nameTextBox.TabIndex = 2;
            // 
            // basePriceTextBox
            // 
            this.basePriceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.serviceTypeBindingSource, "BasePrice", true));
            this.basePriceTextBox.Location = new System.Drawing.Point(117, 145);
            this.basePriceTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.basePriceTextBox.Name = "basePriceTextBox";
            this.basePriceTextBox.Size = new System.Drawing.Size(277, 30);
            this.basePriceTextBox.TabIndex = 4;
            // 
            // serviceTypeTableAdapter
            // 
            this.serviceTypeTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.MechanicTableAdapter = null;
            this.tableAdapterManager.ServiceRecordTableAdapter = null;
            this.tableAdapterManager.ServiceTypeTableAdapter = this.serviceTypeTableAdapter;
            this.tableAdapterManager.UpdateOrder = VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.VehicleModelTableAdapter = null;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(310, 192);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(84, 33);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmServiceType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(462, 312);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(nameLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(basePriceLabel);
            this.Controls.Add(this.basePriceTextBox);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmServiceType";
            this.Text = "Register Service Type";
            ((System.ComponentModel.ISupportInitialize)(this.serviceTypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VehicleServiceDBDataSet vehicleServiceDBDataSet;
        private System.Windows.Forms.BindingSource serviceTypeBindingSource;
        private VehicleServiceDBDataSetTableAdapters.ServiceTypeTableAdapter serviceTypeTableAdapter;
        private VehicleServiceDBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox basePriceTextBox;
        private System.Windows.Forms.Button btnSave;
    }
}