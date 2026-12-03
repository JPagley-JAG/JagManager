namespace JAGManager.Forms
{
    partial class SalesCompensationExportForm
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
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.barTools = new DevExpress.XtraBars.Bar();
            this.bedtStartDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.bedtEndDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.bbtnFillByDateRange = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.bbtnAddSalesCompensationRecords = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnEmail = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnImportSpiffs = new DevExpress.XtraBars.BarButtonItem();
            this.bedtPayrollDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.bbtnDrawBalanceReport = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnEmailDrawBalanceReport = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnEmailReportsToUser = new DevExpress.XtraBars.BarButtonItem();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colsc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollDrawBalanceAdjustmentAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEditN2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colsc_PayrollHours = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_DrawBalanceAdjustmentAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_FirstName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_LastName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_EmployeeNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_loc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_loc_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollSalaryAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollTrainingSalaryAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollBasePayDescription = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollBasePay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollGrossPay = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_Details_ARTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_Details_SpiffTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_Details_MonthEndSpiffTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_Details_SalesPersonCommissionsChristmasClubBalance = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_Details_CommissionsTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_Details_CommissionsChristmasClubTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_SalesPersonDrawBalanceAdjustmentAmountSum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollDrawMinusAdjustmentAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollSalaryToIncludeCommissionsAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_ChristmasClubAdjustmentAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_InactiveDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollHourlyWageTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollWagePerHour = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_EmailAddress = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_Note = new DevExpress.XtraGrid.Columns.GridColumn();
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.salesCompensationExportViewBO1 = new JAGManager.BusinessObjects.SalesCompensationExportViewBO(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditN2)).BeginInit();
            this.SuspendLayout();
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.barTools});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.bbtnAddSalesCompensationRecords,
            this.bbtnRefresh,
            this.bbtnEmail,
            this.bbtnPrintPreview,
            this.bbtnImportSpiffs,
            this.bedtStartDate,
            this.bedtEndDate,
            this.bbtnFillByDateRange,
            this.bedtPayrollDate,
            this.bbtnDrawBalanceReport,
            this.bbtnEmailDrawBalanceReport,
            this.bbtnEmailReportsToUser});
            this.barManager1.MaxItemId = 13;
            this.barManager1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemDateEdit1,
            this.repositoryItemDateEdit2,
            this.repositoryItemDateEdit3,
            this.repositoryItemTextEdit1});
            // 
            // barTools
            // 
            this.barTools.BarName = "Tools";
            this.barTools.DockCol = 0;
            this.barTools.DockRow = 0;
            this.barTools.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.barTools.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.bedtStartDate),
            new DevExpress.XtraBars.LinkPersistInfo(this.bedtEndDate),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnFillByDateRange),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnRefresh, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnPrintPreview)});
            this.barTools.OptionsBar.AllowQuickCustomization = false;
            this.barTools.OptionsBar.DrawDragBorder = false;
            this.barTools.OptionsBar.MultiLine = true;
            this.barTools.OptionsBar.UseWholeRow = true;
            this.barTools.Text = "Tools";
            // 
            // bedtStartDate
            // 
            this.bedtStartDate.Caption = "Payroll Date Range - Start:";
            this.bedtStartDate.Edit = this.repositoryItemDateEdit1;
            this.bedtStartDate.Id = 5;
            this.bedtStartDate.Name = "bedtStartDate";
            this.bedtStartDate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bedtStartDate.Width = 96;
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
            // bedtEndDate
            // 
            this.bedtEndDate.Caption = "End:";
            this.bedtEndDate.Edit = this.repositoryItemDateEdit2;
            this.bedtEndDate.Id = 6;
            this.bedtEndDate.Name = "bedtEndDate";
            this.bedtEndDate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bedtEndDate.Width = 92;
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
            // bbtnFillByDateRange
            // 
            this.bbtnFillByDateRange.Caption = "Fill Grid By Date Range";
            this.bbtnFillByDateRange.Glyph = global::JAGManager.Properties.Resources.document_into;
            this.bbtnFillByDateRange.Hint = "Fill grid by date range.";
            this.bbtnFillByDateRange.Id = 7;
            this.bbtnFillByDateRange.Name = "bbtnFillByDateRange";
            this.bbtnFillByDateRange.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnFillByDateRange.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnFillByDateRange_ItemClick);
            // 
            // bbtnRefresh
            // 
            this.bbtnRefresh.Caption = "Refresh";
            this.bbtnRefresh.Glyph = global::JAGManager.Properties.Resources.arrow_refresh;
            this.bbtnRefresh.Id = 1;
            this.bbtnRefresh.Name = "bbtnRefresh";
            this.bbtnRefresh.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnRefresh.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // bbtnPrintPreview
            // 
            this.bbtnPrintPreview.Caption = "Print Preview To Export";
            this.bbtnPrintPreview.Glyph = global::JAGManager.Properties.Resources.document_view;
            this.bbtnPrintPreview.Hint = "Print Preview Reports For Records Showing In Grid";
            this.bbtnPrintPreview.Id = 3;
            this.bbtnPrintPreview.Name = "bbtnPrintPreview";
            this.bbtnPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnPrintPreview.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnPrintPreview_ItemClick);
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Size = new System.Drawing.Size(1254, 26);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 605);
            this.barDockControlBottom.Size = new System.Drawing.Size(1254, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 26);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 579);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1254, 26);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 579);
            // 
            // bbtnAddSalesCompensationRecords
            // 
            this.bbtnAddSalesCompensationRecords.Caption = "Add By Payroll Date";
            this.bbtnAddSalesCompensationRecords.Glyph = global::JAGManager.Properties.Resources.SFNew;
            this.bbtnAddSalesCompensationRecords.Hint = "Add new records for ALL active sales people by payroll date";
            this.bbtnAddSalesCompensationRecords.Id = 0;
            this.bbtnAddSalesCompensationRecords.Name = "bbtnAddSalesCompensationRecords";
            this.bbtnAddSalesCompensationRecords.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // bbtnEmail
            // 
            this.bbtnEmail.Caption = "Email Reports";
            this.bbtnEmail.Glyph = global::JAGManager.Properties.Resources.mail_yellow;
            this.bbtnEmail.Hint = "Email Reports For Records Showing In Grid";
            this.bbtnEmail.Id = 2;
            this.bbtnEmail.Name = "bbtnEmail";
            this.bbtnEmail.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // bbtnImportSpiffs
            // 
            this.bbtnImportSpiffs.Caption = "Import Spiffs";
            this.bbtnImportSpiffs.Glyph = global::JAGManager.Properties.Resources.element_into;
            this.bbtnImportSpiffs.Hint = "Import Spiffs For Records Showing In Grid";
            this.bbtnImportSpiffs.Id = 4;
            this.bbtnImportSpiffs.Name = "bbtnImportSpiffs";
            this.bbtnImportSpiffs.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnImportSpiffs.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // 
            // bedtPayrollDate
            // 
            this.bedtPayrollDate.Caption = "barEditItem1";
            this.bedtPayrollDate.Edit = this.repositoryItemDateEdit3;
            this.bedtPayrollDate.Id = 8;
            this.bedtPayrollDate.Name = "bedtPayrollDate";
            this.bedtPayrollDate.Width = 102;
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
            // bbtnDrawBalanceReport
            // 
            this.bbtnDrawBalanceReport.Caption = "Print Preview Draw Balance Report";
            this.bbtnDrawBalanceReport.Glyph = global::JAGManager.Properties.Resources.document_view;
            this.bbtnDrawBalanceReport.Hint = "Print Preview Report For The Payroll Date";
            this.bbtnDrawBalanceReport.Id = 9;
            this.bbtnDrawBalanceReport.Name = "bbtnDrawBalanceReport";
            this.bbtnDrawBalanceReport.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // bbtnEmailDrawBalanceReport
            // 
            this.bbtnEmailDrawBalanceReport.Caption = "Email Draw Balance Report";
            this.bbtnEmailDrawBalanceReport.Glyph = global::JAGManager.Properties.Resources.mail_yellow;
            this.bbtnEmailDrawBalanceReport.Id = 10;
            this.bbtnEmailDrawBalanceReport.Name = "bbtnEmailDrawBalanceReport";
            this.bbtnEmailDrawBalanceReport.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // bbtnEmailReportsToUser
            // 
            this.bbtnEmailReportsToUser.Caption = "Email Reports To User";
            this.bbtnEmailReportsToUser.Glyph = global::JAGManager.Properties.Resources.mail_yellow;
            this.bbtnEmailReportsToUser.Hint = "Email the user the Sales Compensation reports";
            this.bbtnEmailReportsToUser.Id = 11;
            this.bbtnEmailReportsToUser.Name = "bbtnEmailReportsToUser";
            this.bbtnEmailReportsToUser.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.AutoHeight = false;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.gridControl1);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl1.Location = new System.Drawing.Point(0, 26);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1254, 579);
            this.panelControl1.TabIndex = 4;
            // 
            // gridControl1
            // 
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(2, 2);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.barManager1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEditN2});
            this.gridControl1.Size = new System.Drawing.Size(1250, 575);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colsc_PK,
            this.colsc_PayrollDate,
            this.colsc_PayrollDrawBalanceAdjustmentAmount,
            this.colsc_PayrollHours,
            this.colsc_DrawBalanceAdjustmentAmount,
            this.colsc_sp_PK,
            this.colsc_sp_FirstName,
            this.colsc_sp_LastName,
            this.colsc_sp_DisplayName,
            this.colsc_sp_EmployeeNumber,
            this.colsc_sp_loc_PK,
            this.colsc_sp_loc_Description,
            this.colsc_PayrollSalaryAmount,
            this.colsc_PayrollTrainingSalaryAmount,
            this.colsc_PayrollBasePayDescription,
            this.colsc_PayrollBasePay,
            this.colsc_PayrollGrossPay,
            this.colsc_Details_ARTotal,
            this.colsc_Details_SpiffTotal,
            this.colsc_Details_MonthEndSpiffTotal,
            this.colsc_Details_SalesPersonCommissionsChristmasClubBalance,
            this.colsc_Details_CommissionsTotal,
            this.colsc_Details_CommissionsChristmasClubTotal,
            this.colsc_SalesPersonDrawBalanceAdjustmentAmountSum,
            this.colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum,
            this.colsc_PayrollDrawMinusAdjustmentAmount,
            this.colsc_PayrollSalaryToIncludeCommissionsAmount,
            this.colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal,
            this.colsc_ChristmasClubAdjustmentAmount,
            this.colsc_sp_InactiveDate,
            this.colsc_PayrollHourlyWageTotal,
            this.colsc_PayrollWagePerHour,
            this.colsc_sp_EmailAddress,
            this.colsc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount,
            this.colsc_Note});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colsc_sp_loc_Description, DevExpress.Data.ColumnSortOrder.Ascending)});
            // 
            // colsc_PK
            // 
            this.colsc_PK.FieldName = "sc_PK";
            this.colsc_PK.Name = "colsc_PK";
            this.colsc_PK.Width = 69;
            // 
            // colsc_PayrollDate
            // 
            this.colsc_PayrollDate.Caption = "Payroll Date";
            this.colsc_PayrollDate.FieldName = "sc_PayrollDate";
            this.colsc_PayrollDate.Name = "colsc_PayrollDate";
            this.colsc_PayrollDate.Visible = true;
            this.colsc_PayrollDate.VisibleIndex = 1;
            this.colsc_PayrollDate.Width = 119;
            // 
            // colsc_PayrollDrawBalanceAdjustmentAmount
            // 
            this.colsc_PayrollDrawBalanceAdjustmentAmount.Caption = "Payroll Draw Adjustment";
            this.colsc_PayrollDrawBalanceAdjustmentAmount.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollDrawBalanceAdjustmentAmount.FieldName = "sc_PayrollDrawBalanceAdjustmentAmount";
            this.colsc_PayrollDrawBalanceAdjustmentAmount.Name = "colsc_PayrollDrawBalanceAdjustmentAmount";
            this.colsc_PayrollDrawBalanceAdjustmentAmount.Visible = true;
            this.colsc_PayrollDrawBalanceAdjustmentAmount.VisibleIndex = 5;
            this.colsc_PayrollDrawBalanceAdjustmentAmount.Width = 131;
            // 
            // repositoryItemTextEditN2
            // 
            this.repositoryItemTextEditN2.AutoHeight = false;
            this.repositoryItemTextEditN2.DisplayFormat.FormatString = "n2";
            this.repositoryItemTextEditN2.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.repositoryItemTextEditN2.Name = "repositoryItemTextEditN2";
            // 
            // colsc_PayrollHours
            // 
            this.colsc_PayrollHours.Caption = "Payroll Hours";
            this.colsc_PayrollHours.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollHours.FieldName = "sc_PayrollHours";
            this.colsc_PayrollHours.Name = "colsc_PayrollHours";
            this.colsc_PayrollHours.Visible = true;
            this.colsc_PayrollHours.VisibleIndex = 3;
            this.colsc_PayrollHours.Width = 94;
            // 
            // colsc_DrawBalanceAdjustmentAmount
            // 
            this.colsc_DrawBalanceAdjustmentAmount.Caption = "Draw Balance Adjustment Amount";
            this.colsc_DrawBalanceAdjustmentAmount.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_DrawBalanceAdjustmentAmount.FieldName = "sc_DrawBalanceAdjustmentAmount";
            this.colsc_DrawBalanceAdjustmentAmount.Name = "colsc_DrawBalanceAdjustmentAmount";
            this.colsc_DrawBalanceAdjustmentAmount.Width = 217;
            // 
            // colsc_sp_PK
            // 
            this.colsc_sp_PK.Caption = "PK";
            this.colsc_sp_PK.FieldName = "sc_sp_PK";
            this.colsc_sp_PK.Name = "colsc_sp_PK";
            this.colsc_sp_PK.Width = 20;
            // 
            // colsc_sp_FirstName
            // 
            this.colsc_sp_FirstName.Caption = "First Name";
            this.colsc_sp_FirstName.FieldName = "sc_sp_FirstName";
            this.colsc_sp_FirstName.Name = "colsc_sp_FirstName";
            this.colsc_sp_FirstName.Width = 20;
            // 
            // colsc_sp_LastName
            // 
            this.colsc_sp_LastName.Caption = "Last Name";
            this.colsc_sp_LastName.FieldName = "sc_sp_LastName";
            this.colsc_sp_LastName.Name = "colsc_sp_LastName";
            this.colsc_sp_LastName.Width = 20;
            // 
            // colsc_sp_DisplayName
            // 
            this.colsc_sp_DisplayName.Caption = "Salesperson Name";
            this.colsc_sp_DisplayName.FieldName = "sc_sp_DisplayName";
            this.colsc_sp_DisplayName.Name = "colsc_sp_DisplayName";
            this.colsc_sp_DisplayName.Visible = true;
            this.colsc_sp_DisplayName.VisibleIndex = 0;
            this.colsc_sp_DisplayName.Width = 142;
            // 
            // colsc_sp_EmployeeNumber
            // 
            this.colsc_sp_EmployeeNumber.Caption = "Employee #";
            this.colsc_sp_EmployeeNumber.FieldName = "sc_sp_EmployeeNumber";
            this.colsc_sp_EmployeeNumber.Name = "colsc_sp_EmployeeNumber";
            this.colsc_sp_EmployeeNumber.Width = 83;
            // 
            // colsc_sp_loc_PK
            // 
            this.colsc_sp_loc_PK.Caption = "Location PK";
            this.colsc_sp_loc_PK.FieldName = "sc_sp_loc_PK";
            this.colsc_sp_loc_PK.Name = "colsc_sp_loc_PK";
            this.colsc_sp_loc_PK.Width = 20;
            // 
            // colsc_sp_loc_Description
            // 
            this.colsc_sp_loc_Description.Caption = "Location";
            this.colsc_sp_loc_Description.FieldName = "sc_sp_loc_Description";
            this.colsc_sp_loc_Description.Name = "colsc_sp_loc_Description";
            this.colsc_sp_loc_Description.Visible = true;
            this.colsc_sp_loc_Description.VisibleIndex = 2;
            this.colsc_sp_loc_Description.Width = 146;
            // 
            // colsc_PayrollSalaryAmount
            // 
            this.colsc_PayrollSalaryAmount.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollSalaryAmount.FieldName = "sc_PayrollSalaryAmount";
            this.colsc_PayrollSalaryAmount.Name = "colsc_PayrollSalaryAmount";
            this.colsc_PayrollSalaryAmount.Width = 20;
            // 
            // colsc_PayrollTrainingSalaryAmount
            // 
            this.colsc_PayrollTrainingSalaryAmount.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollTrainingSalaryAmount.FieldName = "sc_PayrollTrainingSalaryAmount";
            this.colsc_PayrollTrainingSalaryAmount.Name = "colsc_PayrollTrainingSalaryAmount";
            this.colsc_PayrollTrainingSalaryAmount.Width = 20;
            // 
            // colsc_PayrollBasePayDescription
            // 
            this.colsc_PayrollBasePayDescription.FieldName = "sc_PayrollBasePayDescription";
            this.colsc_PayrollBasePayDescription.Name = "colsc_PayrollBasePayDescription";
            this.colsc_PayrollBasePayDescription.Width = 20;
            // 
            // colsc_PayrollBasePay
            // 
            this.colsc_PayrollBasePay.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollBasePay.FieldName = "sc_PayrollBasePay";
            this.colsc_PayrollBasePay.Name = "colsc_PayrollBasePay";
            this.colsc_PayrollBasePay.Width = 20;
            // 
            // colsc_PayrollGrossPay
            // 
            this.colsc_PayrollGrossPay.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollGrossPay.FieldName = "sc_PayrollGrossPay";
            this.colsc_PayrollGrossPay.Name = "colsc_PayrollGrossPay";
            this.colsc_PayrollGrossPay.Width = 20;
            // 
            // colsc_Details_ARTotal
            // 
            this.colsc_Details_ARTotal.Caption = "A/R Total";
            this.colsc_Details_ARTotal.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_Details_ARTotal.FieldName = "sc_Details_ARTotal";
            this.colsc_Details_ARTotal.Name = "colsc_Details_ARTotal";
            this.colsc_Details_ARTotal.Visible = true;
            this.colsc_Details_ARTotal.VisibleIndex = 8;
            this.colsc_Details_ARTotal.Width = 62;
            // 
            // colsc_Details_SpiffTotal
            // 
            this.colsc_Details_SpiffTotal.Caption = "Spiff Total";
            this.colsc_Details_SpiffTotal.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_Details_SpiffTotal.FieldName = "sc_Details_SpiffTotal";
            this.colsc_Details_SpiffTotal.Name = "colsc_Details_SpiffTotal";
            this.colsc_Details_SpiffTotal.Visible = true;
            this.colsc_Details_SpiffTotal.VisibleIndex = 7;
            this.colsc_Details_SpiffTotal.Width = 67;
            // 
            // colsc_Details_MonthEndSpiffTotal
            // 
            this.colsc_Details_MonthEndSpiffTotal.Caption = "Month End Spiff Total";
            this.colsc_Details_MonthEndSpiffTotal.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_Details_MonthEndSpiffTotal.FieldName = "sc_Details_MonthEndSpiffTotal";
            this.colsc_Details_MonthEndSpiffTotal.Name = "colsc_Details_MonthEndSpiffTotal";
            this.colsc_Details_MonthEndSpiffTotal.Width = 28;
            // 
            // colsc_Details_SalesPersonCommissionsChristmasClubBalance
            // 
            this.colsc_Details_SalesPersonCommissionsChristmasClubBalance.Caption = "Christmas Club Balance";
            this.colsc_Details_SalesPersonCommissionsChristmasClubBalance.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_Details_SalesPersonCommissionsChristmasClubBalance.FieldName = "sc_Details_SalesPersonCommissionsChristmasClubBalance";
            this.colsc_Details_SalesPersonCommissionsChristmasClubBalance.Name = "colsc_Details_SalesPersonCommissionsChristmasClubBalance";
            this.colsc_Details_SalesPersonCommissionsChristmasClubBalance.Width = 28;
            // 
            // colsc_Details_CommissionsTotal
            // 
            this.colsc_Details_CommissionsTotal.Caption = "Commisions Total";
            this.colsc_Details_CommissionsTotal.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_Details_CommissionsTotal.FieldName = "sc_Details_CommissionsTotal";
            this.colsc_Details_CommissionsTotal.Name = "colsc_Details_CommissionsTotal";
            this.colsc_Details_CommissionsTotal.Visible = true;
            this.colsc_Details_CommissionsTotal.VisibleIndex = 4;
            this.colsc_Details_CommissionsTotal.Width = 173;
            // 
            // colsc_Details_CommissionsChristmasClubTotal
            // 
            this.colsc_Details_CommissionsChristmasClubTotal.Caption = "Christmas Club Deduction";
            this.colsc_Details_CommissionsChristmasClubTotal.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_Details_CommissionsChristmasClubTotal.FieldName = "sc_Details_CommissionsChristmasClubTotal";
            this.colsc_Details_CommissionsChristmasClubTotal.Name = "colsc_Details_CommissionsChristmasClubTotal";
            this.colsc_Details_CommissionsChristmasClubTotal.Visible = true;
            this.colsc_Details_CommissionsChristmasClubTotal.VisibleIndex = 6;
            this.colsc_Details_CommissionsChristmasClubTotal.Width = 170;
            // 
            // colsc_SalesPersonDrawBalanceAdjustmentAmountSum
            // 
            this.colsc_SalesPersonDrawBalanceAdjustmentAmountSum.Caption = "Draw Balance Adjustment Amount Sum";
            this.colsc_SalesPersonDrawBalanceAdjustmentAmountSum.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_SalesPersonDrawBalanceAdjustmentAmountSum.FieldName = "sc_SalesPersonDrawBalanceAdjustmentAmountSum";
            this.colsc_SalesPersonDrawBalanceAdjustmentAmountSum.Name = "colsc_SalesPersonDrawBalanceAdjustmentAmountSum";
            this.colsc_SalesPersonDrawBalanceAdjustmentAmountSum.Width = 28;
            // 
            // colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum
            // 
            this.colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum.Caption = "Previous Draw Balance Adjustment Amount Sum";
            this.colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum.FieldName = "sc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum";
            this.colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum.Name = "colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum";
            this.colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum.Width = 28;
            // 
            // colsc_PayrollDrawMinusAdjustmentAmount
            // 
            this.colsc_PayrollDrawMinusAdjustmentAmount.Caption = "Payroll Draw Minus Adjustment Amount";
            this.colsc_PayrollDrawMinusAdjustmentAmount.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollDrawMinusAdjustmentAmount.FieldName = "sc_PayrollDrawMinusAdjustmentAmount";
            this.colsc_PayrollDrawMinusAdjustmentAmount.Name = "colsc_PayrollDrawMinusAdjustmentAmount";
            this.colsc_PayrollDrawMinusAdjustmentAmount.Width = 28;
            // 
            // colsc_PayrollSalaryToIncludeCommissionsAmount
            // 
            this.colsc_PayrollSalaryToIncludeCommissionsAmount.Caption = "Payroll Salary To Include Commissions Amount";
            this.colsc_PayrollSalaryToIncludeCommissionsAmount.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollSalaryToIncludeCommissionsAmount.FieldName = "sc_PayrollSalaryToIncludeCommissionsAmount";
            this.colsc_PayrollSalaryToIncludeCommissionsAmount.Name = "colsc_PayrollSalaryToIncludeCommissionsAmount";
            this.colsc_PayrollSalaryToIncludeCommissionsAmount.Width = 28;
            // 
            // colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal
            // 
            this.colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal.Caption = "Spiffs Apply To Draw Balance Total";
            this.colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal.FieldName = "sc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal";
            this.colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal.Name = "colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal";
            this.colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal.Width = 28;
            // 
            // colsc_ChristmasClubAdjustmentAmount
            // 
            this.colsc_ChristmasClubAdjustmentAmount.Caption = "Christmas Club Adjustment";
            this.colsc_ChristmasClubAdjustmentAmount.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_ChristmasClubAdjustmentAmount.FieldName = "sc_ChristmasClubAdjustmentAmount";
            this.colsc_ChristmasClubAdjustmentAmount.Name = "colsc_ChristmasClubAdjustmentAmount";
            this.colsc_ChristmasClubAdjustmentAmount.Width = 158;
            // 
            // colsc_sp_InactiveDate
            // 
            this.colsc_sp_InactiveDate.Caption = "Inactive Date";
            this.colsc_sp_InactiveDate.FieldName = "sc_sp_InactiveDate";
            this.colsc_sp_InactiveDate.Name = "colsc_sp_InactiveDate";
            this.colsc_sp_InactiveDate.Width = 83;
            // 
            // colsc_PayrollHourlyWageTotal
            // 
            this.colsc_PayrollHourlyWageTotal.Caption = "Payroll Hourly Wage Total";
            this.colsc_PayrollHourlyWageTotal.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollHourlyWageTotal.FieldName = "sc_PayrollHourlyWageTotal";
            this.colsc_PayrollHourlyWageTotal.Name = "colsc_PayrollHourlyWageTotal";
            // 
            // colsc_PayrollWagePerHour
            // 
            this.colsc_PayrollWagePerHour.Caption = "Payroll Wage Per Hour";
            this.colsc_PayrollWagePerHour.ColumnEdit = this.repositoryItemTextEditN2;
            this.colsc_PayrollWagePerHour.FieldName = "sc_PayrollWagePerHour";
            this.colsc_PayrollWagePerHour.Name = "colsc_PayrollWagePerHour";
            // 
            // colsc_sp_EmailAddress
            // 
            this.colsc_sp_EmailAddress.Caption = "Email Address";
            this.colsc_sp_EmailAddress.FieldName = "sc_sp_EmailAddress";
            this.colsc_sp_EmailAddress.Name = "colsc_sp_EmailAddress";
            // 
            // colsc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount
            // 
            this.colsc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount.Caption = "Is Do Not Apply";
            this.colsc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount.FieldName = "sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount";
            this.colsc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount.Name = "colsc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount";
            // 
            // colsc_Note
            // 
            this.colsc_Note.Caption = "Note";
            this.colsc_Note.FieldName = "sc_Note";
            this.colsc_Note.Name = "colsc_Note";
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.salesCompensationExportViewBO1;
            this.businessBindingSource1.ParentForm = this;
            // 
            // salesCompensationExportViewBO1
            // 
            this.salesCompensationExportViewBO1.ParentContainer = this;
            this.salesCompensationExportViewBO1.SynchronizingObject = this;
            // 
            // SalesCompensationExportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1254, 605);
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.Name = "SalesCompensationExportForm";
            this.PrimaryBusinessObject = this.salesCompensationExportViewBO1;
            this.Text = "Sales Compensation Export Form";
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditN2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar barTools;
        private DevExpress.XtraBars.BarEditItem bedtStartDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit1;
        private DevExpress.XtraBars.BarEditItem bedtEndDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit2;
        private DevExpress.XtraBars.BarButtonItem bbtnFillByDateRange;
        private DevExpress.XtraBars.BarButtonItem bbtnRefresh;
        private DevExpress.XtraBars.BarButtonItem bbtnEmail;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreview;
        private DevExpress.XtraBars.BarButtonItem bbtnImportSpiffs;
        private DevExpress.XtraBars.BarButtonItem bbtnAddSalesCompensationRecords;
        private DevExpress.XtraBars.BarEditItem bedtPayrollDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit3;
        private DevExpress.XtraBars.BarButtonItem bbtnDrawBalanceReport;
        private DevExpress.XtraBars.BarButtonItem bbtnEmailDrawBalanceReport;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraBars.BarButtonItem bbtnEmailReportsToUser;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollDate;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollDrawBalanceAdjustmentAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollHours;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_DrawBalanceAdjustmentAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_FirstName;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_LastName;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_EmployeeNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_loc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_loc_Description;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollSalaryAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollTrainingSalaryAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollBasePayDescription;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollBasePay;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollGrossPay;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_Details_ARTotal;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_Details_SpiffTotal;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_Details_MonthEndSpiffTotal;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_Details_SalesPersonCommissionsChristmasClubBalance;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_Details_CommissionsTotal;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_Details_CommissionsChristmasClubTotal;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_SalesPersonDrawBalanceAdjustmentAmountSum;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_SalesPersonPreviousDrawBalanceAdjustmentAmountSum;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollDrawMinusAdjustmentAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollSalaryToIncludeCommissionsAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_Details_SalesPersonSpiffsApplyToDrawBalanceTotal;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_ChristmasClubAdjustmentAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_InactiveDate;
        private BusinessObjects.SalesCompensationExportViewBO salesCompensationExportViewBO1;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollHourlyWageTotal;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollWagePerHour;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_EmailAddress;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_Note;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEditN2;

    }
}

