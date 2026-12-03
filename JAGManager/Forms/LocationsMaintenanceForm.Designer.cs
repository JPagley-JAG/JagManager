namespace JAGManager.Forms
{
    partial class LocationsMaintenanceForm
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
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.bbsLocationsView = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.locationsViewBO1 = new JAGManager.BusinessObjects.LocationsViewBO(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colloc_CreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_IsInactive = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_ModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_RowVersion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_CreatedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_MinimumHourlyWage = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_ModifiedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.grpSysAdminViewOnly = new DevExpress.XtraEditors.GroupControl();
            this.loc_CreatedBy_us_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.locationsBO1 = new JAGManager.BusinessObjects.LocationsBO(this.components);
            this.labelControl17 = new DevExpress.XtraEditors.LabelControl();
            this.dte_sc_CreatedAt = new DevExpress.XtraEditors.DateEdit();
            this.loc_ModifiedBy_us_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.dte_sc_ModifiedAt = new DevExpress.XtraEditors.DateEdit();
            this.labelControl14 = new DevExpress.XtraEditors.LabelControl();
            this.txt_loc_PK = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.lbl_loc_PK = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.sc_PayrollWagePerHour_TextEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.gridControlEmailRecipients = new DevExpress.XtraGrid.GridControl();
            this.bbsLocationsEmailRecipients = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.locationsSalesCompensationEmailRecipientsBO1 = new JAGManager.BusinessObjects.LocationsSalesCompensationEmailRecipientsBO(this.components);
            this.gridViewEmailRecipients = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.collscer_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.collscer_loc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.collscer_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.collscer_EmailAddress = new DevExpress.XtraGrid.Columns.GridColumn();
            this.collscer_CreatedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.collscer_CreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.collscer_ModifiedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.collscer_ModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.collscer_RowVersion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.loc_IsInactive_CheckEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.loc_Description_Text = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.bbtnNew = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnEdit = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnSave = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnUndo = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.bbtnViewAudits = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnEmail = new DevExpress.XtraBars.BarButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpSysAdminViewOnly)).BeginInit();
            this.grpSysAdminViewOnly.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loc_CreatedBy_us_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_CreatedAt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_CreatedAt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_ModifiedBy_us_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_ModifiedAt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_ModifiedAt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_loc_PK.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sc_PayrollWagePerHour_TextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlEmailRecipients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewEmailRecipients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_IsInactive_CheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_Description_Text.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.groupControl1);
            this.PanelControl1.Controls.Add(this.panelControl2);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 26);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(865, 502);
            this.PanelControl1.TabIndex = 0;
            // 
            // groupControl1
            // 
            this.groupControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl1.Controls.Add(this.gridControl1);
            this.groupControl1.Location = new System.Drawing.Point(5, 245);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(855, 252);
            this.groupControl1.TabIndex = 16;
            this.groupControl1.Text = "Select a record in grid to view or edit";
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.bbsLocationsView;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(2, 22);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(851, 228);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.Click += new System.EventHandler(this.gridControl1_Click);
            // 
            // bbsLocationsView
            // 
            this.bbsLocationsView.BusinessObject = this.locationsViewBO1;
            this.bbsLocationsView.ParentForm = this;
            // 
            // locationsViewBO1
            // 
            this.locationsViewBO1.ParentContainer = this;
            this.locationsViewBO1.SynchronizingObject = this;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colloc_CreatedAt,
            this.colloc_Description,
            this.colloc_IsInactive,
            this.colloc_ModifiedAt,
            this.colloc_PK,
            this.colloc_RowVersion,
            this.colloc_CreatedBy_us_DisplayName,
            this.colloc_MinimumHourlyWage,
            this.colloc_ModifiedBy_us_DisplayName});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // colloc_CreatedAt
            // 
            this.colloc_CreatedAt.Caption = "Created At";
            this.colloc_CreatedAt.DisplayFormat.FormatString = "g";
            this.colloc_CreatedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colloc_CreatedAt.FieldName = "loc_CreatedAt";
            this.colloc_CreatedAt.Name = "colloc_CreatedAt";
            this.colloc_CreatedAt.Width = 152;
            // 
            // colloc_Description
            // 
            this.colloc_Description.Caption = "Description";
            this.colloc_Description.FieldName = "loc_Description";
            this.colloc_Description.Name = "colloc_Description";
            this.colloc_Description.Visible = true;
            this.colloc_Description.VisibleIndex = 0;
            this.colloc_Description.Width = 276;
            // 
            // colloc_IsInactive
            // 
            this.colloc_IsInactive.Caption = "Is Inactive";
            this.colloc_IsInactive.FieldName = "loc_IsInactive";
            this.colloc_IsInactive.Name = "colloc_IsInactive";
            this.colloc_IsInactive.Visible = true;
            this.colloc_IsInactive.VisibleIndex = 2;
            // 
            // colloc_ModifiedAt
            // 
            this.colloc_ModifiedAt.Caption = "Modified At";
            this.colloc_ModifiedAt.DisplayFormat.FormatString = "g";
            this.colloc_ModifiedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colloc_ModifiedAt.FieldName = "loc_ModifiedAt";
            this.colloc_ModifiedAt.Name = "colloc_ModifiedAt";
            this.colloc_ModifiedAt.Width = 119;
            // 
            // colloc_PK
            // 
            this.colloc_PK.Caption = "ID";
            this.colloc_PK.FieldName = "loc_PK";
            this.colloc_PK.Name = "colloc_PK";
            this.colloc_PK.Width = 41;
            // 
            // colloc_RowVersion
            // 
            this.colloc_RowVersion.Caption = "Row Version";
            this.colloc_RowVersion.FieldName = "loc_RowVersion";
            this.colloc_RowVersion.Name = "colloc_RowVersion";
            // 
            // colloc_CreatedBy_us_DisplayName
            // 
            this.colloc_CreatedBy_us_DisplayName.Caption = "Created By";
            this.colloc_CreatedBy_us_DisplayName.FieldName = "loc_CreatedBy_us_DisplayName";
            this.colloc_CreatedBy_us_DisplayName.Name = "colloc_CreatedBy_us_DisplayName";
            this.colloc_CreatedBy_us_DisplayName.Visible = true;
            this.colloc_CreatedBy_us_DisplayName.VisibleIndex = 3;
            this.colloc_CreatedBy_us_DisplayName.Width = 148;
            // 
            // colloc_MinimumHourlyWage
            // 
            this.colloc_MinimumHourlyWage.Caption = "Min Hourly Wage";
            this.colloc_MinimumHourlyWage.DisplayFormat.FormatString = "c";
            this.colloc_MinimumHourlyWage.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colloc_MinimumHourlyWage.FieldName = "loc_MinimumHourlyWage";
            this.colloc_MinimumHourlyWage.Name = "colloc_MinimumHourlyWage";
            this.colloc_MinimumHourlyWage.Visible = true;
            this.colloc_MinimumHourlyWage.VisibleIndex = 1;
            this.colloc_MinimumHourlyWage.Width = 116;
            // 
            // colloc_ModifiedBy_us_DisplayName
            // 
            this.colloc_ModifiedBy_us_DisplayName.Caption = "Modified By";
            this.colloc_ModifiedBy_us_DisplayName.FieldName = "loc_ModifiedBy_us_DisplayName";
            this.colloc_ModifiedBy_us_DisplayName.Name = "colloc_ModifiedBy_us_DisplayName";
            this.colloc_ModifiedBy_us_DisplayName.Visible = true;
            this.colloc_ModifiedBy_us_DisplayName.VisibleIndex = 4;
            this.colloc_ModifiedBy_us_DisplayName.Width = 150;
            // 
            // panelControl2
            // 
            this.panelControl2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelControl2.Controls.Add(this.grpSysAdminViewOnly);
            this.panelControl2.Controls.Add(this.labelControl1);
            this.panelControl2.Controls.Add(this.sc_PayrollWagePerHour_TextEdit);
            this.panelControl2.Controls.Add(this.groupControl2);
            this.panelControl2.Controls.Add(this.loc_IsInactive_CheckEdit);
            this.panelControl2.Controls.Add(this.loc_Description_Text);
            this.panelControl2.Controls.Add(this.labelControl2);
            this.panelControl2.Location = new System.Drawing.Point(12, 6);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(848, 233);
            this.panelControl2.TabIndex = 15;
            // 
            // grpSysAdminViewOnly
            // 
            this.grpSysAdminViewOnly.Controls.Add(this.loc_CreatedBy_us_PK_ComboBox);
            this.grpSysAdminViewOnly.Controls.Add(this.labelControl17);
            this.grpSysAdminViewOnly.Controls.Add(this.dte_sc_CreatedAt);
            this.grpSysAdminViewOnly.Controls.Add(this.loc_ModifiedBy_us_PK_ComboBox);
            this.grpSysAdminViewOnly.Controls.Add(this.dte_sc_ModifiedAt);
            this.grpSysAdminViewOnly.Controls.Add(this.labelControl14);
            this.grpSysAdminViewOnly.Controls.Add(this.txt_loc_PK);
            this.grpSysAdminViewOnly.Controls.Add(this.lbl_loc_PK);
            this.grpSysAdminViewOnly.Location = new System.Drawing.Point(475, 13);
            this.grpSysAdminViewOnly.Name = "grpSysAdminViewOnly";
            this.grpSysAdminViewOnly.Size = new System.Drawing.Size(368, 97);
            this.grpSysAdminViewOnly.TabIndex = 136;
            this.grpSysAdminViewOnly.Text = "Sys Admin View Only";
            this.grpSysAdminViewOnly.Visible = false;
            // 
            // loc_CreatedBy_us_PK_ComboBox
            // 
            this.loc_CreatedBy_us_PK_ComboBox.BindingField = "loc_CreatedBy_us_PK";
            this.loc_CreatedBy_us_PK_ComboBox.BusinessObject = this.locationsBO1;
            this.loc_CreatedBy_us_PK_ComboBox.BusinessObjectEvaluated = true;
            this.loc_CreatedBy_us_PK_ComboBox.Location = new System.Drawing.Point(76, 31);
            this.loc_CreatedBy_us_PK_ComboBox.Name = "loc_CreatedBy_us_PK_ComboBox";
            this.loc_CreatedBy_us_PK_ComboBox.ParentContainer = this;
            this.loc_CreatedBy_us_PK_ComboBox.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.loc_CreatedBy_us_PK_ComboBox.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.loc_CreatedBy_us_PK_ComboBox.Properties.Appearance.Options.UseBackColor = true;
            this.loc_CreatedBy_us_PK_ComboBox.Properties.Appearance.Options.UseForeColor = true;
            this.loc_CreatedBy_us_PK_ComboBox.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.loc_CreatedBy_us_PK_ComboBox.Properties.ReadOnly = true;
            this.loc_CreatedBy_us_PK_ComboBox.Size = new System.Drawing.Size(122, 20);
            this.loc_CreatedBy_us_PK_ComboBox.TabIndex = 5;
            this.loc_CreatedBy_us_PK_ComboBox.TabStop = false;
            // 
            // locationsBO1
            // 
            this.locationsBO1.ParentContainer = this;
            this.locationsBO1.RowVersionOrTimestampColumn = "loc_RowVersion";
            this.locationsBO1.SynchronizingObject = this;
            this.locationsBO1.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.locationsBO1.AfterSave += new MicroFour.StrataFrame.Business.BusinessLayer.AfterSaveEventHandler(this.locationsBO1_AfterSave);
            this.locationsBO1.EditingStateChanged += new MicroFour.StrataFrame.Business.BusinessLayer.EditingStateChangedEventHandler(this.locationsBO1_EditingStateChanged);
            this.locationsBO1.Navigated += new MicroFour.StrataFrame.Business.BusinessLayer.NavigatedEventHandler(this.locationsBO1_Navigated);
            // 
            // labelControl17
            // 
            this.labelControl17.Location = new System.Drawing.Point(13, 34);
            this.labelControl17.Name = "labelControl17";
            this.labelControl17.Size = new System.Drawing.Size(54, 13);
            this.labelControl17.TabIndex = 4;
            this.labelControl17.Text = "Created By";
            // 
            // dte_sc_CreatedAt
            // 
            this.dte_sc_CreatedAt.EditValue = null;
            this.dte_sc_CreatedAt.Enabled = false;
            this.dte_sc_CreatedAt.Location = new System.Drawing.Point(197, 31);
            this.dte_sc_CreatedAt.Name = "dte_sc_CreatedAt";
            this.dte_sc_CreatedAt.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.dte_sc_CreatedAt.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.dte_sc_CreatedAt.Properties.Appearance.Options.UseBackColor = true;
            this.dte_sc_CreatedAt.Properties.Appearance.Options.UseForeColor = true;
            this.dte_sc_CreatedAt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dte_sc_CreatedAt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dte_sc_CreatedAt.Properties.DisplayFormat.FormatString = "g";
            this.dte_sc_CreatedAt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dte_sc_CreatedAt.Properties.ReadOnly = true;
            this.dte_sc_CreatedAt.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.DoubleClick;
            this.dte_sc_CreatedAt.Size = new System.Drawing.Size(158, 20);
            this.dte_sc_CreatedAt.TabIndex = 6;
            this.dte_sc_CreatedAt.TabStop = false;
            // 
            // loc_ModifiedBy_us_PK_ComboBox
            // 
            this.loc_ModifiedBy_us_PK_ComboBox.AllowHtmlTextInToolTip = DevExpress.Utils.DefaultBoolean.True;
            this.loc_ModifiedBy_us_PK_ComboBox.BindingField = "loc_ModifiedBy_us_PK";
            this.loc_ModifiedBy_us_PK_ComboBox.BusinessObject = this.locationsBO1;
            this.loc_ModifiedBy_us_PK_ComboBox.BusinessObjectEvaluated = true;
            this.loc_ModifiedBy_us_PK_ComboBox.Location = new System.Drawing.Point(76, 48);
            this.loc_ModifiedBy_us_PK_ComboBox.Name = "loc_ModifiedBy_us_PK_ComboBox";
            this.loc_ModifiedBy_us_PK_ComboBox.ParentContainer = this;
            this.loc_ModifiedBy_us_PK_ComboBox.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.loc_ModifiedBy_us_PK_ComboBox.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.loc_ModifiedBy_us_PK_ComboBox.Properties.Appearance.Options.UseBackColor = true;
            this.loc_ModifiedBy_us_PK_ComboBox.Properties.Appearance.Options.UseForeColor = true;
            this.loc_ModifiedBy_us_PK_ComboBox.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.loc_ModifiedBy_us_PK_ComboBox.Properties.ReadOnly = true;
            this.loc_ModifiedBy_us_PK_ComboBox.Size = new System.Drawing.Size(122, 20);
            this.loc_ModifiedBy_us_PK_ComboBox.TabIndex = 9;
            this.loc_ModifiedBy_us_PK_ComboBox.TabStop = false;
            // 
            // dte_sc_ModifiedAt
            // 
            this.dte_sc_ModifiedAt.EditValue = null;
            this.dte_sc_ModifiedAt.Enabled = false;
            this.dte_sc_ModifiedAt.Location = new System.Drawing.Point(197, 48);
            this.dte_sc_ModifiedAt.Name = "dte_sc_ModifiedAt";
            this.dte_sc_ModifiedAt.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.dte_sc_ModifiedAt.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.dte_sc_ModifiedAt.Properties.Appearance.Options.UseBackColor = true;
            this.dte_sc_ModifiedAt.Properties.Appearance.Options.UseForeColor = true;
            this.dte_sc_ModifiedAt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dte_sc_ModifiedAt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dte_sc_ModifiedAt.Properties.DisplayFormat.FormatString = "g";
            this.dte_sc_ModifiedAt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dte_sc_ModifiedAt.Properties.ReadOnly = true;
            this.dte_sc_ModifiedAt.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            this.dte_sc_ModifiedAt.Size = new System.Drawing.Size(158, 20);
            this.dte_sc_ModifiedAt.TabIndex = 10;
            this.dte_sc_ModifiedAt.TabStop = false;
            // 
            // labelControl14
            // 
            this.labelControl14.Location = new System.Drawing.Point(13, 51);
            this.labelControl14.Name = "labelControl14";
            this.labelControl14.Size = new System.Drawing.Size(55, 13);
            this.labelControl14.TabIndex = 8;
            this.labelControl14.Text = "Modified By";
            // 
            // txt_loc_PK
            // 
            this.txt_loc_PK.BindingField = "loc_PK";
            this.txt_loc_PK.BusinessObject = this.locationsBO1;
            this.txt_loc_PK.BusinessObjectEvaluated = true;
            this.txt_loc_PK.Location = new System.Drawing.Point(76, 67);
            this.txt_loc_PK.Name = "txt_loc_PK";
            this.txt_loc_PK.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.txt_loc_PK.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txt_loc_PK.Properties.Appearance.Options.UseBackColor = true;
            this.txt_loc_PK.Properties.Appearance.Options.UseForeColor = true;
            this.txt_loc_PK.Size = new System.Drawing.Size(60, 20);
            this.txt_loc_PK.TabIndex = 128;
            this.txt_loc_PK.TabStop = false;
            this.txt_loc_PK.Visible = false;
            // 
            // lbl_loc_PK
            // 
            this.lbl_loc_PK.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_loc_PK.Location = new System.Drawing.Point(12, 70);
            this.lbl_loc_PK.Name = "lbl_loc_PK";
            this.lbl_loc_PK.Size = new System.Drawing.Size(54, 13);
            this.lbl_loc_PK.TabIndex = 129;
            this.lbl_loc_PK.Text = "Location ID";
            this.lbl_loc_PK.Visible = false;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(15, 32);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(116, 13);
            this.labelControl1.TabIndex = 135;
            this.labelControl1.Text = "Minimum Wage Per Hour";
            // 
            // sc_PayrollWagePerHour_TextEdit
            // 
            this.sc_PayrollWagePerHour_TextEdit.BindingField = "loc_MinimumHourlyWage";
            this.sc_PayrollWagePerHour_TextEdit.BindingFormat = "c";
            this.sc_PayrollWagePerHour_TextEdit.BusinessObject = this.locationsBO1;
            this.sc_PayrollWagePerHour_TextEdit.BusinessObjectEvaluated = true;
            this.sc_PayrollWagePerHour_TextEdit.EnterMoveNextControl = true;
            this.sc_PayrollWagePerHour_TextEdit.Location = new System.Drawing.Point(140, 29);
            this.sc_PayrollWagePerHour_TextEdit.Name = "sc_PayrollWagePerHour_TextEdit";
            this.sc_PayrollWagePerHour_TextEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sc_PayrollWagePerHour_TextEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sc_PayrollWagePerHour_TextEdit.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.White;
            this.sc_PayrollWagePerHour_TextEdit.Properties.AppearanceDisabled.Options.UseBackColor = true;
            this.sc_PayrollWagePerHour_TextEdit.Properties.Mask.EditMask = "c";
            this.sc_PayrollWagePerHour_TextEdit.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.sc_PayrollWagePerHour_TextEdit.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.sc_PayrollWagePerHour_TextEdit.Size = new System.Drawing.Size(64, 20);
            this.sc_PayrollWagePerHour_TextEdit.TabIndex = 134;
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.gridControlEmailRecipients);
            this.groupControl2.Location = new System.Drawing.Point(15, 64);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(442, 161);
            this.groupControl2.TabIndex = 18;
            this.groupControl2.Text = "Sales Compensation Email Recipients";
            // 
            // gridControlEmailRecipients
            // 
            this.gridControlEmailRecipients.DataSource = this.bbsLocationsEmailRecipients;
            this.gridControlEmailRecipients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControlEmailRecipients.Location = new System.Drawing.Point(2, 22);
            this.gridControlEmailRecipients.MainView = this.gridViewEmailRecipients;
            this.gridControlEmailRecipients.Name = "gridControlEmailRecipients";
            this.gridControlEmailRecipients.Size = new System.Drawing.Size(438, 137);
            this.gridControlEmailRecipients.TabIndex = 16;
            this.gridControlEmailRecipients.UseEmbeddedNavigator = true;
            this.gridControlEmailRecipients.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewEmailRecipients});
            // 
            // bbsLocationsEmailRecipients
            // 
            this.bbsLocationsEmailRecipients.BusinessObject = this.locationsSalesCompensationEmailRecipientsBO1;
            this.bbsLocationsEmailRecipients.ParentForm = this;
            // 
            // locationsSalesCompensationEmailRecipientsBO1
            // 
            this.locationsSalesCompensationEmailRecipientsBO1.ParentBusinessObject = this.locationsBO1;
            this.locationsSalesCompensationEmailRecipientsBO1.ParentContainer = this;
            this.locationsSalesCompensationEmailRecipientsBO1.RowVersionOrTimestampColumn = "lscer_RowVersion";
            this.locationsSalesCompensationEmailRecipientsBO1.SynchronizingObject = this;
            this.locationsSalesCompensationEmailRecipientsBO1.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            // 
            // gridViewEmailRecipients
            // 
            this.gridViewEmailRecipients.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.collscer_PK,
            this.collscer_loc_PK,
            this.collscer_Description,
            this.collscer_EmailAddress,
            this.collscer_CreatedBy_us_PK,
            this.collscer_CreatedAt,
            this.collscer_ModifiedBy_us_PK,
            this.collscer_ModifiedAt,
            this.collscer_RowVersion});
            this.gridViewEmailRecipients.GridControl = this.gridControlEmailRecipients;
            this.gridViewEmailRecipients.Name = "gridViewEmailRecipients";
            this.gridViewEmailRecipients.OptionsBehavior.Editable = false;
            this.gridViewEmailRecipients.OptionsView.ColumnAutoWidth = false;
            this.gridViewEmailRecipients.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.gridViewEmailRecipients.OptionsView.ShowGroupPanel = false;
            this.gridViewEmailRecipients.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.gridViewEmailRecipients_InitNewRow);
            this.gridViewEmailRecipients.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.gridViewEmailRecipients_ValidateRow);
            // 
            // collscer_PK
            // 
            this.collscer_PK.Caption = "ID";
            this.collscer_PK.FieldName = "lscer_PK";
            this.collscer_PK.Name = "collscer_PK";
            // 
            // collscer_loc_PK
            // 
            this.collscer_loc_PK.Caption = "Location ID";
            this.collscer_loc_PK.FieldName = "lscer_loc_PK";
            this.collscer_loc_PK.Name = "collscer_loc_PK";
            // 
            // collscer_Description
            // 
            this.collscer_Description.Caption = "Description";
            this.collscer_Description.FieldName = "lscer_Description";
            this.collscer_Description.Name = "collscer_Description";
            this.collscer_Description.Visible = true;
            this.collscer_Description.VisibleIndex = 0;
            this.collscer_Description.Width = 181;
            // 
            // collscer_EmailAddress
            // 
            this.collscer_EmailAddress.Caption = "Email Address";
            this.collscer_EmailAddress.FieldName = "lscer_EmailAddress";
            this.collscer_EmailAddress.Name = "collscer_EmailAddress";
            this.collscer_EmailAddress.Visible = true;
            this.collscer_EmailAddress.VisibleIndex = 1;
            this.collscer_EmailAddress.Width = 210;
            // 
            // collscer_CreatedBy_us_PK
            // 
            this.collscer_CreatedBy_us_PK.Caption = "Created By ID";
            this.collscer_CreatedBy_us_PK.FieldName = "lscer_CreatedBy_us_PK";
            this.collscer_CreatedBy_us_PK.Name = "collscer_CreatedBy_us_PK";
            this.collscer_CreatedBy_us_PK.Width = 81;
            // 
            // collscer_CreatedAt
            // 
            this.collscer_CreatedAt.Caption = "Created At";
            this.collscer_CreatedAt.FieldName = "lscer_CreatedAt";
            this.collscer_CreatedAt.Name = "collscer_CreatedAt";
            this.collscer_CreatedAt.Width = 144;
            // 
            // collscer_ModifiedBy_us_PK
            // 
            this.collscer_ModifiedBy_us_PK.Caption = "Modified By ID";
            this.collscer_ModifiedBy_us_PK.FieldName = "lscer_ModifiedBy_us_PK";
            this.collscer_ModifiedBy_us_PK.Name = "collscer_ModifiedBy_us_PK";
            this.collscer_ModifiedBy_us_PK.Width = 78;
            // 
            // collscer_ModifiedAt
            // 
            this.collscer_ModifiedAt.Caption = "Modified At";
            this.collscer_ModifiedAt.FieldName = "lscer_ModifiedAt";
            this.collscer_ModifiedAt.Name = "collscer_ModifiedAt";
            this.collscer_ModifiedAt.Width = 147;
            // 
            // collscer_RowVersion
            // 
            this.collscer_RowVersion.Caption = "Row Version";
            this.collscer_RowVersion.FieldName = "lscer_RowVersion";
            this.collscer_RowVersion.Name = "collscer_RowVersion";
            // 
            // loc_IsInactive_CheckEdit
            // 
            this.loc_IsInactive_CheckEdit.BindingField = "loc_IsInactive";
            this.loc_IsInactive_CheckEdit.BusinessObject = this.locationsBO1;
            this.loc_IsInactive_CheckEdit.BusinessObjectEvaluated = true;
            this.loc_IsInactive_CheckEdit.Location = new System.Drawing.Point(362, 10);
            this.loc_IsInactive_CheckEdit.Name = "loc_IsInactive_CheckEdit";
            this.loc_IsInactive_CheckEdit.ParentContainer = this;
            this.loc_IsInactive_CheckEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.loc_IsInactive_CheckEdit.Properties.Appearance.Options.UseForeColor = true;
            this.loc_IsInactive_CheckEdit.Properties.Caption = "Is Inactive";
            this.loc_IsInactive_CheckEdit.Size = new System.Drawing.Size(75, 19);
            this.loc_IsInactive_CheckEdit.TabIndex = 133;
            // 
            // loc_Description_Text
            // 
            this.loc_Description_Text.BindingField = "loc_Description";
            this.loc_Description_Text.BusinessObject = this.locationsBO1;
            this.loc_Description_Text.BusinessObjectEvaluated = true;
            this.loc_Description_Text.Location = new System.Drawing.Point(140, 10);
            this.loc_Description_Text.Name = "loc_Description_Text";
            this.loc_Description_Text.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.loc_Description_Text.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.loc_Description_Text.Properties.Appearance.Options.UseBackColor = true;
            this.loc_Description_Text.Properties.Appearance.Options.UseForeColor = true;
            this.loc_Description_Text.Properties.MaxLength = 50;
            this.loc_Description_Text.Size = new System.Drawing.Size(198, 20);
            this.loc_Description_Text.TabIndex = 0;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(15, 13);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(53, 13);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Description";
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar1});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.bbtnNew,
            this.bbtnEdit,
            this.bbtnSave,
            this.bbtnUndo,
            this.bbtnViewAudits,
            this.bbtnPrintPreview,
            this.bbtnEmail});
            this.barManager1.MaxItemId = 7;
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 0;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnNew),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnEdit),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnSave),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnUndo)});
            this.bar1.OptionsBar.AllowQuickCustomization = false;
            this.bar1.OptionsBar.DisableCustomization = true;
            this.bar1.OptionsBar.DrawDragBorder = false;
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.Text = "Tools";
            // 
            // bbtnNew
            // 
            this.bbtnNew.Caption = "New";
            this.bbtnNew.Enabled = false;
            this.bbtnNew.Glyph = global::JAGManager.Properties.Resources.SFNew;
            this.bbtnNew.Id = 0;
            this.bbtnNew.Name = "bbtnNew";
            this.bbtnNew.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnNew.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnNew_ItemClick);
            // 
            // bbtnEdit
            // 
            this.bbtnEdit.Caption = "Edit";
            this.bbtnEdit.Enabled = false;
            this.bbtnEdit.Glyph = global::JAGManager.Properties.Resources.SFEdit;
            this.bbtnEdit.Id = 1;
            this.bbtnEdit.Name = "bbtnEdit";
            this.bbtnEdit.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnEdit.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnEdit_ItemClick);
            // 
            // bbtnSave
            // 
            this.bbtnSave.Caption = "Save";
            this.bbtnSave.Enabled = false;
            this.bbtnSave.Glyph = global::JAGManager.Properties.Resources.SFSave;
            this.bbtnSave.Id = 2;
            this.bbtnSave.Name = "bbtnSave";
            this.bbtnSave.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnSave.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnSave_ItemClick);
            // 
            // bbtnUndo
            // 
            this.bbtnUndo.Caption = "Undo";
            this.bbtnUndo.Enabled = false;
            this.bbtnUndo.Glyph = global::JAGManager.Properties.Resources.SFUndo;
            this.bbtnUndo.Id = 3;
            this.bbtnUndo.Name = "bbtnUndo";
            this.bbtnUndo.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnUndo.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnUndo_ItemClick);
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Size = new System.Drawing.Size(865, 26);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 528);
            this.barDockControlBottom.Size = new System.Drawing.Size(865, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 26);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 502);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(865, 26);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 502);
            // 
            // bbtnViewAudits
            // 
            this.bbtnViewAudits.Caption = "View Changes";
            this.bbtnViewAudits.Enabled = false;
            this.bbtnViewAudits.Glyph = global::JAGManager.Properties.Resources.error;
            this.bbtnViewAudits.Id = 4;
            this.bbtnViewAudits.Name = "bbtnViewAudits";
            this.bbtnViewAudits.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // bbtnPrintPreview
            // 
            this.bbtnPrintPreview.Caption = "Print Preview Report";
            this.bbtnPrintPreview.Enabled = false;
            this.bbtnPrintPreview.Glyph = global::JAGManager.Properties.Resources.printpreview;
            this.bbtnPrintPreview.Id = 5;
            this.bbtnPrintPreview.Name = "bbtnPrintPreview";
            this.bbtnPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // bbtnEmail
            // 
            this.bbtnEmail.Caption = "Email Report";
            this.bbtnEmail.Enabled = false;
            this.bbtnEmail.Glyph = global::JAGManager.Properties.Resources.mail_yellow;
            this.bbtnEmail.Id = 6;
            this.bbtnEmail.Name = "bbtnEmail";
            this.bbtnEmail.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // LocationsMaintenanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(865, 528);
            this.Controls.Add(this.PanelControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.Name = "LocationsMaintenanceForm";
            this.PrimaryBusinessObject = this.locationsBO1;
            this.Text = "Locations";
            this.Load += new System.EventHandler(this.LocationsMaintenanceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpSysAdminViewOnly)).EndInit();
            this.grpSysAdminViewOnly.ResumeLayout(false);
            this.grpSysAdminViewOnly.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loc_CreatedBy_us_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_CreatedAt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_CreatedAt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_ModifiedBy_us_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_ModifiedAt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_ModifiedAt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_loc_PK.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sc_PayrollWagePerHour_TextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControlEmailRecipients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewEmailRecipients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_IsInactive_CheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_Description_Text.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl PanelControl1;

        #endregion
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem bbtnNew;
        private DevExpress.XtraBars.BarButtonItem bbtnEdit;
        private DevExpress.XtraBars.BarButtonItem bbtnSave;
        private DevExpress.XtraBars.BarButtonItem bbtnUndo;
        private DevExpress.XtraBars.BarButtonItem bbtnViewAudits;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreview;
        private DevExpress.XtraBars.BarButtonItem bbtnEmail;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private BusinessObjects.LocationsBO locationsBO1;
        private BusinessObjects.LocationsSalesCompensationEmailRecipientsBO locationsSalesCompensationEmailRecipientsBO1;
        private MicroFour.StrataFrame.Business.BusinessBindingSource bbsLocationsEmailRecipients;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.DateEdit dte_sc_ModifiedAt;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit loc_ModifiedBy_us_PK_ComboBox;
        private DevExpress.XtraEditors.DateEdit dte_sc_CreatedAt;
        private DevExpress.XtraEditors.LabelControl labelControl14;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit loc_CreatedBy_us_PK_ComboBox;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit loc_IsInactive_CheckEdit;
        private DevExpress.XtraEditors.LabelControl labelControl17;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit txt_loc_PK;
        private DevExpress.XtraEditors.LabelControl lbl_loc_PK;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit loc_Description_Text;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_CreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_Description;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_IsInactive;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_ModifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_RowVersion;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private DevExpress.XtraGrid.GridControl gridControlEmailRecipients;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewEmailRecipients;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_PK;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_loc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_Description;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_EmailAddress;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_CreatedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_CreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_ModifiedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_ModifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_RowVersion;
        private MicroFour.StrataFrame.Business.BusinessBindingSource bbsLocationsView;
        private BusinessObjects.LocationsViewBO locationsViewBO1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit sc_PayrollWagePerHour_TextEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_CreatedBy_us_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_MinimumHourlyWage;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_ModifiedBy_us_DisplayName;
        private DevExpress.XtraEditors.GroupControl grpSysAdminViewOnly;

    }
}

