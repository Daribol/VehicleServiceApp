namespace VehicleServiceApp
{
    partial class frmServiceRecord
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
            System.Windows.Forms.Label vehicleRegNumberLabel;
            System.Windows.Forms.Label serviceDateLabel;
            System.Windows.Forms.Label modelIDLabel;
            System.Windows.Forms.Label serviceTypeIDLabel;
            System.Windows.Forms.Label mechanicIDLabel;
            System.Windows.Forms.Label priceLabel;
            System.Windows.Forms.Label notesLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmServiceRecord));
            this.vehicleServiceDBDataSet = new VehicleServiceApp.VehicleServiceDBDataSet();
            this.serviceRecordBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.serviceRecordTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.ServiceRecordTableAdapter();
            this.tableAdapterManager = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.TableAdapterManager();
            this.mechanicBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mechanicTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.MechanicTableAdapter();
            this.serviceRecordBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.vehicleServiceDBDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mechanicBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.vehicleModelBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vehicleModelTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.VehicleModelTableAdapter();
            this.serviceTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.serviceTypeTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.ServiceTypeTableAdapter();
            this.serviceRecordDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ModelID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ServiceTypeID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.MechanicID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Delete = new System.Windows.Forms.DataGridViewButtonColumn();
            this.vehicleRegNumberTextBox = new System.Windows.Forms.TextBox();
            this.serviceDateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.modelIDComboBox = new System.Windows.Forms.ComboBox();
            this.serviceTypeIDComboBox = new System.Windows.Forms.ComboBox();
            this.mechanicIDComboBox = new System.Windows.Forms.ComboBox();
            this.priceTextBox = new System.Windows.Forms.TextBox();
            this.notesTextBox = new System.Windows.Forms.TextBox();
            this.btnSaveRegistration = new System.Windows.Forms.Button();
            this.btnSaveGridView = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            vehicleRegNumberLabel = new System.Windows.Forms.Label();
            serviceDateLabel = new System.Windows.Forms.Label();
            modelIDLabel = new System.Windows.Forms.Label();
            serviceTypeIDLabel = new System.Windows.Forms.Label();
            mechanicIDLabel = new System.Windows.Forms.Label();
            priceLabel = new System.Windows.Forms.Label();
            notesLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleModelBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceTypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // vehicleRegNumberLabel
            // 
            vehicleRegNumberLabel.AutoSize = true;
            vehicleRegNumberLabel.Location = new System.Drawing.Point(21, 125);
            vehicleRegNumberLabel.Name = "vehicleRegNumberLabel";
            vehicleRegNumberLabel.Size = new System.Drawing.Size(130, 23);
            vehicleRegNumberLabel.TabIndex = 15;
            vehicleRegNumberLabel.Text = "Registration Nº:";
            // 
            // serviceDateLabel
            // 
            serviceDateLabel.AutoSize = true;
            serviceDateLabel.Location = new System.Drawing.Point(21, 167);
            serviceDateLabel.Name = "serviceDateLabel";
            serviceDateLabel.Size = new System.Drawing.Size(108, 23);
            serviceDateLabel.TabIndex = 17;
            serviceDateLabel.Text = "Service Date:";
            // 
            // modelIDLabel
            // 
            modelIDLabel.AutoSize = true;
            modelIDLabel.Location = new System.Drawing.Point(21, 206);
            modelIDLabel.Name = "modelIDLabel";
            modelIDLabel.Size = new System.Drawing.Size(62, 23);
            modelIDLabel.TabIndex = 19;
            modelIDLabel.Text = "Model:";
            // 
            // serviceTypeIDLabel
            // 
            serviceTypeIDLabel.AutoSize = true;
            serviceTypeIDLabel.Location = new System.Drawing.Point(21, 249);
            serviceTypeIDLabel.Name = "serviceTypeIDLabel";
            serviceTypeIDLabel.Size = new System.Drawing.Size(107, 23);
            serviceTypeIDLabel.TabIndex = 21;
            serviceTypeIDLabel.Text = "Service Type:";
            // 
            // mechanicIDLabel
            // 
            mechanicIDLabel.AutoSize = true;
            mechanicIDLabel.Location = new System.Drawing.Point(21, 292);
            mechanicIDLabel.Name = "mechanicIDLabel";
            mechanicIDLabel.Size = new System.Drawing.Size(87, 23);
            mechanicIDLabel.TabIndex = 23;
            mechanicIDLabel.Text = "Mechanic:";
            // 
            // priceLabel
            // 
            priceLabel.AutoSize = true;
            priceLabel.Location = new System.Drawing.Point(21, 335);
            priceLabel.Name = "priceLabel";
            priceLabel.Size = new System.Drawing.Size(51, 23);
            priceLabel.TabIndex = 25;
            priceLabel.Text = "Price:";
            // 
            // notesLabel
            // 
            notesLabel.AutoSize = true;
            notesLabel.Location = new System.Drawing.Point(21, 375);
            notesLabel.Name = "notesLabel";
            notesLabel.Size = new System.Drawing.Size(59, 23);
            notesLabel.TabIndex = 27;
            notesLabel.Text = "Notes:";
            // 
            // vehicleServiceDBDataSet
            // 
            this.vehicleServiceDBDataSet.DataSetName = "VehicleServiceDBDataSet";
            this.vehicleServiceDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // serviceRecordBindingSource
            // 
            this.serviceRecordBindingSource.DataMember = "ServiceRecord";
            this.serviceRecordBindingSource.DataSource = this.vehicleServiceDBDataSet;
            // 
            // serviceRecordTableAdapter
            // 
            this.serviceRecordTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.MechanicTableAdapter = null;
            this.tableAdapterManager.ServiceRecordTableAdapter = this.serviceRecordTableAdapter;
            this.tableAdapterManager.ServiceTypeTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.VehicleModelTableAdapter = null;
            // 
            // mechanicBindingSource
            // 
            this.mechanicBindingSource.DataMember = "Mechanic";
            this.mechanicBindingSource.DataSource = this.vehicleServiceDBDataSet;
            // 
            // mechanicTableAdapter
            // 
            this.mechanicTableAdapter.ClearBeforeFill = true;
            // 
            // serviceRecordBindingSource1
            // 
            this.serviceRecordBindingSource1.DataMember = "FK_ServiceRecord_Mechanic";
            this.serviceRecordBindingSource1.DataSource = this.mechanicBindingSource;
            // 
            // vehicleServiceDBDataSetBindingSource
            // 
            this.vehicleServiceDBDataSetBindingSource.DataSource = this.vehicleServiceDBDataSet;
            this.vehicleServiceDBDataSetBindingSource.Position = 0;
            // 
            // mechanicBindingSource1
            // 
            this.mechanicBindingSource1.DataMember = "Mechanic";
            this.mechanicBindingSource1.DataSource = this.vehicleServiceDBDataSet;
            // 
            // vehicleModelBindingSource
            // 
            this.vehicleModelBindingSource.DataMember = "VehicleModel";
            this.vehicleModelBindingSource.DataSource = this.vehicleServiceDBDataSet;
            // 
            // vehicleModelTableAdapter
            // 
            this.vehicleModelTableAdapter.ClearBeforeFill = true;
            // 
            // serviceTypeBindingSource
            // 
            this.serviceTypeBindingSource.DataMember = "ServiceType";
            this.serviceTypeBindingSource.DataSource = this.vehicleServiceDBDataSet;
            // 
            // serviceTypeTableAdapter
            // 
            this.serviceTypeTableAdapter.ClearBeforeFill = true;
            // 
            // serviceRecordDataGridView
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            this.serviceRecordDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.serviceRecordDataGridView.AutoGenerateColumns = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DarkSlateGray;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.serviceRecordDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.serviceRecordDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.serviceRecordDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.ModelID,
            this.ServiceTypeID,
            this.MechanicID,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.Delete});
            this.serviceRecordDataGridView.DataSource = this.serviceRecordBindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.serviceRecordDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.serviceRecordDataGridView.EnableHeadersVisualStyles = false;
            this.serviceRecordDataGridView.Location = new System.Drawing.Point(389, 122);
            this.serviceRecordDataGridView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.serviceRecordDataGridView.Name = "serviceRecordDataGridView";
            this.serviceRecordDataGridView.RowHeadersWidth = 51;
            this.serviceRecordDataGridView.RowTemplate.Height = 24;
            this.serviceRecordDataGridView.Size = new System.Drawing.Size(923, 400);
            this.serviceRecordDataGridView.TabIndex = 15;
            this.serviceRecordDataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.serviceRecordDataGridView_CellClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "RecordID";
            this.dataGridViewTextBoxColumn1.HeaderText = "RecordID";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            this.dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "VehicleRegNumber";
            this.dataGridViewTextBoxColumn2.HeaderText = "Registration Number";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 140;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "ServiceDate";
            this.dataGridViewTextBoxColumn3.HeaderText = "Service Date";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 140;
            // 
            // ModelID
            // 
            this.ModelID.DataPropertyName = "ModelID";
            this.ModelID.DataSource = this.vehicleModelBindingSource;
            this.ModelID.DisplayMember = "Brand";
            this.ModelID.HeaderText = "Model";
            this.ModelID.MinimumWidth = 6;
            this.ModelID.Name = "ModelID";
            this.ModelID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ModelID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ModelID.ValueMember = "ModelID";
            this.ModelID.Width = 150;
            // 
            // ServiceTypeID
            // 
            this.ServiceTypeID.DataPropertyName = "ServiceTypeID";
            this.ServiceTypeID.DataSource = this.serviceTypeBindingSource;
            this.ServiceTypeID.DisplayMember = "Name";
            this.ServiceTypeID.HeaderText = "Service Type";
            this.ServiceTypeID.MinimumWidth = 6;
            this.ServiceTypeID.Name = "ServiceTypeID";
            this.ServiceTypeID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ServiceTypeID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ServiceTypeID.ValueMember = "ServiceTypeID";
            this.ServiceTypeID.Width = 150;
            // 
            // MechanicID
            // 
            this.MechanicID.DataPropertyName = "MechanicID";
            this.MechanicID.DataSource = this.mechanicBindingSource;
            this.MechanicID.DisplayMember = "FullName";
            this.MechanicID.HeaderText = "Mechanic";
            this.MechanicID.MinimumWidth = 6;
            this.MechanicID.Name = "MechanicID";
            this.MechanicID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.MechanicID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.MechanicID.ValueMember = "MechanicID";
            this.MechanicID.Width = 160;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Price";
            this.dataGridViewTextBoxColumn7.HeaderText = "Price";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Width = 130;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Notes";
            this.dataGridViewTextBoxColumn8.HeaderText = "Notes";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.Width = 200;
            // 
            // Delete
            // 
            this.Delete.HeaderText = "Delete";
            this.Delete.MinimumWidth = 6;
            this.Delete.Name = "Delete";
            this.Delete.Width = 125;
            // 
            // vehicleRegNumberTextBox
            // 
            this.vehicleRegNumberTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.serviceRecordBindingSource, "VehicleRegNumber", true));
            this.vehicleRegNumberTextBox.Location = new System.Drawing.Point(159, 122);
            this.vehicleRegNumberTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.vehicleRegNumberTextBox.Name = "vehicleRegNumberTextBox";
            this.vehicleRegNumberTextBox.Size = new System.Drawing.Size(224, 30);
            this.vehicleRegNumberTextBox.TabIndex = 16;
            // 
            // serviceDateDateTimePicker
            // 
            this.serviceDateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.serviceRecordBindingSource, "ServiceDate", true));
            this.serviceDateDateTimePicker.Location = new System.Drawing.Point(159, 160);
            this.serviceDateDateTimePicker.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.serviceDateDateTimePicker.Name = "serviceDateDateTimePicker";
            this.serviceDateDateTimePicker.Size = new System.Drawing.Size(224, 30);
            this.serviceDateDateTimePicker.TabIndex = 18;
            // 
            // modelIDComboBox
            // 
            this.modelIDComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.serviceRecordBindingSource, "ModelID", true));
            this.modelIDComboBox.DataSource = this.vehicleModelBindingSource;
            this.modelIDComboBox.DisplayMember = "Brand";
            this.modelIDComboBox.FormattingEnabled = true;
            this.modelIDComboBox.Location = new System.Drawing.Point(159, 198);
            this.modelIDComboBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.modelIDComboBox.Name = "modelIDComboBox";
            this.modelIDComboBox.Size = new System.Drawing.Size(224, 31);
            this.modelIDComboBox.TabIndex = 20;
            this.modelIDComboBox.ValueMember = "ModelID";
            // 
            // serviceTypeIDComboBox
            // 
            this.serviceTypeIDComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.serviceRecordBindingSource, "ServiceTypeID", true));
            this.serviceTypeIDComboBox.DataSource = this.serviceTypeBindingSource;
            this.serviceTypeIDComboBox.DisplayMember = "Name";
            this.serviceTypeIDComboBox.FormattingEnabled = true;
            this.serviceTypeIDComboBox.Location = new System.Drawing.Point(159, 241);
            this.serviceTypeIDComboBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.serviceTypeIDComboBox.Name = "serviceTypeIDComboBox";
            this.serviceTypeIDComboBox.Size = new System.Drawing.Size(224, 31);
            this.serviceTypeIDComboBox.TabIndex = 22;
            this.serviceTypeIDComboBox.ValueMember = "ServiceTypeID";
            // 
            // mechanicIDComboBox
            // 
            this.mechanicIDComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.serviceRecordBindingSource, "MechanicID", true));
            this.mechanicIDComboBox.DataSource = this.mechanicBindingSource;
            this.mechanicIDComboBox.DisplayMember = "FullName";
            this.mechanicIDComboBox.FormattingEnabled = true;
            this.mechanicIDComboBox.Location = new System.Drawing.Point(159, 284);
            this.mechanicIDComboBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.mechanicIDComboBox.Name = "mechanicIDComboBox";
            this.mechanicIDComboBox.Size = new System.Drawing.Size(224, 31);
            this.mechanicIDComboBox.TabIndex = 24;
            this.mechanicIDComboBox.ValueMember = "MechanicID";
            // 
            // priceTextBox
            // 
            this.priceTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.serviceRecordBindingSource, "Price", true));
            this.priceTextBox.Location = new System.Drawing.Point(159, 328);
            this.priceTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.priceTextBox.Name = "priceTextBox";
            this.priceTextBox.ReadOnly = true;
            this.priceTextBox.Size = new System.Drawing.Size(224, 30);
            this.priceTextBox.TabIndex = 26;
            // 
            // notesTextBox
            // 
            this.notesTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.serviceRecordBindingSource, "Notes", true));
            this.notesTextBox.Location = new System.Drawing.Point(159, 375);
            this.notesTextBox.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.notesTextBox.Multiline = true;
            this.notesTextBox.Name = "notesTextBox";
            this.notesTextBox.Size = new System.Drawing.Size(224, 106);
            this.notesTextBox.TabIndex = 28;
            // 
            // btnSaveRegistration
            // 
            this.btnSaveRegistration.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSaveRegistration.FlatAppearance.BorderSize = 0;
            this.btnSaveRegistration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveRegistration.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveRegistration.ForeColor = System.Drawing.Color.White;
            this.btnSaveRegistration.Location = new System.Drawing.Point(289, 489);
            this.btnSaveRegistration.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSaveRegistration.Name = "btnSaveRegistration";
            this.btnSaveRegistration.Size = new System.Drawing.Size(84, 33);
            this.btnSaveRegistration.TabIndex = 29;
            this.btnSaveRegistration.Text = "Save";
            this.btnSaveRegistration.UseVisualStyleBackColor = false;
            this.btnSaveRegistration.Click += new System.EventHandler(this.btnSaveDetais_Click);
            // 
            // btnSaveGridView
            // 
            this.btnSaveGridView.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSaveGridView.FlatAppearance.BorderSize = 0;
            this.btnSaveGridView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveGridView.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSaveGridView.ForeColor = System.Drawing.Color.White;
            this.btnSaveGridView.Location = new System.Drawing.Point(1228, 530);
            this.btnSaveGridView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSaveGridView.Name = "btnSaveGridView";
            this.btnSaveGridView.Size = new System.Drawing.Size(84, 33);
            this.btnSaveGridView.TabIndex = 30;
            this.btnSaveGridView.Text = "Save";
            this.btnSaveGridView.UseVisualStyleBackColor = false;
            this.btnSaveGridView.Click += new System.EventHandler(this.btnSaveGridView_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.SteelBlue;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(198, 489);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(84, 33);
            this.btnClear.TabIndex = 31;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // frmServiceRecord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1342, 647);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSaveGridView);
            this.Controls.Add(this.btnSaveRegistration);
            this.Controls.Add(vehicleRegNumberLabel);
            this.Controls.Add(this.vehicleRegNumberTextBox);
            this.Controls.Add(serviceDateLabel);
            this.Controls.Add(this.serviceDateDateTimePicker);
            this.Controls.Add(modelIDLabel);
            this.Controls.Add(this.modelIDComboBox);
            this.Controls.Add(serviceTypeIDLabel);
            this.Controls.Add(this.serviceTypeIDComboBox);
            this.Controls.Add(mechanicIDLabel);
            this.Controls.Add(this.mechanicIDComboBox);
            this.Controls.Add(priceLabel);
            this.Controls.Add(this.priceTextBox);
            this.Controls.Add(notesLabel);
            this.Controls.Add(this.notesTextBox);
            this.Controls.Add(this.serviceRecordDataGridView);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmServiceRecord";
            this.Text = "Service Records";
            this.Load += new System.EventHandler(this.frmServiceRecord_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleModelBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceTypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VehicleServiceDBDataSet vehicleServiceDBDataSet;
        private System.Windows.Forms.BindingSource serviceRecordBindingSource;
        private VehicleServiceDBDataSetTableAdapters.ServiceRecordTableAdapter serviceRecordTableAdapter;
        private VehicleServiceDBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingSource mechanicBindingSource;
        private VehicleServiceDBDataSetTableAdapters.MechanicTableAdapter mechanicTableAdapter;
        private System.Windows.Forms.BindingSource serviceRecordBindingSource1;
        private System.Windows.Forms.BindingSource vehicleServiceDBDataSetBindingSource;
        private System.Windows.Forms.BindingSource mechanicBindingSource1;
        private System.Windows.Forms.BindingSource vehicleModelBindingSource;
        private VehicleServiceDBDataSetTableAdapters.VehicleModelTableAdapter vehicleModelTableAdapter;
        private System.Windows.Forms.BindingSource serviceTypeBindingSource;
        private VehicleServiceDBDataSetTableAdapters.ServiceTypeTableAdapter serviceTypeTableAdapter;
        private System.Windows.Forms.DataGridView serviceRecordDataGridView;
        private System.Windows.Forms.TextBox vehicleRegNumberTextBox;
        private System.Windows.Forms.DateTimePicker serviceDateDateTimePicker;
        private System.Windows.Forms.ComboBox modelIDComboBox;
        private System.Windows.Forms.ComboBox serviceTypeIDComboBox;
        private System.Windows.Forms.ComboBox mechanicIDComboBox;
        private System.Windows.Forms.TextBox priceTextBox;
        private System.Windows.Forms.TextBox notesTextBox;
        private System.Windows.Forms.Button btnSaveRegistration;
        private System.Windows.Forms.Button btnSaveGridView;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewComboBoxColumn ModelID;
        private System.Windows.Forms.DataGridViewComboBoxColumn ServiceTypeID;
        private System.Windows.Forms.DataGridViewComboBoxColumn MechanicID;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewButtonColumn Delete;
    }
}