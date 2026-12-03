namespace JAGManager.Forms
{

    public partial class SalesPeopleMaintenanceForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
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
            this.standaloneBarDockControl1 = new DevExpress.XtraBars.StandaloneBarDockControl();
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.labelControl24 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl14 = new DevExpress.XtraEditors.LabelControl();
            this.sp_ModifiedBy_us_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.salesPeopleBO1 = new JAGManager.BusinessObjects.SalesPeopleBO(this.components);
            this.dte_sp_ModifiedAt = new DevExpress.XtraEditors.DateEdit();
            this.labelControl17 = new DevExpress.XtraEditors.LabelControl();
            this.sp_CreatedBy_us_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.labelControl15 = new DevExpress.XtraEditors.LabelControl();
            this.dte_sp_CreatedAt = new DevExpress.XtraEditors.DateEdit();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colsp_CreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_CreatedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_CreatedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_EmailAddress = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_EmployeeNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_loc_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_loc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_ModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_ModifiedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_ModifiedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_FirstName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_LastName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_InactiveDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_IsSalesManager_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_IsBDC_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_IsService_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_IsFinance_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_IsParts_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_IsShowOnDrawBalanceReport_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.btnViewChanges = new DevExpress.XtraEditors.SimpleButton();
            this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
            this.dte_sp_InactiveDate = new DevExpress.XtraEditors.DateEdit();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.sp_IsShowOnDrawBalanceReport_CheckEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.groupControl3 = new DevExpress.XtraEditors.GroupControl();
            this.checkEdit1 = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.sp_IsBDC_CheckEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.sp_IsFinance_CheckEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.sp_IsService_CheckEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.groupControl2 = new DevExpress.XtraEditors.GroupControl();
            this.sp_SalesCompensationNote_MemoEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.MemoEdit();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.bbtnGridPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnGridGroupByLocation = new DevExpress.XtraBars.BarButtonItem();
            this.bedtStartDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.bedtEndDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit4 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.bar3 = new DevExpress.XtraBars.Bar();
            this.barDockControl1 = new DevExpress.XtraBars.BarDockControl();
            this.barDockControl2 = new DevExpress.XtraBars.BarDockControl();
            this.barDockControl3 = new DevExpress.XtraBars.BarDockControl();
            this.barDockControl4 = new DevExpress.XtraBars.BarDockControl();
            this.repositoryItemDateEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.repositoryItemDateEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.labelControl19 = new DevExpress.XtraEditors.LabelControl();
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.labelControl31 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl28 = new DevExpress.XtraEditors.LabelControl();
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.sp_us_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.sp_IsSalesManager_CheckEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.sp_LastName_Text = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.sp_loc_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.sp_EmailAddress_TextEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.sp_EmployeeNumber_Text = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.lbl_SysAdminViewOnly = new DevExpress.XtraEditors.LabelControl();
            this.txt_sp_PK = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.lbl_sp_PK = new DevExpress.XtraEditors.LabelControl();
            this.sp_FirstName_Text = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.salesPeopleViewBO1 = new JAGManager.BusinessObjects.SalesPeopleViewBO(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.MaintenanceFormBarManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sp_ModifiedBy_us_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_ModifiedAt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_ModifiedAt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_CreatedBy_us_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_CreatedAt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_CreatedAt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).BeginInit();
            this.panelControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_InactiveDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_InactiveDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsShowOnDrawBalanceReport_CheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).BeginInit();
            this.groupControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.checkEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsBDC_CheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsFinance_CheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsService_CheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).BeginInit();
            this.groupControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sp_SalesCompensationNote_MemoEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit4.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_us_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsSalesManager_CheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_LastName_Text.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_loc_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_EmailAddress_TextEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_EmployeeNumber_Text.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_sp_PK.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_FirstName_Text.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // MaintenanceFormBarManager1
            // 
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlTop);
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlBottom);
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlLeft);
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlRight);
            this.MaintenanceFormBarManager1.DockControls.Add(this.standaloneBarDockControl1);
            this.MaintenanceFormBarManager1.Form = this;
            this.MaintenanceFormBarManager1.IncludeDeleteButton = false;
            this.MaintenanceFormBarManager1.IncludeNavigationButtons = false;
            this.MaintenanceFormBarManager1.MaxItemId = 12;
            this.MaintenanceFormBarManager1.ParentContainer = this;
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Size = new System.Drawing.Size(1040, 26);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 613);
            this.barDockControlBottom.Size = new System.Drawing.Size(1040, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 26);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 587);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1040, 26);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 587);
            // 
            // standaloneBarDockControl1
            // 
            this.standaloneBarDockControl1.CausesValidation = false;
            this.standaloneBarDockControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.standaloneBarDockControl1.Location = new System.Drawing.Point(2, 22);
            this.standaloneBarDockControl1.Margin = new System.Windows.Forms.Padding(2);
            this.standaloneBarDockControl1.Name = "standaloneBarDockControl1";
            this.standaloneBarDockControl1.Size = new System.Drawing.Size(1025, 19);
            this.standaloneBarDockControl1.Text = "standaloneBarDockControl1";
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.labelControl24);
            this.PanelControl1.Controls.Add(this.labelControl14);
            this.PanelControl1.Controls.Add(this.sp_ModifiedBy_us_PK_ComboBox);
            this.PanelControl1.Controls.Add(this.dte_sp_ModifiedAt);
            this.PanelControl1.Controls.Add(this.labelControl17);
            this.PanelControl1.Controls.Add(this.sp_CreatedBy_us_PK_ComboBox);
            this.PanelControl1.Controls.Add(this.labelControl15);
            this.PanelControl1.Controls.Add(this.dte_sp_CreatedAt);
            this.PanelControl1.Controls.Add(this.groupControl1);
            this.PanelControl1.Controls.Add(this.panelControl2);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 26);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(1040, 587);
            this.PanelControl1.TabIndex = 5;
            // 
            // labelControl24
            // 
            this.labelControl24.Location = new System.Drawing.Point(686, 264);
            this.labelControl24.Name = "labelControl24";
            this.labelControl24.Size = new System.Drawing.Size(54, 13);
            this.labelControl24.TabIndex = 153;
            this.labelControl24.Text = "Modified At";
            // 
            // labelControl14
            // 
            this.labelControl14.Location = new System.Drawing.Point(454, 264);
            this.labelControl14.Name = "labelControl14";
            this.labelControl14.Size = new System.Drawing.Size(55, 13);
            this.labelControl14.TabIndex = 150;
            this.labelControl14.Text = "Modified By";
            // 
            // sp_ModifiedBy_us_PK_ComboBox
            // 
            this.sp_ModifiedBy_us_PK_ComboBox.AllowHtmlTextInToolTip = DevExpress.Utils.DefaultBoolean.True;
            this.sp_ModifiedBy_us_PK_ComboBox.BindingField = "sp_ModifiedBy_us_PK";
            this.sp_ModifiedBy_us_PK_ComboBox.BusinessObject = this.salesPeopleBO1;
            this.sp_ModifiedBy_us_PK_ComboBox.BusinessObjectEvaluated = true;
            this.sp_ModifiedBy_us_PK_ComboBox.Location = new System.Drawing.Point(523, 261);
            this.sp_ModifiedBy_us_PK_ComboBox.Name = "sp_ModifiedBy_us_PK_ComboBox";
            this.sp_ModifiedBy_us_PK_ComboBox.ParentContainer = this;
            this.sp_ModifiedBy_us_PK_ComboBox.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.sp_ModifiedBy_us_PK_ComboBox.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_ModifiedBy_us_PK_ComboBox.Properties.Appearance.Options.UseBackColor = true;
            this.sp_ModifiedBy_us_PK_ComboBox.Properties.Appearance.Options.UseForeColor = true;
            this.sp_ModifiedBy_us_PK_ComboBox.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.sp_ModifiedBy_us_PK_ComboBox.Properties.ReadOnly = true;
            this.sp_ModifiedBy_us_PK_ComboBox.Size = new System.Drawing.Size(139, 20);
            this.sp_ModifiedBy_us_PK_ComboBox.TabIndex = 151;
            this.sp_ModifiedBy_us_PK_ComboBox.TabStop = false;
            // 
            // salesPeopleBO1
            // 
            this.salesPeopleBO1.ParentContainer = this;
            this.salesPeopleBO1.RowVersionOrTimestampColumn = "sp_RowVersion";
            this.salesPeopleBO1.SynchronizingObject = this;
            this.salesPeopleBO1.UpdateConcurrencyType = MicroFour.StrataFrame.Data.ConcurrencyTypeOptions.OptimisticRowVersion;
            this.salesPeopleBO1.AfterSave += new MicroFour.StrataFrame.Business.BusinessLayer.AfterSaveEventHandler(this.salesPeopleBO1_AfterSave);
            this.salesPeopleBO1.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.salesPeopleBO1_BeforeSave);
            this.salesPeopleBO1.EditingStateChanged += new MicroFour.StrataFrame.Business.BusinessLayer.EditingStateChangedEventHandler(this.salesPeopleBO1_EditingStateChanged);
            // 
            // dte_sp_ModifiedAt
            // 
            this.dte_sp_ModifiedAt.EditValue = null;
            this.dte_sp_ModifiedAt.Enabled = false;
            this.dte_sp_ModifiedAt.Location = new System.Drawing.Point(755, 261);
            this.dte_sp_ModifiedAt.Name = "dte_sp_ModifiedAt";
            this.dte_sp_ModifiedAt.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.dte_sp_ModifiedAt.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.dte_sp_ModifiedAt.Properties.Appearance.Options.UseBackColor = true;
            this.dte_sp_ModifiedAt.Properties.Appearance.Options.UseForeColor = true;
            this.dte_sp_ModifiedAt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dte_sp_ModifiedAt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dte_sp_ModifiedAt.Properties.DisplayFormat.FormatString = "g";
            this.dte_sp_ModifiedAt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dte_sp_ModifiedAt.Properties.ReadOnly = true;
            this.dte_sp_ModifiedAt.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            this.dte_sp_ModifiedAt.Size = new System.Drawing.Size(139, 20);
            this.dte_sp_ModifiedAt.TabIndex = 152;
            this.dte_sp_ModifiedAt.TabStop = false;
            // 
            // labelControl17
            // 
            this.labelControl17.Location = new System.Drawing.Point(18, 264);
            this.labelControl17.Name = "labelControl17";
            this.labelControl17.Size = new System.Drawing.Size(54, 13);
            this.labelControl17.TabIndex = 146;
            this.labelControl17.Text = "Created By";
            // 
            // sp_CreatedBy_us_PK_ComboBox
            // 
            this.sp_CreatedBy_us_PK_ComboBox.BindingField = "sp_CreatedBy_us_PK";
            this.sp_CreatedBy_us_PK_ComboBox.BusinessObject = this.salesPeopleBO1;
            this.sp_CreatedBy_us_PK_ComboBox.BusinessObjectEvaluated = true;
            this.sp_CreatedBy_us_PK_ComboBox.Location = new System.Drawing.Point(78, 261);
            this.sp_CreatedBy_us_PK_ComboBox.Name = "sp_CreatedBy_us_PK_ComboBox";
            this.sp_CreatedBy_us_PK_ComboBox.ParentContainer = this;
            this.sp_CreatedBy_us_PK_ComboBox.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.sp_CreatedBy_us_PK_ComboBox.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_CreatedBy_us_PK_ComboBox.Properties.Appearance.Options.UseBackColor = true;
            this.sp_CreatedBy_us_PK_ComboBox.Properties.Appearance.Options.UseForeColor = true;
            this.sp_CreatedBy_us_PK_ComboBox.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.sp_CreatedBy_us_PK_ComboBox.Properties.ReadOnly = true;
            this.sp_CreatedBy_us_PK_ComboBox.Size = new System.Drawing.Size(139, 20);
            this.sp_CreatedBy_us_PK_ComboBox.TabIndex = 147;
            this.sp_CreatedBy_us_PK_ComboBox.TabStop = false;
            // 
            // labelControl15
            // 
            this.labelControl15.Location = new System.Drawing.Point(227, 264);
            this.labelControl15.Name = "labelControl15";
            this.labelControl15.Size = new System.Drawing.Size(53, 13);
            this.labelControl15.TabIndex = 149;
            this.labelControl15.Text = "Created At";
            // 
            // dte_sp_CreatedAt
            // 
            this.dte_sp_CreatedAt.EditValue = null;
            this.dte_sp_CreatedAt.Enabled = false;
            this.dte_sp_CreatedAt.Location = new System.Drawing.Point(286, 261);
            this.dte_sp_CreatedAt.Name = "dte_sp_CreatedAt";
            this.dte_sp_CreatedAt.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.dte_sp_CreatedAt.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.dte_sp_CreatedAt.Properties.Appearance.Options.UseBackColor = true;
            this.dte_sp_CreatedAt.Properties.Appearance.Options.UseForeColor = true;
            this.dte_sp_CreatedAt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dte_sp_CreatedAt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dte_sp_CreatedAt.Properties.DisplayFormat.FormatString = "g";
            this.dte_sp_CreatedAt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dte_sp_CreatedAt.Properties.ReadOnly = true;
            this.dte_sp_CreatedAt.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.DoubleClick;
            this.dte_sp_CreatedAt.Size = new System.Drawing.Size(139, 20);
            this.dte_sp_CreatedAt.TabIndex = 148;
            this.dte_sp_CreatedAt.TabStop = false;
            // 
            // groupControl1
            // 
            this.groupControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl1.Controls.Add(this.standaloneBarDockControl1);
            this.groupControl1.Controls.Add(this.gridControl1);
            this.groupControl1.Location = new System.Drawing.Point(5, 287);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(1029, 294);
            this.groupControl1.TabIndex = 14;
            this.groupControl1.Text = "Select a record in grid to view or edit";
            // 
            // gridControl1
            // 
            this.gridControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridControl1.Location = new System.Drawing.Point(2, 57);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.MaintenanceFormBarManager1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(1027, 233);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.Click += new System.EventHandler(this.gridControl1_Click);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colsp_CreatedAt,
            this.colsp_CreatedBy_us_DisplayName,
            this.colsp_CreatedBy_us_PK,
            this.colsp_EmailAddress,
            this.colsp_EmployeeNumber,
            this.colsp_loc_Description,
            this.colsp_loc_PK,
            this.colsp_ModifiedAt,
            this.colsp_ModifiedBy_us_DisplayName,
            this.colsp_ModifiedBy_us_PK,
            this.colsp_PK,
            this.colsp_FirstName,
            this.colsp_LastName,
            this.colsp_InactiveDate,
            this.colsp_IsSalesManager_YesNo,
            this.colsp_IsBDC_YesNo,
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount,
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount,
            this.colsp_IsService_YesNo,
            this.colsp_IsFinance_YesNo,
            this.colsp_IsParts_YesNo,
            this.colsp_IsShowOnDrawBalanceReport_YesNo});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colsp_LastName, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.gridView1.ShowFilterPopupListBox += new DevExpress.XtraGrid.Views.Grid.FilterPopupListBoxEventHandler(this.gridView1_ShowFilterPopupListBox);
            // 
            // colsp_CreatedAt
            // 
            this.colsp_CreatedAt.Caption = "Created At";
            this.colsp_CreatedAt.DisplayFormat.FormatString = "g";
            this.colsp_CreatedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colsp_CreatedAt.FieldName = "sp_CreatedAt";
            this.colsp_CreatedAt.Name = "colsp_CreatedAt";
            this.colsp_CreatedAt.Width = 111;
            // 
            // colsp_CreatedBy_us_DisplayName
            // 
            this.colsp_CreatedBy_us_DisplayName.Caption = "Created By";
            this.colsp_CreatedBy_us_DisplayName.FieldName = "sp_CreatedBy_us_DisplayName";
            this.colsp_CreatedBy_us_DisplayName.Name = "colsp_CreatedBy_us_DisplayName";
            this.colsp_CreatedBy_us_DisplayName.Width = 124;
            // 
            // colsp_CreatedBy_us_PK
            // 
            this.colsp_CreatedBy_us_PK.FieldName = "sp_CreatedBy_us_PK";
            this.colsp_CreatedBy_us_PK.Name = "colsp_CreatedBy_us_PK";
            // 
            // colsp_EmailAddress
            // 
            this.colsp_EmailAddress.Caption = "Email Address";
            this.colsp_EmailAddress.FieldName = "sp_EmailAddress";
            this.colsp_EmailAddress.Name = "colsp_EmailAddress";
            this.colsp_EmailAddress.Visible = true;
            this.colsp_EmailAddress.VisibleIndex = 13;
            this.colsp_EmailAddress.Width = 208;
            // 
            // colsp_EmployeeNumber
            // 
            this.colsp_EmployeeNumber.Caption = "Employee Number";
            this.colsp_EmployeeNumber.FieldName = "sp_EmployeeNumber";
            this.colsp_EmployeeNumber.Name = "colsp_EmployeeNumber";
            this.colsp_EmployeeNumber.Visible = true;
            this.colsp_EmployeeNumber.VisibleIndex = 2;
            this.colsp_EmployeeNumber.Width = 152;
            // 
            // colsp_loc_Description
            // 
            this.colsp_loc_Description.Caption = "Location";
            this.colsp_loc_Description.FieldName = "sp_loc_Description";
            this.colsp_loc_Description.Name = "colsp_loc_Description";
            this.colsp_loc_Description.Visible = true;
            this.colsp_loc_Description.VisibleIndex = 3;
            this.colsp_loc_Description.Width = 182;
            // 
            // colsp_loc_PK
            // 
            this.colsp_loc_PK.FieldName = "sp_loc_PK";
            this.colsp_loc_PK.Name = "colsp_loc_PK";
            // 
            // colsp_ModifiedAt
            // 
            this.colsp_ModifiedAt.Caption = "Modified At";
            this.colsp_ModifiedAt.DisplayFormat.FormatString = "g";
            this.colsp_ModifiedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colsp_ModifiedAt.FieldName = "sp_ModifiedAt";
            this.colsp_ModifiedAt.Name = "colsp_ModifiedAt";
            this.colsp_ModifiedAt.Width = 130;
            // 
            // colsp_ModifiedBy_us_DisplayName
            // 
            this.colsp_ModifiedBy_us_DisplayName.Caption = "Modified By";
            this.colsp_ModifiedBy_us_DisplayName.FieldName = "sp_ModifiedBy_us_DisplayName";
            this.colsp_ModifiedBy_us_DisplayName.Name = "colsp_ModifiedBy_us_DisplayName";
            this.colsp_ModifiedBy_us_DisplayName.Width = 118;
            // 
            // colsp_ModifiedBy_us_PK
            // 
            this.colsp_ModifiedBy_us_PK.FieldName = "sp_ModifiedBy_us_PK";
            this.colsp_ModifiedBy_us_PK.Name = "colsp_ModifiedBy_us_PK";
            // 
            // colsp_PK
            // 
            this.colsp_PK.Caption = "ID";
            this.colsp_PK.FieldName = "sp_PK";
            this.colsp_PK.Name = "colsp_PK";
            // 
            // colsp_FirstName
            // 
            this.colsp_FirstName.Caption = "First Name";
            this.colsp_FirstName.FieldName = "sp_FirstName";
            this.colsp_FirstName.Name = "colsp_FirstName";
            this.colsp_FirstName.Visible = true;
            this.colsp_FirstName.VisibleIndex = 1;
            this.colsp_FirstName.Width = 184;
            // 
            // colsp_LastName
            // 
            this.colsp_LastName.Caption = "Last Name";
            this.colsp_LastName.FieldName = "sp_LastName";
            this.colsp_LastName.Name = "colsp_LastName";
            this.colsp_LastName.Visible = true;
            this.colsp_LastName.VisibleIndex = 0;
            this.colsp_LastName.Width = 183;
            // 
            // colsp_InactiveDate
            // 
            this.colsp_InactiveDate.Caption = "Inactive Date";
            this.colsp_InactiveDate.FieldName = "sp_InactiveDate";
            this.colsp_InactiveDate.Name = "colsp_InactiveDate";
            this.colsp_InactiveDate.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            this.colsp_InactiveDate.Visible = true;
            this.colsp_InactiveDate.VisibleIndex = 4;
            this.colsp_InactiveDate.Width = 140;
            // 
            // colsp_IsSalesManager_YesNo
            // 
            this.colsp_IsSalesManager_YesNo.Caption = "Is Sales Mgr";
            this.colsp_IsSalesManager_YesNo.FieldName = "sp_IsSalesManager_YesNo";
            this.colsp_IsSalesManager_YesNo.Name = "colsp_IsSalesManager_YesNo";
            this.colsp_IsSalesManager_YesNo.Visible = true;
            this.colsp_IsSalesManager_YesNo.VisibleIndex = 6;
            this.colsp_IsSalesManager_YesNo.Width = 82;
            // 
            // colsp_IsBDC_YesNo
            // 
            this.colsp_IsBDC_YesNo.Caption = "Is BDC";
            this.colsp_IsBDC_YesNo.FieldName = "sp_IsBDC_YesNo";
            this.colsp_IsBDC_YesNo.Name = "colsp_IsBDC_YesNo";
            this.colsp_IsBDC_YesNo.Visible = true;
            this.colsp_IsBDC_YesNo.VisibleIndex = 7;
            // 
            // colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount
            // 
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount.Caption = "Payroll Salary";
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount.DisplayFormat.FormatString = "c";
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount.FieldName = "sp_SalesCompensationDefaultSetting_PayrollSalaryAmount";
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount.Name = "colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount";
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount.Visible = true;
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount.VisibleIndex = 11;
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount.Width = 109;
            // 
            // colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount
            // 
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount.Caption = "Payroll Salary Inc Comm";
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount.DisplayFormat.FormatString = "c";
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount.FieldName = "sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount";
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount.Name = "colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount";
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount.Visible = true;
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount.VisibleIndex = 12;
            this.colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount.Width = 137;
            // 
            // colsp_IsService_YesNo
            // 
            this.colsp_IsService_YesNo.Caption = "Is Service";
            this.colsp_IsService_YesNo.FieldName = "sp_IsService_YesNo";
            this.colsp_IsService_YesNo.Name = "colsp_IsService_YesNo";
            this.colsp_IsService_YesNo.Visible = true;
            this.colsp_IsService_YesNo.VisibleIndex = 8;
            // 
            // colsp_IsFinance_YesNo
            // 
            this.colsp_IsFinance_YesNo.Caption = "Is Finance";
            this.colsp_IsFinance_YesNo.FieldName = "sp_IsFinance_YesNo";
            this.colsp_IsFinance_YesNo.Name = "colsp_IsFinance_YesNo";
            this.colsp_IsFinance_YesNo.Visible = true;
            this.colsp_IsFinance_YesNo.VisibleIndex = 9;
            // 
            // colsp_IsParts_YesNo
            // 
            this.colsp_IsParts_YesNo.Caption = "Is Parts";
            this.colsp_IsParts_YesNo.FieldName = "sp_IsParts_YesNo";
            this.colsp_IsParts_YesNo.Name = "colsp_IsParts_YesNo";
            this.colsp_IsParts_YesNo.Visible = true;
            this.colsp_IsParts_YesNo.VisibleIndex = 10;
            // 
            // colsp_IsShowOnDrawBalanceReport_YesNo
            // 
            this.colsp_IsShowOnDrawBalanceReport_YesNo.Caption = "Show On Draw Balance  Report";
            this.colsp_IsShowOnDrawBalanceReport_YesNo.FieldName = "sp_IsShowOnDrawBalanceReport_YesNo";
            this.colsp_IsShowOnDrawBalanceReport_YesNo.Name = "colsp_IsShowOnDrawBalanceReport_YesNo";
            this.colsp_IsShowOnDrawBalanceReport_YesNo.Visible = true;
            this.colsp_IsShowOnDrawBalanceReport_YesNo.VisibleIndex = 5;
            this.colsp_IsShowOnDrawBalanceReport_YesNo.Width = 185;
            // 
            // panelControl2
            // 
            this.panelControl2.Controls.Add(this.btnViewChanges);
            this.panelControl2.Controls.Add(this.panelControl3);
            this.panelControl2.Controls.Add(this.sp_IsShowOnDrawBalanceReport_CheckEdit);
            this.panelControl2.Controls.Add(this.groupControl3);
            this.panelControl2.Controls.Add(this.groupControl2);
            this.panelControl2.Controls.Add(this.sp_us_PK_ComboBox);
            this.panelControl2.Controls.Add(this.labelControl6);
            this.panelControl2.Controls.Add(this.sp_IsSalesManager_CheckEdit);
            this.panelControl2.Controls.Add(this.labelControl5);
            this.panelControl2.Controls.Add(this.sp_LastName_Text);
            this.panelControl2.Controls.Add(this.labelControl4);
            this.panelControl2.Controls.Add(this.sp_loc_PK_ComboBox);
            this.panelControl2.Controls.Add(this.sp_EmailAddress_TextEdit);
            this.panelControl2.Controls.Add(this.labelControl3);
            this.panelControl2.Controls.Add(this.sp_EmployeeNumber_Text);
            this.panelControl2.Controls.Add(this.labelControl1);
            this.panelControl2.Controls.Add(this.lbl_SysAdminViewOnly);
            this.panelControl2.Controls.Add(this.txt_sp_PK);
            this.panelControl2.Controls.Add(this.lbl_sp_PK);
            this.panelControl2.Controls.Add(this.sp_FirstName_Text);
            this.panelControl2.Controls.Add(this.labelControl2);
            this.panelControl2.Location = new System.Drawing.Point(5, 6);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(893, 245);
            this.panelControl2.TabIndex = 13;
            // 
            // btnViewChanges
            // 
            this.btnViewChanges.Enabled = false;
            this.btnViewChanges.Image = global::JAGManager.Properties.Resources.error;
            this.btnViewChanges.Location = new System.Drawing.Point(715, 16);
            this.btnViewChanges.Name = "btnViewChanges";
            this.btnViewChanges.Size = new System.Drawing.Size(105, 23);
            this.btnViewChanges.TabIndex = 155;
            this.btnViewChanges.Text = "View Changes";
            this.btnViewChanges.Click += new System.EventHandler(this.btnViewChanges_Click);
            // 
            // panelControl3
            // 
            this.panelControl3.Controls.Add(this.dte_sp_InactiveDate);
            this.panelControl3.Controls.Add(this.labelControl7);
            this.panelControl3.Location = new System.Drawing.Point(398, 11);
            this.panelControl3.Name = "panelControl3";
            this.panelControl3.Size = new System.Drawing.Size(212, 34);
            this.panelControl3.TabIndex = 154;
            // 
            // dte_sp_InactiveDate
            // 
            this.dte_sp_InactiveDate.AllowHtmlTextInToolTip = DevExpress.Utils.DefaultBoolean.True;
            this.dte_sp_InactiveDate.EditValue = null;
            this.dte_sp_InactiveDate.Enabled = false;
            this.dte_sp_InactiveDate.EnterMoveNextControl = true;
            this.dte_sp_InactiveDate.Location = new System.Drawing.Point(84, 7);
            this.dte_sp_InactiveDate.Name = "dte_sp_InactiveDate";
            this.dte_sp_InactiveDate.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.White;
            this.dte_sp_InactiveDate.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.dte_sp_InactiveDate.Properties.AppearanceDisabled.Options.UseBackColor = true;
            this.dte_sp_InactiveDate.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.dte_sp_InactiveDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dte_sp_InactiveDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dte_sp_InactiveDate.Size = new System.Drawing.Size(115, 20);
            this.dte_sp_InactiveDate.TabIndex = 152;
            this.dte_sp_InactiveDate.TabStop = false;
            // 
            // labelControl7
            // 
            this.labelControl7.Location = new System.Drawing.Point(12, 10);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(65, 13);
            this.labelControl7.TabIndex = 153;
            this.labelControl7.Text = "Inactive Date";
            // 
            // sp_IsShowOnDrawBalanceReport_CheckEdit
            // 
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.BindingField = "sp_IsShowOnDrawBalanceReport";
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.BusinessObjectEvaluated = true;
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.Location = new System.Drawing.Point(408, 50);
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.Name = "sp_IsShowOnDrawBalanceReport_CheckEdit";
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.ParentContainer = this;
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.Properties.Caption = "Show On Draw Balance Report";
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.Size = new System.Drawing.Size(196, 19);
            this.sp_IsShowOnDrawBalanceReport_CheckEdit.TabIndex = 151;
            // 
            // groupControl3
            // 
            this.groupControl3.Controls.Add(this.checkEdit1);
            this.groupControl3.Controls.Add(this.sp_IsBDC_CheckEdit);
            this.groupControl3.Controls.Add(this.sp_IsFinance_CheckEdit);
            this.groupControl3.Controls.Add(this.sp_IsService_CheckEdit);
            this.groupControl3.Location = new System.Drawing.Point(18, 134);
            this.groupControl3.Name = "groupControl3";
            this.groupControl3.Size = new System.Drawing.Size(356, 61);
            this.groupControl3.TabIndex = 150;
            this.groupControl3.Text = "No Washout Sheets Are Created For People In These Departments";
            // 
            // checkEdit1
            // 
            this.checkEdit1.BindingField = "sp_IsParts";
            this.checkEdit1.BusinessObject = this.salesPeopleBO1;
            this.checkEdit1.BusinessObjectEvaluated = true;
            this.checkEdit1.Location = new System.Drawing.Point(263, 30);
            this.checkEdit1.MenuManager = this.MaintenanceFormBarManager1;
            this.checkEdit1.Name = "checkEdit1";
            this.checkEdit1.ParentContainer = this;
            this.checkEdit1.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.checkEdit1.Properties.Appearance.Options.UseForeColor = true;
            this.checkEdit1.Properties.Caption = "Is Parts";
            this.checkEdit1.Size = new System.Drawing.Size(62, 19);
            this.checkEdit1.TabIndex = 149;
            // 
            // sp_IsBDC_CheckEdit
            // 
            this.sp_IsBDC_CheckEdit.BindingField = "sp_IsBDC";
            this.sp_IsBDC_CheckEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_IsBDC_CheckEdit.BusinessObjectEvaluated = true;
            this.sp_IsBDC_CheckEdit.Location = new System.Drawing.Point(36, 30);
            this.sp_IsBDC_CheckEdit.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_IsBDC_CheckEdit.Name = "sp_IsBDC_CheckEdit";
            this.sp_IsBDC_CheckEdit.ParentContainer = this;
            this.sp_IsBDC_CheckEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_IsBDC_CheckEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_IsBDC_CheckEdit.Properties.Caption = "Is BDC";
            this.sp_IsBDC_CheckEdit.Size = new System.Drawing.Size(56, 19);
            this.sp_IsBDC_CheckEdit.TabIndex = 143;
            // 
            // sp_IsFinance_CheckEdit
            // 
            this.sp_IsFinance_CheckEdit.BindingField = "sp_IsFinance";
            this.sp_IsFinance_CheckEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_IsFinance_CheckEdit.BusinessObjectEvaluated = true;
            this.sp_IsFinance_CheckEdit.Location = new System.Drawing.Point(183, 30);
            this.sp_IsFinance_CheckEdit.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_IsFinance_CheckEdit.Name = "sp_IsFinance_CheckEdit";
            this.sp_IsFinance_CheckEdit.ParentContainer = this;
            this.sp_IsFinance_CheckEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_IsFinance_CheckEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_IsFinance_CheckEdit.Properties.Caption = "Is Finance";
            this.sp_IsFinance_CheckEdit.Size = new System.Drawing.Size(74, 19);
            this.sp_IsFinance_CheckEdit.TabIndex = 148;
            // 
            // sp_IsService_CheckEdit
            // 
            this.sp_IsService_CheckEdit.BindingField = "sp_IsService";
            this.sp_IsService_CheckEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_IsService_CheckEdit.BusinessObjectEvaluated = true;
            this.sp_IsService_CheckEdit.Location = new System.Drawing.Point(105, 30);
            this.sp_IsService_CheckEdit.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_IsService_CheckEdit.Name = "sp_IsService_CheckEdit";
            this.sp_IsService_CheckEdit.ParentContainer = this;
            this.sp_IsService_CheckEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_IsService_CheckEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_IsService_CheckEdit.Properties.Caption = "Is Service";
            this.sp_IsService_CheckEdit.Size = new System.Drawing.Size(70, 19);
            this.sp_IsService_CheckEdit.TabIndex = 147;
            // 
            // groupControl2
            // 
            this.groupControl2.Controls.Add(this.sp_SalesCompensationNote_MemoEdit);
            this.groupControl2.Controls.Add(this.labelControl19);
            this.groupControl2.Controls.Add(this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit);
            this.groupControl2.Controls.Add(this.labelControl31);
            this.groupControl2.Controls.Add(this.labelControl28);
            this.groupControl2.Controls.Add(this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit);
            this.groupControl2.Controls.Add(this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit);
            this.groupControl2.Location = new System.Drawing.Point(396, 79);
            this.groupControl2.Name = "groupControl2";
            this.groupControl2.Size = new System.Drawing.Size(473, 161);
            this.groupControl2.TabIndex = 146;
            this.groupControl2.Text = "Sales Compensation Default Settings";
            // 
            // sp_SalesCompensationNote_MemoEdit
            // 
            this.sp_SalesCompensationNote_MemoEdit.BindingField = "sp_SalesCompensationNote";
            this.sp_SalesCompensationNote_MemoEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_SalesCompensationNote_MemoEdit.BusinessObjectEvaluated = true;
            this.sp_SalesCompensationNote_MemoEdit.Location = new System.Drawing.Point(25, 112);
            this.sp_SalesCompensationNote_MemoEdit.MenuManager = this.barManager1;
            this.sp_SalesCompensationNote_MemoEdit.Name = "sp_SalesCompensationNote_MemoEdit";
            this.sp_SalesCompensationNote_MemoEdit.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.sp_SalesCompensationNote_MemoEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_SalesCompensationNote_MemoEdit.Properties.Appearance.Options.UseBackColor = true;
            this.sp_SalesCompensationNote_MemoEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_SalesCompensationNote_MemoEdit.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.sp_SalesCompensationNote_MemoEdit.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.sp_SalesCompensationNote_MemoEdit.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black;
            this.sp_SalesCompensationNote_MemoEdit.Properties.AppearanceFocused.Options.UseForeColor = true;
            this.sp_SalesCompensationNote_MemoEdit.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black;
            this.sp_SalesCompensationNote_MemoEdit.Properties.AppearanceReadOnly.Options.UseForeColor = true;
            this.sp_SalesCompensationNote_MemoEdit.Size = new System.Drawing.Size(306, 44);
            this.sp_SalesCompensationNote_MemoEdit.TabIndex = 152;
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar1,
            this.bar3});
            this.barManager1.DockControls.Add(this.barDockControl1);
            this.barManager1.DockControls.Add(this.barDockControl2);
            this.barManager1.DockControls.Add(this.barDockControl3);
            this.barManager1.DockControls.Add(this.barDockControl4);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.bbtnGridPrintPreview,
            this.bbtnGridGroupByLocation,
            this.bedtStartDate,
            this.bedtEndDate});
            this.barManager1.MaxItemId = 6;
            this.barManager1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemDateEdit1,
            this.repositoryItemDateEdit2,
            this.repositoryItemDateEdit3,
            this.repositoryItemDateEdit4});
            this.barManager1.StatusBar = this.bar3;
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 0;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Standalone;
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnGridPrintPreview),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnGridGroupByLocation),
            new DevExpress.XtraBars.LinkPersistInfo(this.bedtStartDate, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.bedtEndDate)});
            this.bar1.OptionsBar.AllowQuickCustomization = false;
            this.bar1.OptionsBar.DisableCustomization = true;
            this.bar1.OptionsBar.DrawDragBorder = false;
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.StandaloneBarDockControl = this.standaloneBarDockControl1;
            this.bar1.Text = "Tools";
            // 
            // bbtnGridPrintPreview
            // 
            this.bbtnGridPrintPreview.Caption = "Print Preview";
            this.bbtnGridPrintPreview.Glyph = global::JAGManager.Properties.Resources.document_view;
            this.bbtnGridPrintPreview.Id = 0;
            this.bbtnGridPrintPreview.Name = "bbtnGridPrintPreview";
            this.bbtnGridPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnGridPrintPreview.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnGridPrintPreview_ItemClick);
            // 
            // bbtnGridGroupByLocation
            // 
            this.bbtnGridGroupByLocation.Caption = "Group By Location";
            this.bbtnGridGroupByLocation.Glyph = global::JAGManager.Properties.Resources.store;
            this.bbtnGridGroupByLocation.Id = 1;
            this.bbtnGridGroupByLocation.Name = "bbtnGridGroupByLocation";
            this.bbtnGridGroupByLocation.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnGridGroupByLocation.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnGridGroupByLocation_ItemClick);
            // 
            // bedtStartDate
            // 
            this.bedtStartDate.Caption = "Inactive Date Range - Start:";
            this.bedtStartDate.Edit = this.repositoryItemDateEdit3;
            this.bedtStartDate.Id = 4;
            this.bedtStartDate.Name = "bedtStartDate";
            this.bedtStartDate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bedtStartDate.Width = 98;
            // 
            // repositoryItemDateEdit3
            // 
            this.repositoryItemDateEdit3.AutoHeight = false;
            this.repositoryItemDateEdit3.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit3.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit3.Name = "repositoryItemDateEdit3";
            // 
            // bedtEndDate
            // 
            this.bedtEndDate.Caption = "End:";
            this.bedtEndDate.Edit = this.repositoryItemDateEdit4;
            this.bedtEndDate.Id = 5;
            this.bedtEndDate.Name = "bedtEndDate";
            this.bedtEndDate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bedtEndDate.Width = 99;
            // 
            // repositoryItemDateEdit4
            // 
            this.repositoryItemDateEdit4.AutoHeight = false;
            this.repositoryItemDateEdit4.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit4.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit4.Name = "repositoryItemDateEdit4";
            // 
            // bar3
            // 
            this.bar3.BarName = "Status bar";
            this.bar3.CanDockStyle = DevExpress.XtraBars.BarCanDockStyle.Bottom;
            this.bar3.DockCol = 0;
            this.bar3.DockRow = 0;
            this.bar3.DockStyle = DevExpress.XtraBars.BarDockStyle.Bottom;
            this.bar3.OptionsBar.AllowQuickCustomization = false;
            this.bar3.OptionsBar.DrawDragBorder = false;
            this.bar3.OptionsBar.UseWholeRow = true;
            this.bar3.Text = "Status bar";
            // 
            // barDockControl1
            // 
            this.barDockControl1.CausesValidation = false;
            this.barDockControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControl1.Location = new System.Drawing.Point(0, 0);
            this.barDockControl1.Margin = new System.Windows.Forms.Padding(2);
            this.barDockControl1.Size = new System.Drawing.Size(1040, 0);
            // 
            // barDockControl2
            // 
            this.barDockControl2.CausesValidation = false;
            this.barDockControl2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControl2.Location = new System.Drawing.Point(0, 613);
            this.barDockControl2.Margin = new System.Windows.Forms.Padding(2);
            this.barDockControl2.Size = new System.Drawing.Size(1040, 22);
            // 
            // barDockControl3
            // 
            this.barDockControl3.CausesValidation = false;
            this.barDockControl3.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControl3.Location = new System.Drawing.Point(0, 0);
            this.barDockControl3.Margin = new System.Windows.Forms.Padding(2);
            this.barDockControl3.Size = new System.Drawing.Size(0, 613);
            // 
            // barDockControl4
            // 
            this.barDockControl4.CausesValidation = false;
            this.barDockControl4.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControl4.Location = new System.Drawing.Point(1040, 0);
            this.barDockControl4.Margin = new System.Windows.Forms.Padding(2);
            this.barDockControl4.Size = new System.Drawing.Size(0, 613);
            // 
            // repositoryItemDateEdit1
            // 
            this.repositoryItemDateEdit1.AutoHeight = false;
            this.repositoryItemDateEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit1.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit1.Name = "repositoryItemDateEdit1";
            // 
            // repositoryItemDateEdit2
            // 
            this.repositoryItemDateEdit2.AutoHeight = false;
            this.repositoryItemDateEdit2.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit2.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit2.Name = "repositoryItemDateEdit2";
            // 
            // labelControl19
            // 
            this.labelControl19.Location = new System.Drawing.Point(27, 93);
            this.labelControl19.Name = "labelControl19";
            this.labelControl19.Size = new System.Drawing.Size(257, 13);
            this.labelControl19.TabIndex = 153;
            this.labelControl19.Text = "Sales Compensation Note ( *** Updated Each Week )";
            // 
            // sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit
            // 
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.BindingField = "sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount" +
    "";
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.BusinessObjectEvaluated = true;
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.Location = new System.Drawing.Point(27, 23);
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.Name = "sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount" +
    "_CheckEdit";
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.ParentContainer = this;
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.Properties.Caption = "Is Do Not Apply Payroll Draw Balance Adjustment Amount ( *** Updated Each Week )";
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.Size = new System.Drawing.Size(441, 19);
            this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.TabIndex = 149;
            // 
            // labelControl31
            // 
            this.labelControl31.Location = new System.Drawing.Point(27, 70);
            this.labelControl31.Name = "labelControl31";
            this.labelControl31.Size = new System.Drawing.Size(181, 13);
            this.labelControl31.TabIndex = 148;
            this.labelControl31.Text = "Payroll Salary To Include Commissions";
            // 
            // labelControl28
            // 
            this.labelControl28.Location = new System.Drawing.Point(27, 49);
            this.labelControl28.Name = "labelControl28";
            this.labelControl28.Size = new System.Drawing.Size(65, 13);
            this.labelControl28.TabIndex = 147;
            this.labelControl28.Text = "Payroll Salary";
            // 
            // sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit
            // 
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.BindingField = "sp_SalesCompensationDefaultSetting_PayrollSalaryAmount";
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.BindingFormat = "c";
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.BusinessObjectEvaluated = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.EnterMoveNextControl = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Location = new System.Drawing.Point(98, 46);
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Name = "sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit";
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.White;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Properties.AppearanceDisabled.Options.UseBackColor = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Properties.Mask.EditMask = "c";
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Size = new System.Drawing.Size(95, 20);
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.TabIndex = 144;
            // 
            // sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit
            // 
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.BindingField = "sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount";
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.BindingFormat = "c";
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.BusinessObjectEvaluated = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.EnterMoveNextControl = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Location = new System.Drawing.Point(214, 66);
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Name = "sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEd" +
    "it";
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.White;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Properties.AppearanceDisabled.Options.UseBackColor = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Properties.Mask.EditMask = "c";
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Properties.Mask.UseMaskAsDisplayFormat = true;
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Size = new System.Drawing.Size(95, 20);
            this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.TabIndex = 145;
            // 
            // sp_us_PK_ComboBox
            // 
            this.sp_us_PK_ComboBox.BindingField = "sp_us_PK";
            this.sp_us_PK_ComboBox.BusinessObject = this.salesPeopleBO1;
            this.sp_us_PK_ComboBox.BusinessObjectEvaluated = true;
            this.sp_us_PK_ComboBox.Location = new System.Drawing.Point(124, 207);
            this.sp_us_PK_ComboBox.Name = "sp_us_PK_ComboBox";
            this.sp_us_PK_ComboBox.ParentContainer = this;
            this.sp_us_PK_ComboBox.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.sp_us_PK_ComboBox.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_us_PK_ComboBox.Properties.Appearance.Options.UseBackColor = true;
            this.sp_us_PK_ComboBox.Properties.Appearance.Options.UseForeColor = true;
            this.sp_us_PK_ComboBox.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.sp_us_PK_ComboBox.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            this.sp_us_PK_ComboBox.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.sp_us_PK_ComboBox.Size = new System.Drawing.Size(164, 20);
            this.sp_us_PK_ComboBox.TabIndex = 142;
            // 
            // labelControl6
            // 
            this.labelControl6.Location = new System.Drawing.Point(18, 210);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(60, 13);
            this.labelControl6.TabIndex = 141;
            this.labelControl6.Text = "System User";
            // 
            // sp_IsSalesManager_CheckEdit
            // 
            this.sp_IsSalesManager_CheckEdit.BindingField = "sp_IsSalesManager";
            this.sp_IsSalesManager_CheckEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_IsSalesManager_CheckEdit.BusinessObjectEvaluated = true;
            this.sp_IsSalesManager_CheckEdit.Location = new System.Drawing.Point(123, 109);
            this.sp_IsSalesManager_CheckEdit.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_IsSalesManager_CheckEdit.Name = "sp_IsSalesManager_CheckEdit";
            this.sp_IsSalesManager_CheckEdit.ParentContainer = this;
            this.sp_IsSalesManager_CheckEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_IsSalesManager_CheckEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_IsSalesManager_CheckEdit.Properties.Caption = "Is Sales Manager";
            this.sp_IsSalesManager_CheckEdit.Size = new System.Drawing.Size(118, 19);
            this.sp_IsSalesManager_CheckEdit.TabIndex = 140;
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(15, 32);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(50, 13);
            this.labelControl5.TabIndex = 139;
            this.labelControl5.Text = "Last Name";
            // 
            // sp_LastName_Text
            // 
            this.sp_LastName_Text.BindingField = "sp_LastName";
            this.sp_LastName_Text.BusinessObject = this.salesPeopleBO1;
            this.sp_LastName_Text.BusinessObjectEvaluated = true;
            this.sp_LastName_Text.Location = new System.Drawing.Point(121, 29);
            this.sp_LastName_Text.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_LastName_Text.Name = "sp_LastName_Text";
            this.sp_LastName_Text.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.sp_LastName_Text.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_LastName_Text.Properties.Appearance.Options.UseBackColor = true;
            this.sp_LastName_Text.Properties.Appearance.Options.UseForeColor = true;
            this.sp_LastName_Text.Properties.MaxLength = 50;
            this.sp_LastName_Text.Size = new System.Drawing.Size(253, 20);
            this.sp_LastName_Text.TabIndex = 1;
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(15, 69);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(40, 13);
            this.labelControl4.TabIndex = 137;
            this.labelControl4.Text = "Location";
            // 
            // sp_loc_PK_ComboBox
            // 
            this.sp_loc_PK_ComboBox.BindingField = "sp_loc_PK";
            this.sp_loc_PK_ComboBox.BusinessObject = this.salesPeopleBO1;
            this.sp_loc_PK_ComboBox.BusinessObjectEvaluated = true;
            this.sp_loc_PK_ComboBox.Location = new System.Drawing.Point(121, 67);
            this.sp_loc_PK_ComboBox.Name = "sp_loc_PK_ComboBox";
            this.sp_loc_PK_ComboBox.ParentContainer = this;
            this.sp_loc_PK_ComboBox.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.sp_loc_PK_ComboBox.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_loc_PK_ComboBox.Properties.Appearance.Options.UseBackColor = true;
            this.sp_loc_PK_ComboBox.Properties.Appearance.Options.UseForeColor = true;
            this.sp_loc_PK_ComboBox.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.sp_loc_PK_ComboBox.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            this.sp_loc_PK_ComboBox.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.sp_loc_PK_ComboBox.Size = new System.Drawing.Size(253, 20);
            this.sp_loc_PK_ComboBox.TabIndex = 3;
            // 
            // sp_EmailAddress_TextEdit
            // 
            this.sp_EmailAddress_TextEdit.BindingField = "sp_EmailAddress";
            this.sp_EmailAddress_TextEdit.BusinessObject = this.salesPeopleBO1;
            this.sp_EmailAddress_TextEdit.BusinessObjectEvaluated = true;
            this.sp_EmailAddress_TextEdit.Location = new System.Drawing.Point(121, 86);
            this.sp_EmailAddress_TextEdit.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_EmailAddress_TextEdit.Name = "sp_EmailAddress_TextEdit";
            this.sp_EmailAddress_TextEdit.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.sp_EmailAddress_TextEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_EmailAddress_TextEdit.Properties.Appearance.Options.UseBackColor = true;
            this.sp_EmailAddress_TextEdit.Properties.Appearance.Options.UseForeColor = true;
            this.sp_EmailAddress_TextEdit.Properties.MaxLength = 50;
            this.sp_EmailAddress_TextEdit.Size = new System.Drawing.Size(253, 20);
            this.sp_EmailAddress_TextEdit.TabIndex = 4;
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(15, 88);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(66, 13);
            this.labelControl3.TabIndex = 134;
            this.labelControl3.Text = "Email Address";
            // 
            // sp_EmployeeNumber_Text
            // 
            this.sp_EmployeeNumber_Text.BindingField = "sp_EmployeeNumber";
            this.sp_EmployeeNumber_Text.BusinessObject = this.salesPeopleBO1;
            this.sp_EmployeeNumber_Text.BusinessObjectEvaluated = true;
            this.sp_EmployeeNumber_Text.Location = new System.Drawing.Point(121, 48);
            this.sp_EmployeeNumber_Text.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_EmployeeNumber_Text.Name = "sp_EmployeeNumber_Text";
            this.sp_EmployeeNumber_Text.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.sp_EmployeeNumber_Text.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_EmployeeNumber_Text.Properties.Appearance.Options.UseBackColor = true;
            this.sp_EmployeeNumber_Text.Properties.Appearance.Options.UseForeColor = true;
            this.sp_EmployeeNumber_Text.Properties.MaxLength = 50;
            this.sp_EmployeeNumber_Text.Size = new System.Drawing.Size(253, 20);
            this.sp_EmployeeNumber_Text.TabIndex = 2;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(15, 51);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(86, 13);
            this.labelControl1.TabIndex = 131;
            this.labelControl1.Text = "Employee Number";
            // 
            // lbl_SysAdminViewOnly
            // 
            this.lbl_SysAdminViewOnly.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_SysAdminViewOnly.Location = new System.Drawing.Point(764, 58);
            this.lbl_SysAdminViewOnly.Name = "lbl_SysAdminViewOnly";
            this.lbl_SysAdminViewOnly.Size = new System.Drawing.Size(100, 13);
            this.lbl_SysAdminViewOnly.TabIndex = 130;
            this.lbl_SysAdminViewOnly.Text = "<< Admin View Only";
            this.lbl_SysAdminViewOnly.Visible = false;
            // 
            // txt_sp_PK
            // 
            this.txt_sp_PK.BindingField = "sp_PK";
            this.txt_sp_PK.BusinessObject = this.salesPeopleBO1;
            this.txt_sp_PK.BusinessObjectEvaluated = true;
            this.txt_sp_PK.Location = new System.Drawing.Point(715, 55);
            this.txt_sp_PK.Name = "txt_sp_PK";
            this.txt_sp_PK.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.txt_sp_PK.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.txt_sp_PK.Properties.Appearance.Options.UseBackColor = true;
            this.txt_sp_PK.Properties.Appearance.Options.UseForeColor = true;
            this.txt_sp_PK.Size = new System.Drawing.Size(43, 20);
            this.txt_sp_PK.TabIndex = 128;
            this.txt_sp_PK.TabStop = false;
            this.txt_sp_PK.Visible = false;
            // 
            // lbl_sp_PK
            // 
            this.lbl_sp_PK.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_sp_PK.Location = new System.Drawing.Point(697, 58);
            this.lbl_sp_PK.Name = "lbl_sp_PK";
            this.lbl_sp_PK.Size = new System.Drawing.Size(12, 13);
            this.lbl_sp_PK.TabIndex = 129;
            this.lbl_sp_PK.Text = "ID";
            this.lbl_sp_PK.Visible = false;
            // 
            // sp_FirstName_Text
            // 
            this.sp_FirstName_Text.BindingField = "sp_FirstName";
            this.sp_FirstName_Text.BusinessObject = this.salesPeopleBO1;
            this.sp_FirstName_Text.BusinessObjectEvaluated = true;
            this.sp_FirstName_Text.Location = new System.Drawing.Point(121, 10);
            this.sp_FirstName_Text.MenuManager = this.MaintenanceFormBarManager1;
            this.sp_FirstName_Text.Name = "sp_FirstName_Text";
            this.sp_FirstName_Text.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.sp_FirstName_Text.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.sp_FirstName_Text.Properties.Appearance.Options.UseBackColor = true;
            this.sp_FirstName_Text.Properties.Appearance.Options.UseForeColor = true;
            this.sp_FirstName_Text.Properties.MaxLength = 50;
            this.sp_FirstName_Text.Size = new System.Drawing.Size(253, 20);
            this.sp_FirstName_Text.TabIndex = 0;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(15, 13);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(51, 13);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "First Name";
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.salesPeopleViewBO1;
            this.businessBindingSource1.ParentForm = this;
            // 
            // salesPeopleViewBO1
            // 
            this.salesPeopleViewBO1.ParentContainer = this;
            this.salesPeopleViewBO1.SynchronizingObject = this;
            // 
            // SalesPeopleMaintenanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 635);
            this.Controls.Add(this.PanelControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Controls.Add(this.barDockControl3);
            this.Controls.Add(this.barDockControl4);
            this.Controls.Add(this.barDockControl2);
            this.Controls.Add(this.barDockControl1);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.Name = "SalesPeopleMaintenanceForm";
            this.PrimaryBusinessObject = this.salesPeopleBO1;
            this.Text = "Sales People";
            this.Load += new System.EventHandler(this.SalesPeopleMaintenanceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.MaintenanceFormBarManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            this.PanelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sp_ModifiedBy_us_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_ModifiedAt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_ModifiedAt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_CreatedBy_us_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_CreatedAt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_CreatedAt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).EndInit();
            this.panelControl3.ResumeLayout(false);
            this.panelControl3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_InactiveDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_sp_InactiveDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsShowOnDrawBalanceReport_CheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl3)).EndInit();
            this.groupControl3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.checkEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsBDC_CheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsFinance_CheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsService_CheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl2)).EndInit();
            this.groupControl2.ResumeLayout(false);
            this.groupControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sp_SalesCompensationNote_MemoEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit4.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_us_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_IsSalesManager_CheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_LastName_Text.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_loc_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_EmailAddress_TextEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_EmployeeNumber_Text.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txt_sp_PK.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sp_FirstName_Text.Properties)).EndInit();
            this.ResumeLayout(false);

        }
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.MaintenanceFormBarManager MaintenanceFormBarManager1;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraEditors.PanelControl PanelControl1;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit sp_EmailAddress_TextEdit;
        private BusinessObjects.SalesPeopleBO salesPeopleBO1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit sp_EmployeeNumber_Text;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl lbl_SysAdminViewOnly;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit txt_sp_PK;
        private DevExpress.XtraEditors.LabelControl lbl_sp_PK;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit sp_FirstName_Text;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit sp_loc_PK_ComboBox;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private BusinessObjects.SalesPeopleViewBO salesPeopleViewBO1;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_CreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_CreatedBy_us_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_CreatedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_EmailAddress;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_EmployeeNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_loc_Description;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_loc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_ModifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_ModifiedBy_us_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_ModifiedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_PK;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit sp_LastName_Text;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_FirstName;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_LastName;
        private DevExpress.XtraBars.StandaloneBarDockControl standaloneBarDockControl1;
        private DevExpress.XtraBars.BarDockControl barDockControl3;
        private DevExpress.XtraBars.BarDockControl barDockControl4;
        private DevExpress.XtraBars.BarDockControl barDockControl2;
        private DevExpress.XtraBars.BarDockControl barDockControl1;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem bbtnGridPrintPreview;
        private DevExpress.XtraBars.Bar bar3;
        private DevExpress.XtraBars.BarButtonItem bbtnGridGroupByLocation;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_InactiveDate;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_IsSalesManager_YesNo;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit sp_IsSalesManager_CheckEdit;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit sp_us_PK_ComboBox;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit sp_IsBDC_CheckEdit;
        private DevExpress.XtraEditors.GroupControl groupControl2;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit sp_SalesCompensationDefaultSetting_PayrollSalaryAmount_TextEdit;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount_TextEdit;
        private DevExpress.XtraEditors.LabelControl labelControl28;
        private DevExpress.XtraEditors.LabelControl labelControl31;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_IsBDC_YesNo;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount_CheckEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_SalesCompensationDefaultSetting_PayrollSalaryAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit sp_IsService_CheckEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_IsService_YesNo;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_IsFinance_YesNo;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit sp_IsFinance_CheckEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_IsParts_YesNo;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit checkEdit1;
        private DevExpress.XtraEditors.GroupControl groupControl3;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit sp_IsShowOnDrawBalanceReport_CheckEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_IsShowOnDrawBalanceReport_YesNo;
        private DevExpress.XtraEditors.LabelControl labelControl19;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.MemoEdit sp_SalesCompensationNote_MemoEdit;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.DateEdit dte_sp_InactiveDate;
        private DevExpress.XtraEditors.PanelControl panelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl17;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit sp_CreatedBy_us_PK_ComboBox;
        private DevExpress.XtraEditors.LabelControl labelControl15;
        private DevExpress.XtraEditors.DateEdit dte_sp_CreatedAt;
        private DevExpress.XtraEditors.LabelControl labelControl24;
        private DevExpress.XtraEditors.LabelControl labelControl14;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit sp_ModifiedBy_us_PK_ComboBox;
        private DevExpress.XtraEditors.DateEdit dte_sp_ModifiedAt;
        private DevExpress.XtraEditors.SimpleButton btnViewChanges;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit2;
        private DevExpress.XtraBars.BarEditItem bedtStartDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit3;
        private DevExpress.XtraBars.BarEditItem bedtEndDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit4;
    }
}
