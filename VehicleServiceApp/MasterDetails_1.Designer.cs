namespace VehicleServiceApp
{
    partial class MasterDetails_1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MasterDetails_1));
            System.Windows.Forms.Label fullNameLabel;
            System.Windows.Forms.Label experienceYearsLabel;
            this.vehicleServiceDBDataSet = new VehicleServiceApp.VehicleServiceDBDataSet();
            this.mechanicBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mechanicTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.MechanicTableAdapter();
            this.tableAdapterManager = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.TableAdapterManager();
            this.mechanicBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.mechanicBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.fullNameTextBox = new System.Windows.Forms.TextBox();
            this.experienceYearsTextBox = new System.Windows.Forms.TextBox();
            this.serviceRecordBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.serviceRecordTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.ServiceRecordTableAdapter();
            this.serviceRecordDataGridView = new System.Windows.Forms.DataGridView();
            this.serviceTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.serviceTypeTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.ServiceTypeTableAdapter();
            this.vehicleModelBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vehicleModelTableAdapter = new VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.VehicleModelTableAdapter();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            fullNameLabel = new System.Windows.Forms.Label();
            experienceYearsLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingNavigator)).BeginInit();
            this.mechanicBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceTypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleModelBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // vehicleServiceDBDataSet
            // 
            this.vehicleServiceDBDataSet.DataSetName = "VehicleServiceDBDataSet";
            this.vehicleServiceDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.MechanicTableAdapter = this.mechanicTableAdapter;
            this.tableAdapterManager.ServiceRecordTableAdapter = this.serviceRecordTableAdapter;
            this.tableAdapterManager.ServiceTypeTableAdapter = this.serviceTypeTableAdapter;
            this.tableAdapterManager.UpdateOrder = VehicleServiceApp.VehicleServiceDBDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.VehicleModelTableAdapter = this.vehicleModelTableAdapter;
            // 
            // mechanicBindingNavigator
            // 
            this.mechanicBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.mechanicBindingNavigator.BindingSource = this.mechanicBindingSource;
            this.mechanicBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.mechanicBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.mechanicBindingNavigator.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mechanicBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.mechanicBindingNavigatorSaveItem});
            this.mechanicBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.mechanicBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.mechanicBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.mechanicBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.mechanicBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.mechanicBindingNavigator.Name = "mechanicBindingNavigator";
            this.mechanicBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.mechanicBindingNavigator.Size = new System.Drawing.Size(1110, 31);
            this.mechanicBindingNavigator.TabIndex = 0;
            this.mechanicBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(29, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(29, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 27);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(45, 20);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 6);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 6);
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(29, 28);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(29, 24);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // mechanicBindingNavigatorSaveItem
            // 
            this.mechanicBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.mechanicBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("mechanicBindingNavigatorSaveItem.Image")));
            this.mechanicBindingNavigatorSaveItem.Name = "mechanicBindingNavigatorSaveItem";
            this.mechanicBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 23);
            this.mechanicBindingNavigatorSaveItem.Text = "Save Data";
            this.mechanicBindingNavigatorSaveItem.Click += new System.EventHandler(this.mechanicBindingNavigatorSaveItem_Click);
            // 
            // fullNameLabel
            // 
            fullNameLabel.AutoSize = true;
            fullNameLabel.Location = new System.Drawing.Point(23, 69);
            fullNameLabel.Name = "fullNameLabel";
            fullNameLabel.Size = new System.Drawing.Size(71, 16);
            fullNameLabel.TabIndex = 1;
            fullNameLabel.Text = "Full Name:";
            // 
            // fullNameTextBox
            // 
            this.fullNameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mechanicBindingSource, "FullName", true));
            this.fullNameTextBox.Location = new System.Drawing.Point(146, 66);
            this.fullNameTextBox.Name = "fullNameTextBox";
            this.fullNameTextBox.Size = new System.Drawing.Size(167, 22);
            this.fullNameTextBox.TabIndex = 2;
            // 
            // experienceYearsLabel
            // 
            experienceYearsLabel.AutoSize = true;
            experienceYearsLabel.Location = new System.Drawing.Point(23, 97);
            experienceYearsLabel.Name = "experienceYearsLabel";
            experienceYearsLabel.Size = new System.Drawing.Size(117, 16);
            experienceYearsLabel.TabIndex = 3;
            experienceYearsLabel.Text = "Experience Years:";
            // 
            // experienceYearsTextBox
            // 
            this.experienceYearsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.mechanicBindingSource, "ExperienceYears", true));
            this.experienceYearsTextBox.Location = new System.Drawing.Point(146, 94);
            this.experienceYearsTextBox.Name = "experienceYearsTextBox";
            this.experienceYearsTextBox.Size = new System.Drawing.Size(167, 22);
            this.experienceYearsTextBox.TabIndex = 4;
            // 
            // serviceRecordBindingSource
            // 
            this.serviceRecordBindingSource.DataMember = "FK_ServiceRecord_Mechanic";
            this.serviceRecordBindingSource.DataSource = this.mechanicBindingSource;
            // 
            // serviceRecordTableAdapter
            // 
            this.serviceRecordTableAdapter.ClearBeforeFill = true;
            // 
            // serviceRecordDataGridView
            // 
            this.serviceRecordDataGridView.AutoGenerateColumns = false;
            this.serviceRecordDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.serviceRecordDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10,
            this.dataGridViewTextBoxColumn11});
            this.serviceRecordDataGridView.DataSource = this.serviceRecordBindingSource;
            this.serviceRecordDataGridView.Location = new System.Drawing.Point(12, 170);
            this.serviceRecordDataGridView.Name = "serviceRecordDataGridView";
            this.serviceRecordDataGridView.RowHeadersWidth = 51;
            this.serviceRecordDataGridView.RowTemplate.Height = 24;
            this.serviceRecordDataGridView.Size = new System.Drawing.Size(1116, 220);
            this.serviceRecordDataGridView.TabIndex = 5;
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
            // vehicleModelBindingSource
            // 
            this.vehicleModelBindingSource.DataMember = "VehicleModel";
            this.vehicleModelBindingSource.DataSource = this.vehicleServiceDBDataSet;
            // 
            // vehicleModelTableAdapter
            // 
            this.vehicleModelTableAdapter.ClearBeforeFill = true;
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
            this.dataGridViewTextBoxColumn2.HeaderText = "VehicleRegNumber";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "ServiceDate";
            this.dataGridViewTextBoxColumn3.HeaderText = "ServiceDate";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "ModelID";
            this.dataGridViewTextBoxColumn4.DataSource = this.vehicleModelBindingSource;
            this.dataGridViewTextBoxColumn4.DisplayMember = "Brand";
            this.dataGridViewTextBoxColumn4.HeaderText = "ModelID";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn4.ValueMember = "ModelID";
            this.dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "ServiceTypeID";
            this.dataGridViewTextBoxColumn5.DataSource = this.serviceTypeBindingSource;
            this.dataGridViewTextBoxColumn5.DisplayMember = "Name";
            this.dataGridViewTextBoxColumn5.HeaderText = "ServiceTypeID";
            this.dataGridViewTextBoxColumn5.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn5.ValueMember = "ServiceTypeID";
            this.dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "MechanicID";
            this.dataGridViewTextBoxColumn6.HeaderText = "MechanicID";
            this.dataGridViewTextBoxColumn6.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Visible = false;
            this.dataGridViewTextBoxColumn6.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Price";
            this.dataGridViewTextBoxColumn7.HeaderText = "Price";
            this.dataGridViewTextBoxColumn7.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Notes";
            this.dataGridViewTextBoxColumn8.HeaderText = "Notes";
            this.dataGridViewTextBoxColumn8.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.Width = 125;
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Mechanic";
            this.dataGridViewTextBoxColumn9.HeaderText = "Mechanic";
            this.dataGridViewTextBoxColumn9.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.Width = 125;
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.DataPropertyName = "ServiceType";
            this.dataGridViewTextBoxColumn10.HeaderText = "ServiceType";
            this.dataGridViewTextBoxColumn10.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.Width = 125;
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.DataPropertyName = "VehicleModel";
            this.dataGridViewTextBoxColumn11.HeaderText = "VehicleModel";
            this.dataGridViewTextBoxColumn11.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.Width = 125;
            // 
            // MasterDetails_1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1110, 559);
            this.Controls.Add(this.serviceRecordDataGridView);
            this.Controls.Add(fullNameLabel);
            this.Controls.Add(this.fullNameTextBox);
            this.Controls.Add(experienceYearsLabel);
            this.Controls.Add(this.experienceYearsTextBox);
            this.Controls.Add(this.mechanicBindingNavigator);
            this.Name = "MasterDetails_1";
            this.Text = "MasterDetails_1";
            this.Load += new System.EventHandler(this.MasterDetails_1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.vehicleServiceDBDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mechanicBindingNavigator)).EndInit();
            this.mechanicBindingNavigator.ResumeLayout(false);
            this.mechanicBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceRecordDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.serviceTypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vehicleModelBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private VehicleServiceDBDataSet vehicleServiceDBDataSet;
        private System.Windows.Forms.BindingSource mechanicBindingSource;
        private VehicleServiceDBDataSetTableAdapters.MechanicTableAdapter mechanicTableAdapter;
        private VehicleServiceDBDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator mechanicBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton mechanicBindingNavigatorSaveItem;
        private VehicleServiceDBDataSetTableAdapters.ServiceRecordTableAdapter serviceRecordTableAdapter;
        private System.Windows.Forms.TextBox fullNameTextBox;
        private System.Windows.Forms.TextBox experienceYearsTextBox;
        private System.Windows.Forms.BindingSource serviceRecordBindingSource;
        private System.Windows.Forms.DataGridView serviceRecordDataGridView;
        private VehicleServiceDBDataSetTableAdapters.ServiceTypeTableAdapter serviceTypeTableAdapter;
        private System.Windows.Forms.BindingSource serviceTypeBindingSource;
        private VehicleServiceDBDataSetTableAdapters.VehicleModelTableAdapter vehicleModelTableAdapter;
        private System.Windows.Forms.BindingSource vehicleModelBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
    }
}