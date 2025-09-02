namespace VehicleServiceApp
{
    partial class frmVehicleModel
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
            System.Windows.Forms.Label brandLabel;
            System.Windows.Forms.Label modelNameLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVehicleModel));
            this.vehicleModelBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vehicleServiceDBDataSet = new VehicleServiceApp.VehicleServiceDBDataSet();
            this.brandTextBox = new System.Windows.Forms.TextBox();
            this.modelNameTextBox = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.vehicleModelTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.VehicleModelTableAdapter();
            this.tableAdapterManager = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.TableAdapterManager();
            brandLabel = new System.Windows.Forms.Label();
            modelNameLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleModelBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // brandLabel
            // 
            brandLabel.AutoSize = true;
            brandLabel.Location = new System.Drawing.Point(37, 122);
            brandLabel.Name = "brandLabel";
            brandLabel.Size = new System.Drawing.Size(59, 23);
            brandLabel.TabIndex = 1;
            brandLabel.Text = "Brand:";
            // 
            // modelNameLabel
            // 
            modelNameLabel.AutoSize = true;
            modelNameLabel.Location = new System.Drawing.Point(37, 162);
            modelNameLabel.Name = "modelNameLabel";
            modelNameLabel.Size = new System.Drawing.Size(113, 23);
            modelNameLabel.TabIndex = 3;
            modelNameLabel.Text = "Model Name:";
            // 
            // vehicleModelBindingSource
            // 
            this.vehicleModelBindingSource.DataMember = "VehicleModel";
            this.vehicleModelBindingSource.DataSource = this.vehicleServiceDBDataSet;
            // 
            // vehicleServiceDBDataSet
            // 
            this.vehicleServiceDBDataSet.DataSetName = "VehicleServiceDBDataSet";
            this.vehicleServiceDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // brandTextBox
            // 
            this.brandTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.vehicleModelBindingSource, "Brand", true));
            this.brandTextBox.Location = new System.Drawing.Point(169, 119);
            this.brandTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.brandTextBox.Name = "brandTextBox";
            this.brandTextBox.Size = new System.Drawing.Size(225, 30);
            this.brandTextBox.TabIndex = 2;
            // 
            // modelNameTextBox
            // 
            this.modelNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.vehicleModelBindingSource, "ModelName", true));
            this.modelNameTextBox.Location = new System.Drawing.Point(169, 155);
            this.modelNameTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.modelNameTextBox.Name = "modelNameTextBox";
            this.modelNameTextBox.Size = new System.Drawing.Size(225, 30);
            this.modelNameTextBox.TabIndex = 4;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(310, 193);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(84, 33);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // vehicleModelTableAdapter
            // 
            this.vehicleModelTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.MechanicTableAdapter = null;
            this.tableAdapterManager.ServiceRecordTableAdapter = null;
            this.tableAdapterManager.ServiceTypeTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.VehicleModelTableAdapter = this.vehicleModelTableAdapter;
            // 
            // frmVehicleModel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(462, 301);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(brandLabel);
            this.Controls.Add(this.brandTextBox);
            this.Controls.Add(modelNameLabel);
            this.Controls.Add(this.modelNameTextBox);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmVehicleModel";
            this.Text = "Register Vehicle Model";
            ((System.ComponentModel.ISupportInitialize)(this.vehicleModelBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VehicleServiceDBDataSet vehicleServiceDBDataSet;
        private System.Windows.Forms.BindingSource vehicleModelBindingSource;
        private VehicleServiceDBDataSetTableAdapters.VehicleModelTableAdapter vehicleModelTableAdapter;
        private VehicleServiceDBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox brandTextBox;
        private System.Windows.Forms.TextBox modelNameTextBox;
        private System.Windows.Forms.Button btnSave;
    }
}