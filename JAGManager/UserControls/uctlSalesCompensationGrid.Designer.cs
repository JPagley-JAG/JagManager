namespace JAGManager.UserControls
{
    partial class uctlSalesCompensationGrid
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

        #region Component Designer generated code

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
            this.bbtnEditGrid = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnSaveGrid = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnUndoGrid = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnEmail = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnImportSpiffs = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnAddSalesCompensationRecords = new DevExpress.XtraBars.BarButtonItem();
            this.bedtPayrollDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.bbtnDrawBalanceReport = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnEmailDrawBalanceReport = new DevExpress.XtraBars.BarButtonItem();
            this.beiEmailReportsToUser = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.bbtnEmailReportsToUser = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colsc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_loc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_loc_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_EmployeeNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollWorkedHours = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollDrawAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollWagePerHour = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_CreatedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_CreatedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_CreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_ModifiedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_ModifiedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_ModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_RowVersion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_DrawBalanceAdjustmentAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.salesCompensationViewBO1 = new JAGManager.BusinessObjects.SalesCompensationViewBO(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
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
            this.bbtnEmailReportsToUser,
            this.beiEmailReportsToUser,
            this.bbtnEditGrid,
            this.bbtnSaveGrid,
            this.bbtnUndoGrid});
            this.barManager1.MaxItemId = 16;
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
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnEditGrid, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnSaveGrid),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnUndoGrid),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnEmail),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnPrintPreview),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnImportSpiffs),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnAddSalesCompensationRecords, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.bedtPayrollDate),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnDrawBalanceReport),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnEmailDrawBalanceReport),
            new DevExpress.XtraBars.LinkPersistInfo(this.beiEmailReportsToUser, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnEmailReportsToUser)});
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
            this.bbtnFillByDateRange.Caption = "Fill By Date Range";
            this.bbtnFillByDateRange.Glyph = global::JAGManager.Properties.Resources.document_into;
            this.bbtnFillByDateRange.Hint = "Fill grid by date range.";
            this.bbtnFillByDateRange.Id = 7;
            this.bbtnFillByDateRange.Name = "bbtnFillByDateRange";
            this.bbtnFillByDateRange.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnFillByDateRange_ItemClick);
            // 
            // bbtnRefresh
            // 
            this.bbtnRefresh.Caption = "Refresh";
            this.bbtnRefresh.Glyph = global::JAGManager.Properties.Resources.arrow_refresh;
            this.bbtnRefresh.Id = 1;
            this.bbtnRefresh.Name = "bbtnRefresh";
            this.bbtnRefresh.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnRefresh.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnRefresh_ItemClick);
            // 
            // bbtnEditGrid
            // 
            this.bbtnEditGrid.Caption = "Edit";
            this.bbtnEditGrid.Enabled = false;
            this.bbtnEditGrid.Glyph = global::JAGManager.Properties.Resources.SFEdit;
            this.bbtnEditGrid.Id = 13;
            this.bbtnEditGrid.Name = "bbtnEditGrid";
            this.bbtnEditGrid.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnEditGrid.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnEditGrid_ItemClick);
            // 
            // bbtnSaveGrid
            // 
            this.bbtnSaveGrid.Caption = "Save";
            this.bbtnSaveGrid.Enabled = false;
            this.bbtnSaveGrid.Glyph = global::JAGManager.Properties.Resources.SFSave;
            this.bbtnSaveGrid.Id = 14;
            this.bbtnSaveGrid.Name = "bbtnSaveGrid";
            this.bbtnSaveGrid.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnSaveGrid.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnSaveGrid_ItemClick);
            // 
            // bbtnUndoGrid
            // 
            this.bbtnUndoGrid.Caption = "Undo";
            this.bbtnUndoGrid.Enabled = false;
            this.bbtnUndoGrid.Glyph = global::JAGManager.Properties.Resources.SFUndo;
            this.bbtnUndoGrid.Id = 15;
            this.bbtnUndoGrid.Name = "bbtnUndoGrid";
            this.bbtnUndoGrid.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnUndoGrid.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnUndoGrid_ItemClick);
            // 
            // bbtnEmail
            // 
            this.bbtnEmail.Caption = "Email Reports";
            this.bbtnEmail.Glyph = global::JAGManager.Properties.Resources.mail_yellow;
            this.bbtnEmail.Hint = "Email Reports For Records Showing In Grid";
            this.bbtnEmail.Id = 2;
            this.bbtnEmail.Name = "bbtnEmail";
            this.bbtnEmail.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnEmail.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnEmail_ItemClick);
            // 
            // bbtnPrintPreview
            // 
            this.bbtnPrintPreview.Caption = "Print Preview Reports ";
            this.bbtnPrintPreview.Glyph = global::JAGManager.Properties.Resources.document_view;
            this.bbtnPrintPreview.Hint = "Print Preview Reports For Records Showing In Grid";
            this.bbtnPrintPreview.Id = 3;
            this.bbtnPrintPreview.Name = "bbtnPrintPreview";
            this.bbtnPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.bbtnPrintPreview.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnPrintPreview_ItemClick);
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
            this.bbtnImportSpiffs.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnImportSpiffs_ItemClick);
            // 
            // bbtnAddSalesCompensationRecords
            // 
            this.bbtnAddSalesCompensationRecords.Caption = "Add By Payroll Date";
            this.bbtnAddSalesCompensationRecords.Glyph = global::JAGManager.Properties.Resources.SFNew;
            this.bbtnAddSalesCompensationRecords.Hint = "Add new records for ALL active sales people by payroll date";
            this.bbtnAddSalesCompensationRecords.Id = 0;
            this.bbtnAddSalesCompensationRecords.Name = "bbtnAddSalesCompensationRecords";
            this.bbtnAddSalesCompensationRecords.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnAddSalesCompensationRecords.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnAddSalesCompensationRecords_ItemClick);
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
            this.bbtnDrawBalanceReport.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnDrawBalanceReport_ItemClick);
            // 
            // bbtnEmailDrawBalanceReport
            // 
            this.bbtnEmailDrawBalanceReport.Caption = "Email Draw Balance Report";
            this.bbtnEmailDrawBalanceReport.Glyph = global::JAGManager.Properties.Resources.mail_yellow;
            this.bbtnEmailDrawBalanceReport.Id = 10;
            this.bbtnEmailDrawBalanceReport.Name = "bbtnEmailDrawBalanceReport";
            this.bbtnEmailDrawBalanceReport.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnEmailDrawBalanceReport.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnEmailDrawBalanceReport_ItemClick);
            // 
            // beiEmailReportsToUser
            // 
            this.beiEmailReportsToUser.Caption = "User Email Addr:";
            this.beiEmailReportsToUser.Edit = this.repositoryItemTextEdit1;
            this.beiEmailReportsToUser.Id = 12;
            this.beiEmailReportsToUser.Name = "beiEmailReportsToUser";
            this.beiEmailReportsToUser.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.Caption;
            this.beiEmailReportsToUser.Width = 158;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.AutoHeight = false;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // bbtnEmailReportsToUser
            // 
            this.bbtnEmailReportsToUser.Caption = "Email Reports To User";
            this.bbtnEmailReportsToUser.Glyph = global::JAGManager.Properties.Resources.mail_yellow;
            this.bbtnEmailReportsToUser.Hint = "Email the user the Sales Compensation reports";
            this.bbtnEmailReportsToUser.Id = 11;
            this.bbtnEmailReportsToUser.Name = "bbtnEmailReportsToUser";
            this.bbtnEmailReportsToUser.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnEmailReportsToUser.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnEmailReportsToUser_ItemClick);
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Size = new System.Drawing.Size(1216, 59);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 264);
            this.barDockControlBottom.Size = new System.Drawing.Size(1216, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 59);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 205);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1216, 59);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 205);
            // 
            // gridControl1
            // 
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 59);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.barManager1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(1216, 205);
            this.gridControl1.TabIndex = 4;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.Click += new System.EventHandler(this.gridControl1_Click);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colsc_PK,
            this.colsc_loc_PK,
            this.colsc_sp_loc_Description,
            this.colsc_sp_PK,
            this.colsc_sp_DisplayName,
            this.colsc_sp_EmployeeNumber,
            this.colsc_PayrollWorkedHours,
            this.colsc_PayrollDate,
            this.colsc_PayrollDrawAmount,
            this.colsc_PayrollWagePerHour,
            this.colsc_CreatedBy_us_PK,
            this.colsc_CreatedBy_us_DisplayName,
            this.colsc_CreatedAt,
            this.colsc_ModifiedBy_us_PK,
            this.colsc_ModifiedBy_us_DisplayName,
            this.colsc_ModifiedAt,
            this.colsc_RowVersion,
            this.colsc_DrawBalanceAdjustmentAmount});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colsc_PayrollDate, DevExpress.Data.ColumnSortOrder.Descending)});
            this.gridView1.EndSorting += new System.EventHandler(this.gridView1_EndSorting);
            this.gridView1.ShowFilterPopupListBox += new DevExpress.XtraGrid.Views.Grid.FilterPopupListBoxEventHandler(this.gridView1_ShowFilterPopupListBox);
            // 
            // colsc_PK
            // 
            this.colsc_PK.Caption = "ID";
            this.colsc_PK.FieldName = "sc_PK";
            this.colsc_PK.Name = "colsc_PK";
            this.colsc_PK.OptionsColumn.AllowEdit = false;
            this.colsc_PK.Visible = true;
            this.colsc_PK.VisibleIndex = 0;
            this.colsc_PK.Width = 51;
            // 
            // colsc_loc_PK
            // 
            this.colsc_loc_PK.Caption = "Location ID";
            this.colsc_loc_PK.FieldName = "sc_loc_PK";
            this.colsc_loc_PK.Name = "colsc_loc_PK";
            // 
            // colsc_sp_loc_Description
            // 
            this.colsc_sp_loc_Description.Caption = "Location";
            this.colsc_sp_loc_Description.FieldName = "sc_sp_loc_Description";
            this.colsc_sp_loc_Description.Name = "colsc_sp_loc_Description";
            this.colsc_sp_loc_Description.OptionsColumn.AllowEdit = false;
            this.colsc_sp_loc_Description.Visible = true;
            this.colsc_sp_loc_Description.VisibleIndex = 5;
            this.colsc_sp_loc_Description.Width = 218;
            // 
            // colsc_sp_PK
            // 
            this.colsc_sp_PK.Caption = "Sales Person ID";
            this.colsc_sp_PK.FieldName = "sc_sp_PK";
            this.colsc_sp_PK.Name = "colsc_sp_PK";
            this.colsc_sp_PK.Width = 125;
            // 
            // colsc_sp_DisplayName
            // 
            this.colsc_sp_DisplayName.Caption = "Sales Person";
            this.colsc_sp_DisplayName.FieldName = "sc_sp_DisplayName";
            this.colsc_sp_DisplayName.Name = "colsc_sp_DisplayName";
            this.colsc_sp_DisplayName.OptionsColumn.AllowEdit = false;
            this.colsc_sp_DisplayName.Visible = true;
            this.colsc_sp_DisplayName.VisibleIndex = 3;
            this.colsc_sp_DisplayName.Width = 210;
            // 
            // colsc_sp_EmployeeNumber
            // 
            this.colsc_sp_EmployeeNumber.Caption = "Employee #";
            this.colsc_sp_EmployeeNumber.FieldName = "sc_sp_EmployeeNumber";
            this.colsc_sp_EmployeeNumber.Name = "colsc_sp_EmployeeNumber";
            this.colsc_sp_EmployeeNumber.OptionsColumn.AllowEdit = false;
            this.colsc_sp_EmployeeNumber.Visible = true;
            this.colsc_sp_EmployeeNumber.VisibleIndex = 4;
            this.colsc_sp_EmployeeNumber.Width = 153;
            // 
            // colsc_PayrollWorkedHours
            // 
            this.colsc_PayrollWorkedHours.Caption = "Payroll Hours";
            this.colsc_PayrollWorkedHours.DisplayFormat.FormatString = "n2";
            this.colsc_PayrollWorkedHours.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colsc_PayrollWorkedHours.FieldName = "sc_PayrollHours";
            this.colsc_PayrollWorkedHours.Name = "colsc_PayrollWorkedHours";
            this.colsc_PayrollWorkedHours.Visible = true;
            this.colsc_PayrollWorkedHours.VisibleIndex = 2;
            this.colsc_PayrollWorkedHours.Width = 136;
            // 
            // colsc_PayrollDate
            // 
            this.colsc_PayrollDate.Caption = "Payroll Date";
            this.colsc_PayrollDate.DisplayFormat.FormatString = "d";
            this.colsc_PayrollDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colsc_PayrollDate.FieldName = "sc_PayrollDate";
            this.colsc_PayrollDate.Name = "colsc_PayrollDate";
            this.colsc_PayrollDate.OptionsColumn.AllowEdit = false;
            this.colsc_PayrollDate.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            this.colsc_PayrollDate.Visible = true;
            this.colsc_PayrollDate.VisibleIndex = 1;
            this.colsc_PayrollDate.Width = 150;
            // 
            // colsc_PayrollDrawAmount
            // 
            this.colsc_PayrollDrawAmount.Caption = "Payroll Draw";
            this.colsc_PayrollDrawAmount.DisplayFormat.FormatString = "c2";
            this.colsc_PayrollDrawAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colsc_PayrollDrawAmount.FieldName = "sc_PayrollDrawBalanceAdjustmentAmount";
            this.colsc_PayrollDrawAmount.Name = "colsc_PayrollDrawAmount";
            this.colsc_PayrollDrawAmount.OptionsColumn.AllowEdit = false;
            this.colsc_PayrollDrawAmount.Visible = true;
            this.colsc_PayrollDrawAmount.VisibleIndex = 6;
            this.colsc_PayrollDrawAmount.Width = 144;
            // 
            // colsc_PayrollWagePerHour
            // 
            this.colsc_PayrollWagePerHour.Caption = "Payroll Wage/Hr";
            this.colsc_PayrollWagePerHour.DisplayFormat.FormatString = "c2";
            this.colsc_PayrollWagePerHour.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colsc_PayrollWagePerHour.FieldName = "sc_PayrollWagePerHour";
            this.colsc_PayrollWagePerHour.Name = "colsc_PayrollWagePerHour";
            this.colsc_PayrollWagePerHour.OptionsColumn.AllowEdit = false;
            this.colsc_PayrollWagePerHour.Visible = true;
            this.colsc_PayrollWagePerHour.VisibleIndex = 7;
            this.colsc_PayrollWagePerHour.Width = 142;
            // 
            // colsc_CreatedBy_us_PK
            // 
            this.colsc_CreatedBy_us_PK.Caption = "Created By ID";
            this.colsc_CreatedBy_us_PK.FieldName = "sc_CreatedBy_us_PK";
            this.colsc_CreatedBy_us_PK.Name = "colsc_CreatedBy_us_PK";
            this.colsc_CreatedBy_us_PK.OptionsColumn.AllowEdit = false;
            this.colsc_CreatedBy_us_PK.Width = 118;
            // 
            // colsc_CreatedBy_us_DisplayName
            // 
            this.colsc_CreatedBy_us_DisplayName.Caption = "Created By";
            this.colsc_CreatedBy_us_DisplayName.FieldName = "sc_CreatedBy_us_DisplayName";
            this.colsc_CreatedBy_us_DisplayName.Name = "colsc_CreatedBy_us_DisplayName";
            this.colsc_CreatedBy_us_DisplayName.OptionsColumn.AllowEdit = false;
            this.colsc_CreatedBy_us_DisplayName.Visible = true;
            this.colsc_CreatedBy_us_DisplayName.VisibleIndex = 9;
            this.colsc_CreatedBy_us_DisplayName.Width = 127;
            // 
            // colsc_CreatedAt
            // 
            this.colsc_CreatedAt.Caption = "Created At";
            this.colsc_CreatedAt.DisplayFormat.FormatString = "g";
            this.colsc_CreatedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colsc_CreatedAt.FieldName = "sc_CreatedAt";
            this.colsc_CreatedAt.Name = "colsc_CreatedAt";
            this.colsc_CreatedAt.OptionsColumn.AllowEdit = false;
            this.colsc_CreatedAt.Visible = true;
            this.colsc_CreatedAt.VisibleIndex = 10;
            this.colsc_CreatedAt.Width = 123;
            // 
            // colsc_ModifiedBy_us_PK
            // 
            this.colsc_ModifiedBy_us_PK.Caption = "Modified By ID";
            this.colsc_ModifiedBy_us_PK.FieldName = "sc_ModifiedBy_us_PK";
            this.colsc_ModifiedBy_us_PK.Name = "colsc_ModifiedBy_us_PK";
            this.colsc_ModifiedBy_us_PK.OptionsColumn.AllowEdit = false;
            // 
            // colsc_ModifiedBy_us_DisplayName
            // 
            this.colsc_ModifiedBy_us_DisplayName.Caption = "Modified By";
            this.colsc_ModifiedBy_us_DisplayName.FieldName = "sc_ModifiedBy_us_DisplayName";
            this.colsc_ModifiedBy_us_DisplayName.Name = "colsc_ModifiedBy_us_DisplayName";
            this.colsc_ModifiedBy_us_DisplayName.OptionsColumn.AllowEdit = false;
            this.colsc_ModifiedBy_us_DisplayName.Visible = true;
            this.colsc_ModifiedBy_us_DisplayName.VisibleIndex = 11;
            this.colsc_ModifiedBy_us_DisplayName.Width = 113;
            // 
            // colsc_ModifiedAt
            // 
            this.colsc_ModifiedAt.Caption = "Modified At";
            this.colsc_ModifiedAt.DisplayFormat.FormatString = "g";
            this.colsc_ModifiedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colsc_ModifiedAt.FieldName = "sc_ModifiedAt";
            this.colsc_ModifiedAt.Name = "colsc_ModifiedAt";
            this.colsc_ModifiedAt.OptionsColumn.AllowEdit = false;
            this.colsc_ModifiedAt.Visible = true;
            this.colsc_ModifiedAt.VisibleIndex = 12;
            this.colsc_ModifiedAt.Width = 115;
            // 
            // colsc_RowVersion
            // 
            this.colsc_RowVersion.Caption = "Row Version";
            this.colsc_RowVersion.FieldName = "sc_RowVersion";
            this.colsc_RowVersion.Name = "colsc_RowVersion";
            this.colsc_RowVersion.OptionsColumn.AllowEdit = false;
            // 
            // colsc_DrawBalanceAdjustmentAmount
            // 
            this.colsc_DrawBalanceAdjustmentAmount.Caption = "Draw Balance Adj";
            this.colsc_DrawBalanceAdjustmentAmount.DisplayFormat.FormatString = "c2";
            this.colsc_DrawBalanceAdjustmentAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colsc_DrawBalanceAdjustmentAmount.FieldName = "sc_DrawBalanceAdjustmentAmount";
            this.colsc_DrawBalanceAdjustmentAmount.Name = "colsc_DrawBalanceAdjustmentAmount";
            this.colsc_DrawBalanceAdjustmentAmount.OptionsColumn.AllowEdit = false;
            this.colsc_DrawBalanceAdjustmentAmount.Visible = true;
            this.colsc_DrawBalanceAdjustmentAmount.VisibleIndex = 8;
            this.colsc_DrawBalanceAdjustmentAmount.Width = 171;
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.salesCompensationViewBO1;
            this.businessBindingSource1.ParentForm = this;
            // 
            // salesCompensationViewBO1
            // 
            this.salesCompensationViewBO1.ParentContainer = this;
            this.salesCompensationViewBO1.SynchronizingObject = this;
            this.salesCompensationViewBO1.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.salesCompensationViewBO1_BeforeSave);
            this.salesCompensationViewBO1.EditingStateChanged += new MicroFour.StrataFrame.Business.BusinessLayer.EditingStateChangedEventHandler(this.salesCompensationViewBO1_EditingStateChanged);
            this.salesCompensationViewBO1.ParentBusinessObjectChanged += new MicroFour.StrataFrame.Business.BusinessLayer.ParentBusinessObjectChangedEventHandler(this.salesCompensationViewBO1_ParentBusinessObjectChanged);
            // 
            // uctlSalesCompensationGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "uctlSalesCompensationGrid";
            this.Size = new System.Drawing.Size(1216, 264);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar barTools;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarButtonItem bbtnAddSalesCompensationRecords;
        private DevExpress.XtraBars.BarButtonItem bbtnRefresh;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private BusinessObjects.SalesCompensationViewBO salesCompensationViewBO1;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_loc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_loc_Description;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_EmployeeNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollDate;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollDrawAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollWagePerHour;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollWorkedHours;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_CreatedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_CreatedBy_us_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_CreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_ModifiedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_ModifiedBy_us_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_ModifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_RowVersion;
        private DevExpress.XtraBars.BarButtonItem bbtnEmail;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreview;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_DrawBalanceAdjustmentAmount;
        private DevExpress.XtraBars.BarButtonItem bbtnImportSpiffs;
        private DevExpress.XtraBars.BarEditItem bedtStartDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit1;
        private DevExpress.XtraBars.BarEditItem bedtEndDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit2;
        private DevExpress.XtraBars.BarButtonItem bbtnFillByDateRange;
        private DevExpress.XtraBars.BarEditItem bedtPayrollDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit3;
        private DevExpress.XtraBars.BarButtonItem bbtnDrawBalanceReport;
        private DevExpress.XtraBars.BarButtonItem bbtnEmailDrawBalanceReport;
        private DevExpress.XtraBars.BarEditItem beiEmailReportsToUser;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraBars.BarButtonItem bbtnEmailReportsToUser;
        private DevExpress.XtraBars.BarButtonItem bbtnEditGrid;
        private DevExpress.XtraBars.BarButtonItem bbtnSaveGrid;
        private DevExpress.XtraBars.BarButtonItem bbtnUndoGrid;
    }
}
