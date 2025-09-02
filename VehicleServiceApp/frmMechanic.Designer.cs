namespace VehicleServiceApp
{
    partial class frmMechanic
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
            System.Windows.Forms.Label fullNameLabel;
            System.Windows.Forms.Label experienceYearsLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMechanic));
            this.mechanicBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vehicleServiceDBDataSet = new VehicleServiceApp.VehicleServiceDBDataSet();
            this.fullNameTextBox = new System.Windows.Forms.TextBox();
            this.experienceYearsTextBox = new System.Windows.Forms.TextBox();
            this.mechanicTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.MechanicTableAdapter();
            this.tableAdapterManager = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.TableAdapterManager();
            this.btnSave = new System.Windows.Forms.Button();
            fullNameLabel = new System.Windows.Forms.Label();
            experienceYearsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // fullNameLabel
            // 
            fullNameLabel.AutoSize = true;
            fullNameLabel.Location = new System.Drawing.Point(30, 92);
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Size = new System.Drawing.Size(91, 23);
            fullNameLabel.TabIndex = 1;
            fullNameLabel.Text = "Full Name:";
            // 
            // experienceYearsLabel
            // 
            experienceYearsLabel.AutoSize = true;
            experienceYearsLabel.Location = new System.Drawing.Point(30, 132);
            experienceYearsLabel.Name = "experienceYearsLabel";
            experienceYearsLabel.Size = new System.Drawing.Size(140, 23);
            experienceYearsLabel.TabIndex = 3;
            experienceYearsLabel.Text = "Experience Years:";
            // 
            // mechanicBindingSource
            // 
            this.mechanicBindingSource.DataMember = "Mechanic";
            this.mechanicBindingSource.DataSource = this.vehicleServiceDBDataSet;
            // 
            // vehicleServiceDBDataSet
            // 
            this.vehicleServiceDBDataSet.DataSetName = "VehicleServiceDBDataSet";
            this.vehicleServiceDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // fullNameTextBox
            // 
            this.fullNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mechanicBindingSource, "FullName", true));
            this.fullNameTextBox.Location = new System.Drawing.Point(169, 87);
            this.fullNameTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.fullNameTextBox.Name = "fullNameTextBox";
            this.fullNameTextBox.Size = new System.Drawing.Size(342, 30);
            this.fullNameTextBox.TabIndex = 2;
            // 
            // experienceYearsTextBox
            // 
            this.experienceYearsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mechanicBindingSource, "ExperienceYears", true));
            this.experienceYearsTextBox.Location = new System.Drawing.Point(169, 128);
            this.experienceYearsTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.experienceYearsTextBox.Name = "experienceYearsTextBox";
            this.experienceYearsTextBox.Size = new System.Drawing.Size(342, 30);
            this.experienceYearsTextBox.TabIndex = 4;
            // 
            // mechanicTableAdapter
            // 
            this.mechanicTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.MechanicTableAdapter = this.mechanicTableAdapter;
            this.tableAdapterManager.ServiceRecordTableAdapter = null;
            this.tableAdapterManager.ServiceTypeTableAdapter = null;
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
            this.btnSave.Location = new System.Drawing.Point(407, 175);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(104, 39);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmMechanic
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(574, 285);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(fullNameLabel);
            this.Controls.Add(this.fullNameTextBox);
            this.Controls.Add(experienceYearsLabel);
            this.Controls.Add(this.experienceYearsTextBox);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmMechanic";
            this.Text = "Register Mechanic";
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VehicleServiceDBDataSet vehicleServiceDBDataSet;
        private System.Windows.Forms.BindingSource mechanicBindingSource;
        private VehicleServiceDBDataSetTableAdapters.MechanicTableAdapter mechanicTableAdapter;
        private VehicleServiceDBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox fullNameTextBox;
        private System.Windows.Forms.TextBox experienceYearsTextBox;
        private System.Windows.Forms.Button btnSave;
    }
}