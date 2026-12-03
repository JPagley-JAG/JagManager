namespace JAGManager.Forms
{

    public partial class zz_LocationsMaintenanceFormOld : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        //Form overrides dispose to clean up the component list.
        [System.Diagnostics.DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        //Required by the Windows Form Designer
        private System.ComponentModel.IContainer components = null;

        //NOTE: The following procedure is required by the Windows Form Designer
        //It can be modified using the Windows Form Designer.  
        //Do not modify it using the code editor.
        [System.Diagnostics.DebuggerStepThrough()]
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.MaintenanceFormBarManager1 = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.MaintenanceFormBarManager(this.components);
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.gridControlEmailRecipients = new DevExpress.XtraGrid.GridControl();
            this.bbsLocationsEmailRecipients = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.locationsSalesCompensationEmailRecipientsBO1 = new JAGManager.BusinessObjects.LocationsSalesCompensationEmailRecipientsBO(this.components);
            this.locationsBO1 = new JAGManager.BusinessObjects.LocationsBO(this.components);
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
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.bbsLocationsBO = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colloc_CreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_CreatedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_GeneralManager = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_GeneralManagerEmailAddress = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_IsInactive = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_ModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_ModifiedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colloc_RowVersion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.dte_sc_ModifiedAt = new DevExpress.XtraEditors.DateEdit();
            this.loc_ModifiedBy_us_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.dte_sc_CreatedAt = new DevExpress.XtraEditors.DateEdit();
            this.labelControl14 = new DevExpress.XtraEditors.LabelControl();
            this.loc_CreatedBy_us_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.loc_IsInactive_CheckEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.labelControl17 = new DevExpress.XtraEditors.LabelControl();
            this.lbl_SysAdminViewOnly = new DevExpress.XtraEditors.LabelControl();
            this.txt_loc_PK = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.lbl_loc_PK = new DevExpress.XtraEditors.LabelControl();
            this.loc_Description_Text = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.MaintenanceFormBarManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlEmailRecipients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewEmailRecipients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_ModifiedAt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_ModifiedAt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_ModifiedBy_us_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_CreatedAt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_CreatedAt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_CreatedBy_us_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_IsInactive_CheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_loc_PK.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_Description_Text.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // MaintenanceFormBarManager1
            // 
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlTop);
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlBottom);
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlLeft);
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlRight);
            this.MaintenanceFormBarManager1.Form = this;
            this.MaintenanceFormBarManager1.IncludeDeleteButton = false;
            this.MaintenanceFormBarManager1.MaxItemId = 12;
            this.MaintenanceFormBarManager1.ParentContainer = this;
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Size = new System.Drawing.Size(685, 26);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 512);
            this.barDockControlBottom.Size = new System.Drawing.Size(685, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 26);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 486);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(685, 26);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 486);
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.groupControl2);
            this.PanelControl1.Controls.Add(this.groupControl1);
            this.PanelControl1.Controls.Add(this.panelControl2);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 26);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(685, 486);
            this.PanelControl1.TabIndex = 5;
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.gridControlEmailRecipients);
            this.groupControl2.Location = new System.Drawing.Point(5, 115);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(673, 161);
            this.groupControl2.TabIndex = 17;
            this.groupControl2.Text = "Sales Compensation Email Recipients";
            // 
            // gridControlEmailRecipients
            // 
            this.gridControlEmailRecipients.DataSource = this.bbsLocationsEmailRecipients;
            this.gridControlEmailRecipients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControlEmailRecipients.Location = new System.Drawing.Point(2, 22);
            this.gridControlEmailRecipients.MainView = this.gridViewEmailRecipients;
            this.gridControlEmailRecipients.MenuManager = this.MaintenanceFormBarManager1;
            this.gridControlEmailRecipients.Name = "gridControlEmailRecipients";
            this.gridControlEmailRecipients.Size = new System.Drawing.Size(669, 137);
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
            // locationsBO1
            // 
            this.locationsBO1.ParentContainer = this;
            this.locationsBO1.RowVersionOrTimestampColumn = "loc_RowVersion";
            this.locationsBO1.SynchronizingObject = this;
            this.locationsBO1.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.locationsBO1.AfterSave += new MicroFour.StrataFrame.Business.BusinessLayer.AfterSaveEventHandler(this.locationsBO1_AfterSave);
            this.locationsBO1.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.locationsBO1_BeforeSave);
            this.locationsBO1.EditingStateChanged += new MicroFour.StrataFrame.Business.BusinessLayer.EditingStateChangedEventHandler(this.locationsBO1_EditingStateChanged);
            this.locationsBO1.Navigated += new MicroFour.StrataFrame.Business.BusinessLayer.NavigatedEventHandler(this.locationsBO1_Navigated);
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
            this.collscer_PK.Visible = true;
            this.collscer_PK.VisibleIndex = 0;
            // 
            // collscer_loc_PK
            // 
            this.collscer_loc_PK.Caption = "Location ID";
            this.collscer_loc_PK.FieldName = "lscer_loc_PK";
            this.collscer_loc_PK.Name = "collscer_loc_PK";
            this.collscer_loc_PK.Visible = true;
            this.collscer_loc_PK.VisibleIndex = 1;
            // 
            // collscer_Description
            // 
            this.collscer_Description.Caption = "Description";
            this.collscer_Description.FieldName = "lscer_Description";
            this.collscer_Description.Name = "collscer_Description";
            this.collscer_Description.Visible = true;
            this.collscer_Description.VisibleIndex = 2;
            this.collscer_Description.Width = 212;
            // 
            // collscer_EmailAddress
            // 
            this.collscer_EmailAddress.Caption = "Email Address";
            this.collscer_EmailAddress.FieldName = "lscer_EmailAddress";
            this.collscer_EmailAddress.Name = "collscer_EmailAddress";
            this.collscer_EmailAddress.Visible = true;
            this.collscer_EmailAddress.VisibleIndex = 3;
            this.collscer_EmailAddress.Width = 210;
            // 
            // collscer_CreatedBy_us_PK
            // 
            this.collscer_CreatedBy_us_PK.Caption = "Created By ID";
            this.collscer_CreatedBy_us_PK.FieldName = "lscer_CreatedBy_us_PK";
            this.collscer_CreatedBy_us_PK.Name = "collscer_CreatedBy_us_PK";
            this.collscer_CreatedBy_us_PK.Visible = true;
            this.collscer_CreatedBy_us_PK.VisibleIndex = 4;
            this.collscer_CreatedBy_us_PK.Width = 81;
            // 
            // collscer_CreatedAt
            // 
            this.collscer_CreatedAt.Caption = "Created At";
            this.collscer_CreatedAt.FieldName = "lscer_CreatedAt";
            this.collscer_CreatedAt.Name = "collscer_CreatedAt";
            this.collscer_CreatedAt.Visible = true;
            this.collscer_CreatedAt.VisibleIndex = 5;
            this.collscer_CreatedAt.Width = 144;
            // 
            // collscer_ModifiedBy_us_PK
            // 
            this.collscer_ModifiedBy_us_PK.Caption = "Modified By ID";
            this.collscer_ModifiedBy_us_PK.FieldName = "lscer_ModifiedBy_us_PK";
            this.collscer_ModifiedBy_us_PK.Name = "collscer_ModifiedBy_us_PK";
            this.collscer_ModifiedBy_us_PK.Visible = true;
            this.collscer_ModifiedBy_us_PK.VisibleIndex = 6;
            this.collscer_ModifiedBy_us_PK.Width = 78;
            // 
            // collscer_ModifiedAt
            // 
            this.collscer_ModifiedAt.Caption = "Modified At";
            this.collscer_ModifiedAt.FieldName = "lscer_ModifiedAt";
            this.collscer_ModifiedAt.Name = "collscer_ModifiedAt";
            this.collscer_ModifiedAt.Visible = true;
            this.collscer_ModifiedAt.VisibleIndex = 7;
            this.collscer_ModifiedAt.Width = 147;
            // 
            // collscer_RowVersion
            // 
            this.collscer_RowVersion.Caption = "Row Version";
            this.collscer_RowVersion.FieldName = "lscer_RowVersion";
            this.collscer_RowVersion.Name = "collscer_RowVersion";
            this.collscer_RowVersion.Visible = true;
            this.collscer_RowVersion.VisibleIndex = 8;
            // 
            // groupControl1
            // 
            this.groupControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl1.Controls.Add(this.gridControl1);
            this.groupControl1.Location = new System.Drawing.Point(7, 276);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(673, 205);
            this.groupControl1.TabIndex = 15;
            this.groupControl1.Text = "Select a record in grid to view or edit";
            // 
            // gridControl1
            // 
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(2, 22);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.MaintenanceFormBarManager1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(669, 181);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // bbsLocationsBO
            // 
            this.bbsLocationsBO.BusinessObject = this.locationsBO1;
            this.bbsLocationsBO.ParentForm = this;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colloc_CreatedAt,
            this.colloc_CreatedBy_us_PK,
            this.colloc_Description,
            this.colloc_GeneralManager,
            this.colloc_GeneralManagerEmailAddress,
            this.colloc_IsInactive,
            this.colloc_ModifiedAt,
            this.colloc_ModifiedBy_us_PK,
            this.colloc_PK,
            this.colloc_RowVersion});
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
            // colloc_CreatedBy_us_PK
            // 
            this.colloc_CreatedBy_us_PK.Caption = "Created By ID";
            this.colloc_CreatedBy_us_PK.FieldName = "loc_CreatedBy_us_PK";
            this.colloc_CreatedBy_us_PK.Name = "colloc_CreatedBy_us_PK";
            // 
            // colloc_Description
            // 
            this.colloc_Description.Caption = "Description";
            this.colloc_Description.FieldName = "loc_Description";
            this.colloc_Description.Name = "colloc_Description";
            this.colloc_Description.Visible = true;
            this.colloc_Description.VisibleIndex = 0;
            this.colloc_Description.Width = 150;
            // 
            // colloc_GeneralManager
            // 
            this.colloc_GeneralManager.Caption = "General Manager";
            this.colloc_GeneralManager.FieldName = "loc_GeneralManager";
            this.colloc_GeneralManager.Name = "colloc_GeneralManager";
            this.colloc_GeneralManager.Visible = true;
            this.colloc_GeneralManager.VisibleIndex = 1;
            this.colloc_GeneralManager.Width = 150;
            // 
            // colloc_GeneralManagerEmailAddress
            // 
            this.colloc_GeneralManagerEmailAddress.Caption = "General Manager Email";
            this.colloc_GeneralManagerEmailAddress.FieldName = "loc_GeneralManagerEmailAddress";
            this.colloc_GeneralManagerEmailAddress.Name = "colloc_GeneralManagerEmailAddress";
            this.colloc_GeneralManagerEmailAddress.Visible = true;
            this.colloc_GeneralManagerEmailAddress.VisibleIndex = 2;
            this.colloc_GeneralManagerEmailAddress.Width = 162;
            // 
            // colloc_IsInactive
            // 
            this.colloc_IsInactive.Caption = "Is Inactive";
            this.colloc_IsInactive.FieldName = "loc_IsInactive";
            this.colloc_IsInactive.Name = "colloc_IsInactive";
            this.colloc_IsInactive.Visible = true;
            this.colloc_IsInactive.VisibleIndex = 3;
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
            // colloc_ModifiedBy_us_PK
            // 
            this.colloc_ModifiedBy_us_PK.Caption = "Modified By ID";
            this.colloc_ModifiedBy_us_PK.FieldName = "loc_ModifiedBy_us_PK";
            this.colloc_ModifiedBy_us_PK.Name = "colloc_ModifiedBy_us_PK";
            this.colloc_ModifiedBy_us_PK.Width = 103;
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
            // panelControl2
            // 
            this.panelControl2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelControl2.Controls.Add(this.dte_sc_ModifiedAt);
            this.panelControl2.Controls.Add(this.loc_ModifiedBy_us_PK_ComboBox);
            this.panelControl2.Controls.Add(this.dte_sc_CreatedAt);
            this.panelControl2.Controls.Add(this.labelControl14);
            this.panelControl2.Controls.Add(this.loc_CreatedBy_us_PK_ComboBox);
            this.panelControl2.Controls.Add(this.loc_IsInactive_CheckEdit);
            this.panelControl2.Controls.Add(this.labelControl17);
            this.panelControl2.Controls.Add(this.lbl_SysAdminViewOnly);
            this.panelControl2.Controls.Add(this.txt_loc_PK);
            this.panelControl2.Controls.Add(this.lbl_loc_PK);
            this.panelControl2.Controls.Add(this.loc_Description_Text);
            this.panelControl2.Controls.Add(this.labelControl2);
            this.panelControl2.Location = new System.Drawing.Point(5, 6);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(673, 103);
            this.panelControl2.TabIndex = 14;
            // 
            // dte_sc_ModifiedAt
            // 
            this.dte_sc_ModifiedAt.EditValue = null;
            this.dte_sc_ModifiedAt.Enabled = false;
            this.dte_sc_ModifiedAt.Location = new System.Drawing.Point(195, 55);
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
            // loc_ModifiedBy_us_PK_ComboBox
            // 
            this.loc_ModifiedBy_us_PK_ComboBox.AllowHtmlTextInToolTip = DevExpress.Utils.DefaultBoolean.True;
            this.loc_ModifiedBy_us_PK_ComboBox.BindingField = "loc_ModifiedBy_us_PK";
            this.loc_ModifiedBy_us_PK_ComboBox.BusinessObject = this.locationsBO1;
            this.loc_ModifiedBy_us_PK_ComboBox.BusinessObjectEvaluated = true;
            this.loc_ModifiedBy_us_PK_ComboBox.Location = new System.Drawing.Point(74, 55);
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
            // dte_sc_CreatedAt
            // 
            this.dte_sc_CreatedAt.EditValue = null;
            this.dte_sc_CreatedAt.Enabled = false;
            this.dte_sc_CreatedAt.Location = new System.Drawing.Point(195, 36);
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
            // labelControl14
            // 
            this.labelControl14.Location = new System.Drawing.Point(11, 58);
            this.labelControl14.Name = "labelControl14";
            this.labelControl14.Size = new System.Drawing.Size(55, 13);
            this.labelControl14.TabIndex = 8;
            this.labelControl14.Text = "Modified By";
            // 
            // loc_CreatedBy_us_PK_ComboBox
            // 
            this.loc_CreatedBy_us_PK_ComboBox.BindingField = "loc_CreatedBy_us_PK";
            this.loc_CreatedBy_us_PK_ComboBox.BusinessObject = this.locationsBO1;
            this.loc_CreatedBy_us_PK_ComboBox.BusinessObjectEvaluated = true;
            this.loc_CreatedBy_us_PK_ComboBox.Location = new System.Drawing.Point(74, 36);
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
            // loc_IsInactive_CheckEdit
            // 
            this.loc_IsInactive_CheckEdit.BindingField = "loc_IsInactive";
            this.loc_IsInactive_CheckEdit.BusinessObject = this.locationsBO1;
            this.loc_IsInactive_CheckEdit.BusinessObjectEvaluated = true;
            this.loc_IsInactive_CheckEdit.Location = new System.Drawing.Point(278, 10);
            this.loc_IsInactive_CheckEdit.MenuManager = this.MaintenanceFormBarManager1;
            this.loc_IsInactive_CheckEdit.Name = "loc_IsInactive_CheckEdit";
            this.loc_IsInactive_CheckEdit.ParentContainer = this;
            this.loc_IsInactive_CheckEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.loc_IsInactive_CheckEdit.Properties.Appearance.Options.UseForeColor = true;
            this.loc_IsInactive_CheckEdit.Properties.Caption = "Is Inactive";
            this.loc_IsInactive_CheckEdit.Size = new System.Drawing.Size(75, 19);
            this.loc_IsInactive_CheckEdit.TabIndex = 133;
            // 
            // labelControl17
            // 
            this.labelControl17.Location = new System.Drawing.Point(13, 39);
            this.labelControl17.Name = "labelControl17";
            this.labelControl17.Size = new System.Drawing.Size(54, 13);
            this.labelControl17.TabIndex = 4;
            this.labelControl17.Text = "Created By";
            // 
            // lbl_SysAdminViewOnly
            // 
            this.lbl_SysAdminViewOnly.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_SysAdminViewOnly.Location = new System.Drawing.Point(140, 77);
            this.lbl_SysAdminViewOnly.Name = "lbl_SysAdminViewOnly";
            this.lbl_SysAdminViewOnly.Size = new System.Drawing.Size(101, 13);
            this.lbl_SysAdminViewOnly.TabIndex = 130;
            this.lbl_SysAdminViewOnly.Text = "Sys Admin View Only";
            this.lbl_SysAdminViewOnly.Visible = false;
            // 
            // txt_loc_PK
            // 
            this.txt_loc_PK.BindingField = "loc_PK";
            this.txt_loc_PK.BusinessObject = this.locationsBO1;
            this.txt_loc_PK.BusinessObjectEvaluated = true;
            this.txt_loc_PK.Location = new System.Drawing.Point(74, 74);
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
            this.lbl_loc_PK.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_loc_PK.Location = new System.Drawing.Point(54, 77);
            this.lbl_loc_PK.Name = "lbl_loc_PK";
            this.lbl_loc_PK.Size = new System.Drawing.Size(12, 13);
            this.lbl_loc_PK.TabIndex = 129;
            this.lbl_loc_PK.Text = "ID";
            this.lbl_loc_PK.Visible = false;
            // 
            // loc_Description_Text
            // 
            this.loc_Description_Text.BindingField = "loc_Description";
            this.loc_Description_Text.BusinessObject = this.locationsBO1;
            this.loc_Description_Text.BusinessObjectEvaluated = true;
            this.loc_Description_Text.Location = new System.Drawing.Point(74, 10);
            this.loc_Description_Text.MenuManager = this.MaintenanceFormBarManager1;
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
            // LocationsMaintenanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(685, 512);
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
            ((System.ComponentModel.ISupportInitialize)(this.MaintenanceFormBarManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControlEmailRecipients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewEmailRecipients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_ModifiedAt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_ModifiedAt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_ModifiedBy_us_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_CreatedAt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sc_CreatedAt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_CreatedBy_us_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_IsInactive_CheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_loc_PK.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.loc_Description_Text.Properties)).EndInit();
            this.ResumeLayout(false);

        }
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.MaintenanceFormBarManager MaintenanceFormBarManager1;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraEditors.PanelControl PanelControl1;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit loc_IsInactive_CheckEdit;
        private DevExpress.XtraEditors.LabelControl lbl_SysAdminViewOnly;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit txt_loc_PK;
        private DevExpress.XtraEditors.LabelControl lbl_loc_PK;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit loc_Description_Text;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private BusinessObjects.LocationsBO locationsBO1;
        private MicroFour.StrataFrame.Business.BusinessBindingSource bbsLocationsBO;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_CreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_CreatedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_Description;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_GeneralManager;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_GeneralManagerEmailAddress;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_IsInactive;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_ModifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_ModifiedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colloc_RowVersion;
        private DevExpress.XtraEditors.DateEdit dte_sc_CreatedAt;
        private DevExpress.XtraEditors.DateEdit dte_sc_ModifiedAt;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit loc_CreatedBy_us_PK_ComboBox;
        private DevExpress.XtraEditors.LabelControl labelControl17;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit loc_ModifiedBy_us_PK_ComboBox;
        private DevExpress.XtraEditors.LabelControl labelControl14;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private DevExpress.XtraGrid.GridControl gridControlEmailRecipients;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewEmailRecipients;
        private MicroFour.StrataFrame.Business.BusinessBindingSource bbsLocationsEmailRecipients;
        private BusinessObjects.LocationsSalesCompensationEmailRecipientsBO locationsSalesCompensationEmailRecipientsBO1;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_PK;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_loc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_Description;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_EmailAddress;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_CreatedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_CreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_ModifiedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_ModifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn collscer_RowVersion;
    }
}
