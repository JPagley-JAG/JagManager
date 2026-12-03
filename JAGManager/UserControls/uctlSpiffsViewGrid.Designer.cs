namespace JAGManager.UserControls
{
    partial class uctlSpiffsViewGrid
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
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.bbtnRefresh = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnPrintPreviewCashReceivedReport = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnDeletedBonusChecks = new DevExpress.XtraBars.BarButtonItem();
            this.bbtnPrintPreviewGrid = new DevExpress.XtraBars.BarButtonItem();
            this.barEditItemGridLayouts = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemComboBoxGridLayouts = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.bbtnSaveGridLayout = new DevExpress.XtraBars.BarButtonItem();
            this.bedtStartDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.bedtEndDate = new DevExpress.XtraBars.BarEditItem();
            this.repositoryItemDateEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.spiffsViewBO1 = new JAGManager.BusinessObjects.SpiffsViewBO(this.components);
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colspif_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_CashAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEditMoney = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colspif_Amount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_IsEndOfMonthYesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_SaleDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemDateEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.colspif_PayrollDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_CustomerName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_StockNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_Note = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEditNote = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colspif_ApprovedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_CreatedByName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_CreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_ModifiedByName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_ModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_RowVersion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_IsApprovedYesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_sp_IsSalesManagerYesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_ApprovedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_sp_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_sp_EmployeeNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_sp_loc_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_da_Count = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemHyperLinkEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemHyperLinkEdit();
            this.colspif_IsVerifiedYesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_VerifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_VerifiedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_IsEndOfMonthRegularPay_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_ExpenseMonthDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_sp_IsFinance_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_sp_IsService_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_sp_IsParts_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_sp_IsBDC_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_EndOfMonthAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colspif_EndOfMonthRegularPayAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemComboBoxGridLayouts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditMoney)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditNote)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemHyperLinkEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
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
            this.bbtnDeletedBonusChecks,
            this.bbtnPrintPreviewCashReceivedReport,
            this.barEditItemGridLayouts,
            this.bbtnSaveGridLayout,
            this.bbtnPrintPreviewGrid,
            this.bbtnRefresh,
            this.bedtStartDate,
            this.bedtEndDate});
            this.barManager1.MaxItemId = 8;
            this.barManager1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemComboBoxGridLayouts,
            this.repositoryItemDateEdit2,
            this.repositoryItemDateEdit3});
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 0;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnRefresh),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnPrintPreviewCashReceivedReport, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnDeletedBonusChecks, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnPrintPreviewGrid, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.barEditItemGridLayouts, true),
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnSaveGridLayout),
            new DevExpress.XtraBars.LinkPersistInfo(this.bedtStartDate),
            new DevExpress.XtraBars.LinkPersistInfo(this.bedtEndDate)});
            this.bar1.OptionsBar.AllowQuickCustomization = false;
            this.bar1.OptionsBar.DisableCustomization = true;
            this.bar1.OptionsBar.DrawDragBorder = false;
            this.bar1.OptionsBar.MultiLine = true;
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.Text = "Tools";
            // 
            // bbtnRefresh
            // 
            this.bbtnRefresh.Caption = "Refresh";
            this.bbtnRefresh.Glyph = global::JAGManager.Properties.Resources.arrow_refresh;
            this.bbtnRefresh.Id = 5;
            this.bbtnRefresh.Name = "bbtnRefresh";
            this.bbtnRefresh.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnRefresh.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnRefresh_ItemClick);
            // 
            // bbtnPrintPreviewCashReceivedReport
            // 
            this.bbtnPrintPreviewCashReceivedReport.Caption = "Print Cash Received Report For Records In Grid";
            this.bbtnPrintPreviewCashReceivedReport.Glyph = global::JAGManager.Properties.Resources.document_view;
            this.bbtnPrintPreviewCashReceivedReport.Id = 1;
            this.bbtnPrintPreviewCashReceivedReport.Name = "bbtnPrintPreviewCashReceivedReport";
            this.bbtnPrintPreviewCashReceivedReport.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnPrintPreviewCashReceivedReport.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnPrintPreview_ItemClick);
            // 
            // bbtnDeletedBonusChecks
            // 
            this.bbtnDeletedBonusChecks.Caption = "Deleted Bonus Checks";
            this.bbtnDeletedBonusChecks.Glyph = global::JAGManager.Properties.Resources.element_delete;
            this.bbtnDeletedBonusChecks.Hint = "Show deleted bonus checks.";
            this.bbtnDeletedBonusChecks.Id = 0;
            this.bbtnDeletedBonusChecks.Name = "bbtnDeletedBonusChecks";
            this.bbtnDeletedBonusChecks.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnDeletedBonusChecks.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnDeletedBonusChecks_ItemClick);
            // 
            // bbtnPrintPreviewGrid
            // 
            this.bbtnPrintPreviewGrid.Caption = "Print Preview Grid";
            this.bbtnPrintPreviewGrid.Glyph = global::JAGManager.Properties.Resources.document_view;
            this.bbtnPrintPreviewGrid.Hint = "Print preview records and columns in grid.";
            this.bbtnPrintPreviewGrid.Id = 4;
            this.bbtnPrintPreviewGrid.Name = "bbtnPrintPreviewGrid";
            this.bbtnPrintPreviewGrid.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnPrintPreviewGrid_ItemClick);
            // 
            // barEditItemGridLayouts
            // 
            this.barEditItemGridLayouts.Caption = "Layout:";
            this.barEditItemGridLayouts.Edit = this.repositoryItemComboBoxGridLayouts;
            this.barEditItemGridLayouts.Hint = "Enter a desciption in the box to save a new layout or select a layout from the dr" +
    "op down list to load it.";
            this.barEditItemGridLayouts.Id = 2;
            this.barEditItemGridLayouts.Name = "barEditItemGridLayouts";
            this.barEditItemGridLayouts.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.barEditItemGridLayouts.Width = 138;
            this.barEditItemGridLayouts.EditValueChanged += new System.EventHandler(this.barEditItemGridLayouts_EditValueChanged);
            // 
            // repositoryItemComboBoxGridLayouts
            // 
            this.repositoryItemComboBoxGridLayouts.AutoHeight = false;
            this.repositoryItemComboBoxGridLayouts.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemComboBoxGridLayouts.Name = "repositoryItemComboBoxGridLayouts";
            // 
            // bbtnSaveGridLayout
            // 
            this.bbtnSaveGridLayout.Caption = "Set Default Grid Layout";
            this.bbtnSaveGridLayout.Glyph = global::JAGManager.Properties.Resources.SFSave;
            this.bbtnSaveGridLayout.Hint = "Save grid layout";
            this.bbtnSaveGridLayout.Id = 3;
            this.bbtnSaveGridLayout.Name = "bbtnSaveGridLayout";
            this.bbtnSaveGridLayout.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnSaveGridLayout_ItemClick);
            // 
            // bedtStartDate
            // 
            this.bedtStartDate.Caption = "Date Range - Start Date:";
            this.bedtStartDate.Edit = this.repositoryItemDateEdit2;
            this.bedtStartDate.Id = 6;
            this.bedtStartDate.Name = "bedtStartDate";
            this.bedtStartDate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bedtStartDate.Width = 102;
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
            // bedtEndDate
            // 
            this.bedtEndDate.Caption = "End Date:";
            this.bedtEndDate.Edit = this.repositoryItemDateEdit3;
            this.bedtEndDate.Id = 7;
            this.bedtEndDate.Name = "bedtEndDate";
            this.bedtEndDate.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bedtEndDate.Width = 110;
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
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Size = new System.Drawing.Size(1023, 59);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 311);
            this.barDockControlBottom.Size = new System.Drawing.Size(1023, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 59);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 252);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1023, 59);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 252);
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.spiffsViewBO1;
            this.businessBindingSource1.ParentForm = this;
            // 
            // spiffsViewBO1
            // 
            this.spiffsViewBO1.ParentContainer = this;
            this.spiffsViewBO1.SynchronizingObject = this;
            // 
            // gridControl1
            // 
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 59);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemHyperLinkEdit1,
            this.repositoryItemDateEdit1,
            this.repositoryItemTextEditNote,
            this.repositoryItemTextEditMoney});
            this.gridControl1.Size = new System.Drawing.Size(1023, 252);
            this.gridControl1.TabIndex = 14;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colspif_PK,
            this.colspif_CashAmount,
            this.colspif_Amount,
            this.colspif_IsEndOfMonthYesNo,
            this.colspif_SaleDate,
            this.colspif_PayrollDate,
            this.colspif_CustomerName,
            this.colspif_StockNumber,
            this.colspif_Note,
            this.colspif_ApprovedAt,
            this.colspif_CreatedByName,
            this.colspif_CreatedAt,
            this.colspif_ModifiedByName,
            this.colspif_ModifiedAt,
            this.colspif_RowVersion,
            this.colspif_IsApprovedYesNo,
            this.colspif_sp_IsSalesManagerYesNo,
            this.colspif_ApprovedBy_us_DisplayName,
            this.colspif_sp_DisplayName,
            this.colspif_sp_EmployeeNumber,
            this.colspif_sp_loc_Description,
            this.colspif_da_Count,
            this.colspif_IsVerifiedYesNo,
            this.colspif_VerifiedAt,
            this.colspif_VerifiedBy_us_DisplayName,
            this.colspif_IsEndOfMonthRegularPay_YesNo,
            this.colspif_ExpenseMonthDate,
            this.colspif_sp_IsFinance_YesNo,
            this.colspif_sp_IsService_YesNo,
            this.colspif_sp_IsParts_YesNo,
            this.colspif_sp_IsBDC_YesNo,
            this.colspif_EndOfMonthAmount,
            this.colspif_EndOfMonthRegularPayAmount});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.GroupSummary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "spif_Amount", null, "( Check Sum = {0:c2} )"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "spif_CashAmount", null, "( Cash Sum = {0:c2} )"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "spif_EndOfMonthAmount", null, "( End of Month Bonus Sum = {0:c2} )"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Sum, "spif_EndOfMonthRegularPayAmount", null, "( End of Month Regular Pay Sum = {0:c2} )"),
            new DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.Count, "spif_sp_DisplayName", null, "Count = {0}")});
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.RowAutoHeight = true;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowFooter = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.RowCellClick += new DevExpress.XtraGrid.Views.Grid.RowCellClickEventHandler(this.gridView1_RowCellClick);
            this.gridView1.ShowFilterPopupListBox += new DevExpress.XtraGrid.Views.Grid.FilterPopupListBoxEventHandler(this.gridView1_ShowFilterPopupListBox);
            // 
            // colspif_PK
            // 
            this.colspif_PK.Caption = "Bonus Check ID";
            this.colspif_PK.FieldName = "spif_PK";
            this.colspif_PK.Name = "colspif_PK";
            this.colspif_PK.OptionsColumn.AllowEdit = false;
            this.colspif_PK.OptionsColumn.AllowFocus = false;
            this.colspif_PK.OptionsColumn.TabStop = false;
            this.colspif_PK.Visible = true;
            this.colspif_PK.VisibleIndex = 29;
            this.colspif_PK.Width = 98;
            // 
            // colspif_CashAmount
            // 
            this.colspif_CashAmount.Caption = "Cash $";
            this.colspif_CashAmount.ColumnEdit = this.repositoryItemTextEditMoney;
            this.colspif_CashAmount.DisplayFormat.FormatString = "c2";
            this.colspif_CashAmount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colspif_CashAmount.FieldName = "spif_CashAmount";
            this.colspif_CashAmount.Name = "colspif_CashAmount";
            this.colspif_CashAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "spif_CashAmount", "Sum = {0:c2}")});
            this.colspif_CashAmount.Visible = true;
            this.colspif_CashAmount.VisibleIndex = 12;
            this.colspif_CashAmount.Width = 108;
            // 
            // repositoryItemTextEditMoney
            // 
            this.repositoryItemTextEditMoney.AutoHeight = false;
            this.repositoryItemTextEditMoney.Mask.EditMask = "c";
            this.repositoryItemTextEditMoney.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.repositoryItemTextEditMoney.Mask.UseMaskAsDisplayFormat = true;
            this.repositoryItemTextEditMoney.Name = "repositoryItemTextEditMoney";
            // 
            // colspif_Amount
            // 
            this.colspif_Amount.Caption = "Check $";
            this.colspif_Amount.ColumnEdit = this.repositoryItemTextEditMoney;
            this.colspif_Amount.DisplayFormat.FormatString = "c2";
            this.colspif_Amount.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colspif_Amount.FieldName = "spif_Amount";
            this.colspif_Amount.Name = "colspif_Amount";
            this.colspif_Amount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "spif_Amount", "Sum = {0:c2}")});
            this.colspif_Amount.Visible = true;
            this.colspif_Amount.VisibleIndex = 11;
            this.colspif_Amount.Width = 139;
            // 
            // colspif_IsEndOfMonthYesNo
            // 
            this.colspif_IsEndOfMonthYesNo.Caption = "Is End Of Month Bonus";
            this.colspif_IsEndOfMonthYesNo.FieldName = "spif_IsEndOfMonthYesNo";
            this.colspif_IsEndOfMonthYesNo.Name = "colspif_IsEndOfMonthYesNo";
            this.colspif_IsEndOfMonthYesNo.Visible = true;
            this.colspif_IsEndOfMonthYesNo.VisibleIndex = 18;
            this.colspif_IsEndOfMonthYesNo.Width = 135;
            // 
            // colspif_SaleDate
            // 
            this.colspif_SaleDate.Caption = "Sale Date";
            this.colspif_SaleDate.ColumnEdit = this.repositoryItemDateEdit1;
            this.colspif_SaleDate.DisplayFormat.FormatString = "d";
            this.colspif_SaleDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colspif_SaleDate.FieldName = "spif_SaleDate";
            this.colspif_SaleDate.Name = "colspif_SaleDate";
            this.colspif_SaleDate.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            this.colspif_SaleDate.Visible = true;
            this.colspif_SaleDate.VisibleIndex = 9;
            this.colspif_SaleDate.Width = 152;
            // 
            // repositoryItemDateEdit1
            // 
            this.repositoryItemDateEdit1.AutoHeight = false;
            this.repositoryItemDateEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit1.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEdit1.DisplayFormat.FormatString = "g";
            this.repositoryItemDateEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.repositoryItemDateEdit1.EditFormat.FormatString = "g";
            this.repositoryItemDateEdit1.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.repositoryItemDateEdit1.Name = "repositoryItemDateEdit1";
            this.repositoryItemDateEdit1.NullDate = new System.DateTime(1800, 1, 1, 0, 0, 0, 0);
            // 
            // colspif_PayrollDate
            // 
            this.colspif_PayrollDate.Caption = "Payroll Date";
            this.colspif_PayrollDate.ColumnEdit = this.repositoryItemDateEdit1;
            this.colspif_PayrollDate.DisplayFormat.FormatString = "d";
            this.colspif_PayrollDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colspif_PayrollDate.FieldName = "spif_PayrollDate";
            this.colspif_PayrollDate.Name = "colspif_PayrollDate";
            this.colspif_PayrollDate.OptionsColumn.AllowEdit = false;
            this.colspif_PayrollDate.OptionsColumn.AllowFocus = false;
            this.colspif_PayrollDate.OptionsColumn.TabStop = false;
            this.colspif_PayrollDate.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            this.colspif_PayrollDate.Visible = true;
            this.colspif_PayrollDate.VisibleIndex = 8;
            this.colspif_PayrollDate.Width = 117;
            // 
            // colspif_CustomerName
            // 
            this.colspif_CustomerName.Caption = "Customer";
            this.colspif_CustomerName.FieldName = "spif_CustomerName";
            this.colspif_CustomerName.Name = "colspif_CustomerName";
            this.colspif_CustomerName.Visible = true;
            this.colspif_CustomerName.VisibleIndex = 16;
            this.colspif_CustomerName.Width = 200;
            // 
            // colspif_StockNumber
            // 
            this.colspif_StockNumber.Caption = "Stock Number";
            this.colspif_StockNumber.FieldName = "spif_StockNumber";
            this.colspif_StockNumber.Name = "colspif_StockNumber";
            this.colspif_StockNumber.Visible = true;
            this.colspif_StockNumber.VisibleIndex = 15;
            this.colspif_StockNumber.Width = 140;
            // 
            // colspif_Note
            // 
            this.colspif_Note.Caption = "Note";
            this.colspif_Note.ColumnEdit = this.repositoryItemTextEditNote;
            this.colspif_Note.FieldName = "spif_Note";
            this.colspif_Note.Name = "colspif_Note";
            this.colspif_Note.Visible = true;
            this.colspif_Note.VisibleIndex = 17;
            this.colspif_Note.Width = 257;
            // 
            // repositoryItemTextEditNote
            // 
            this.repositoryItemTextEditNote.AutoHeight = false;
            this.repositoryItemTextEditNote.Name = "repositoryItemTextEditNote";
            // 
            // colspif_ApprovedAt
            // 
            this.colspif_ApprovedAt.Caption = "Approved Date";
            this.colspif_ApprovedAt.ColumnEdit = this.repositoryItemDateEdit1;
            this.colspif_ApprovedAt.DisplayFormat.FormatString = "g";
            this.colspif_ApprovedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colspif_ApprovedAt.FieldName = "spif_ApprovedAt";
            this.colspif_ApprovedAt.Name = "colspif_ApprovedAt";
            this.colspif_ApprovedAt.OptionsColumn.AllowEdit = false;
            this.colspif_ApprovedAt.OptionsColumn.AllowFocus = false;
            this.colspif_ApprovedAt.OptionsColumn.TabStop = false;
            this.colspif_ApprovedAt.Visible = true;
            this.colspif_ApprovedAt.VisibleIndex = 21;
            this.colspif_ApprovedAt.Width = 149;
            // 
            // colspif_CreatedByName
            // 
            this.colspif_CreatedByName.Caption = "Created By";
            this.colspif_CreatedByName.FieldName = "spif_CreatedByName";
            this.colspif_CreatedByName.Name = "colspif_CreatedByName";
            this.colspif_CreatedByName.OptionsColumn.AllowEdit = false;
            this.colspif_CreatedByName.OptionsColumn.AllowFocus = false;
            this.colspif_CreatedByName.OptionsColumn.TabStop = false;
            this.colspif_CreatedByName.Visible = true;
            this.colspif_CreatedByName.VisibleIndex = 27;
            this.colspif_CreatedByName.Width = 139;
            // 
            // colspif_CreatedAt
            // 
            this.colspif_CreatedAt.Caption = "Created At";
            this.colspif_CreatedAt.DisplayFormat.FormatString = "g";
            this.colspif_CreatedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colspif_CreatedAt.FieldName = "spif_CreatedAt";
            this.colspif_CreatedAt.Name = "colspif_CreatedAt";
            this.colspif_CreatedAt.OptionsColumn.AllowEdit = false;
            this.colspif_CreatedAt.OptionsColumn.AllowFocus = false;
            this.colspif_CreatedAt.OptionsColumn.TabStop = false;
            this.colspif_CreatedAt.Visible = true;
            this.colspif_CreatedAt.VisibleIndex = 28;
            this.colspif_CreatedAt.Width = 130;
            // 
            // colspif_ModifiedByName
            // 
            this.colspif_ModifiedByName.Caption = "Modified By";
            this.colspif_ModifiedByName.FieldName = "spif_ModifiedByName";
            this.colspif_ModifiedByName.Name = "colspif_ModifiedByName";
            this.colspif_ModifiedByName.OptionsColumn.AllowEdit = false;
            this.colspif_ModifiedByName.OptionsColumn.AllowFocus = false;
            this.colspif_ModifiedByName.OptionsColumn.TabStop = false;
            this.colspif_ModifiedByName.Visible = true;
            this.colspif_ModifiedByName.VisibleIndex = 25;
            this.colspif_ModifiedByName.Width = 152;
            // 
            // colspif_ModifiedAt
            // 
            this.colspif_ModifiedAt.Caption = "Modfied At";
            this.colspif_ModifiedAt.DisplayFormat.FormatString = "g";
            this.colspif_ModifiedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colspif_ModifiedAt.FieldName = "spif_ModifiedAt";
            this.colspif_ModifiedAt.Name = "colspif_ModifiedAt";
            this.colspif_ModifiedAt.OptionsColumn.AllowEdit = false;
            this.colspif_ModifiedAt.OptionsColumn.AllowFocus = false;
            this.colspif_ModifiedAt.OptionsColumn.TabStop = false;
            this.colspif_ModifiedAt.Visible = true;
            this.colspif_ModifiedAt.VisibleIndex = 26;
            this.colspif_ModifiedAt.Width = 137;
            // 
            // colspif_RowVersion
            // 
            this.colspif_RowVersion.Caption = "Row Version";
            this.colspif_RowVersion.FieldName = "spif_RowVersion";
            this.colspif_RowVersion.Name = "colspif_RowVersion";
            this.colspif_RowVersion.OptionsColumn.AllowEdit = false;
            this.colspif_RowVersion.OptionsColumn.AllowFocus = false;
            this.colspif_RowVersion.OptionsColumn.TabStop = false;
            // 
            // colspif_IsApprovedYesNo
            // 
            this.colspif_IsApprovedYesNo.Caption = "Is Approved";
            this.colspif_IsApprovedYesNo.FieldName = "spif_IsApprovedYesNo";
            this.colspif_IsApprovedYesNo.Name = "colspif_IsApprovedYesNo";
            this.colspif_IsApprovedYesNo.Width = 94;
            // 
            // colspif_sp_IsSalesManagerYesNo
            // 
            this.colspif_sp_IsSalesManagerYesNo.Caption = "Is Sales Mgr";
            this.colspif_sp_IsSalesManagerYesNo.FieldName = "spif_sp_IsSalesManagerYesNo";
            this.colspif_sp_IsSalesManagerYesNo.Name = "colspif_sp_IsSalesManagerYesNo";
            this.colspif_sp_IsSalesManagerYesNo.Visible = true;
            this.colspif_sp_IsSalesManagerYesNo.VisibleIndex = 2;
            this.colspif_sp_IsSalesManagerYesNo.Width = 83;
            // 
            // colspif_ApprovedBy_us_DisplayName
            // 
            this.colspif_ApprovedBy_us_DisplayName.Caption = "Approved By";
            this.colspif_ApprovedBy_us_DisplayName.FieldName = "spif_ApprovedBy_us_DisplayName";
            this.colspif_ApprovedBy_us_DisplayName.Name = "colspif_ApprovedBy_us_DisplayName";
            this.colspif_ApprovedBy_us_DisplayName.Visible = true;
            this.colspif_ApprovedBy_us_DisplayName.VisibleIndex = 20;
            this.colspif_ApprovedBy_us_DisplayName.Width = 148;
            // 
            // colspif_sp_DisplayName
            // 
            this.colspif_sp_DisplayName.Caption = "Sales Person";
            this.colspif_sp_DisplayName.FieldName = "spif_sp_DisplayName";
            this.colspif_sp_DisplayName.Name = "colspif_sp_DisplayName";
            this.colspif_sp_DisplayName.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "spif_sp_DisplayName", "Count = {0}")});
            this.colspif_sp_DisplayName.Visible = true;
            this.colspif_sp_DisplayName.VisibleIndex = 0;
            this.colspif_sp_DisplayName.Width = 156;
            // 
            // colspif_sp_EmployeeNumber
            // 
            this.colspif_sp_EmployeeNumber.Caption = "Employee No";
            this.colspif_sp_EmployeeNumber.FieldName = "spif_sp_EmployeeNumber";
            this.colspif_sp_EmployeeNumber.Name = "colspif_sp_EmployeeNumber";
            this.colspif_sp_EmployeeNumber.Visible = true;
            this.colspif_sp_EmployeeNumber.VisibleIndex = 1;
            this.colspif_sp_EmployeeNumber.Width = 123;
            // 
            // colspif_sp_loc_Description
            // 
            this.colspif_sp_loc_Description.Caption = "Location";
            this.colspif_sp_loc_Description.FieldName = "spif_sp_loc_Description";
            this.colspif_sp_loc_Description.Name = "colspif_sp_loc_Description";
            this.colspif_sp_loc_Description.Visible = true;
            this.colspif_sp_loc_Description.VisibleIndex = 7;
            this.colspif_sp_loc_Description.Width = 196;
            // 
            // colspif_da_Count
            // 
            this.colspif_da_Count.Caption = "Changes";
            this.colspif_da_Count.ColumnEdit = this.repositoryItemHyperLinkEdit1;
            this.colspif_da_Count.FieldName = "spif_da_Count";
            this.colspif_da_Count.Name = "colspif_da_Count";
            this.colspif_da_Count.Visible = true;
            this.colspif_da_Count.VisibleIndex = 24;
            this.colspif_da_Count.Width = 65;
            // 
            // repositoryItemHyperLinkEdit1
            // 
            this.repositoryItemHyperLinkEdit1.AutoHeight = false;
            this.repositoryItemHyperLinkEdit1.Name = "repositoryItemHyperLinkEdit1";
            // 
            // colspif_IsVerifiedYesNo
            // 
            this.colspif_IsVerifiedYesNo.Caption = "Is Verified";
            this.colspif_IsVerifiedYesNo.FieldName = "spif_IsVerifiedYesNo";
            this.colspif_IsVerifiedYesNo.Name = "colspif_IsVerifiedYesNo";
            // 
            // colspif_VerifiedAt
            // 
            this.colspif_VerifiedAt.Caption = "Verified Date";
            this.colspif_VerifiedAt.ColumnEdit = this.repositoryItemDateEdit1;
            this.colspif_VerifiedAt.DisplayFormat.FormatString = "g";
            this.colspif_VerifiedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colspif_VerifiedAt.FieldName = "spif_VerifiedAt";
            this.colspif_VerifiedAt.Name = "colspif_VerifiedAt";
            this.colspif_VerifiedAt.Visible = true;
            this.colspif_VerifiedAt.VisibleIndex = 23;
            this.colspif_VerifiedAt.Width = 176;
            // 
            // colspif_VerifiedBy_us_DisplayName
            // 
            this.colspif_VerifiedBy_us_DisplayName.Caption = "Verified By";
            this.colspif_VerifiedBy_us_DisplayName.FieldName = "spif_VerifiedBy_us_DisplayName";
            this.colspif_VerifiedBy_us_DisplayName.Name = "colspif_VerifiedBy_us_DisplayName";
            this.colspif_VerifiedBy_us_DisplayName.Visible = true;
            this.colspif_VerifiedBy_us_DisplayName.VisibleIndex = 22;
            this.colspif_VerifiedBy_us_DisplayName.Width = 149;
            // 
            // colspif_IsEndOfMonthRegularPay_YesNo
            // 
            this.colspif_IsEndOfMonthRegularPay_YesNo.Caption = "Is End of Month Reg Pay";
            this.colspif_IsEndOfMonthRegularPay_YesNo.FieldName = "spif_IsEndOfMonthRegularPay_YesNo";
            this.colspif_IsEndOfMonthRegularPay_YesNo.Name = "colspif_IsEndOfMonthRegularPay_YesNo";
            this.colspif_IsEndOfMonthRegularPay_YesNo.Visible = true;
            this.colspif_IsEndOfMonthRegularPay_YesNo.VisibleIndex = 19;
            this.colspif_IsEndOfMonthRegularPay_YesNo.Width = 143;
            // 
            // colspif_ExpenseMonthDate
            // 
            this.colspif_ExpenseMonthDate.Caption = "Expense Month Date";
            this.colspif_ExpenseMonthDate.ColumnEdit = this.repositoryItemDateEdit1;
            this.colspif_ExpenseMonthDate.DisplayFormat.FormatString = "d";
            this.colspif_ExpenseMonthDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colspif_ExpenseMonthDate.FieldName = "spif_ExpenseMonthDate";
            this.colspif_ExpenseMonthDate.Name = "colspif_ExpenseMonthDate";
            this.colspif_ExpenseMonthDate.OptionsColumn.AllowEdit = false;
            this.colspif_ExpenseMonthDate.OptionsColumn.AllowFocus = false;
            this.colspif_ExpenseMonthDate.OptionsColumn.TabStop = false;
            this.colspif_ExpenseMonthDate.OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.List;
            this.colspif_ExpenseMonthDate.Visible = true;
            this.colspif_ExpenseMonthDate.VisibleIndex = 10;
            this.colspif_ExpenseMonthDate.Width = 132;
            // 
            // colspif_sp_IsFinance_YesNo
            // 
            this.colspif_sp_IsFinance_YesNo.Caption = "Is Finance";
            this.colspif_sp_IsFinance_YesNo.FieldName = "spif_sp_IsFinance_YesNo";
            this.colspif_sp_IsFinance_YesNo.Name = "colspif_sp_IsFinance_YesNo";
            this.colspif_sp_IsFinance_YesNo.Visible = true;
            this.colspif_sp_IsFinance_YesNo.VisibleIndex = 5;
            // 
            // colspif_sp_IsService_YesNo
            // 
            this.colspif_sp_IsService_YesNo.Caption = "Is Service";
            this.colspif_sp_IsService_YesNo.FieldName = "spif_sp_IsService_YesNo";
            this.colspif_sp_IsService_YesNo.Name = "colspif_sp_IsService_YesNo";
            this.colspif_sp_IsService_YesNo.Visible = true;
            this.colspif_sp_IsService_YesNo.VisibleIndex = 4;
            // 
            // colspif_sp_IsParts_YesNo
            // 
            this.colspif_sp_IsParts_YesNo.Caption = "Is Parts";
            this.colspif_sp_IsParts_YesNo.FieldName = "spif_sp_IsParts_YesNo";
            this.colspif_sp_IsParts_YesNo.Name = "colspif_sp_IsParts_YesNo";
            this.colspif_sp_IsParts_YesNo.Visible = true;
            this.colspif_sp_IsParts_YesNo.VisibleIndex = 6;
            // 
            // colspif_sp_IsBDC_YesNo
            // 
            this.colspif_sp_IsBDC_YesNo.Caption = "Is BDC";
            this.colspif_sp_IsBDC_YesNo.FieldName = "spif_sp_IsBDC_YesNo";
            this.colspif_sp_IsBDC_YesNo.Name = "colspif_sp_IsBDC_YesNo";
            this.colspif_sp_IsBDC_YesNo.Visible = true;
            this.colspif_sp_IsBDC_YesNo.VisibleIndex = 3;
            // 
            // colspif_EndOfMonthAmount
            // 
            this.colspif_EndOfMonthAmount.Caption = "End of Month Bonus $";
            this.colspif_EndOfMonthAmount.ColumnEdit = this.repositoryItemTextEditMoney;
            this.colspif_EndOfMonthAmount.FieldName = "spif_EndOfMonthAmount";
            this.colspif_EndOfMonthAmount.Name = "colspif_EndOfMonthAmount";
            this.colspif_EndOfMonthAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "spif_EndOfMonthAmount", "Sum = {0:c2}")});
            this.colspif_EndOfMonthAmount.Visible = true;
            this.colspif_EndOfMonthAmount.VisibleIndex = 13;
            this.colspif_EndOfMonthAmount.Width = 132;
            // 
            // colspif_EndOfMonthRegularPayAmount
            // 
            this.colspif_EndOfMonthRegularPayAmount.Caption = "End of Month Regular Pay $";
            this.colspif_EndOfMonthRegularPayAmount.ColumnEdit = this.repositoryItemTextEditMoney;
            this.colspif_EndOfMonthRegularPayAmount.FieldName = "spif_EndOfMonthRegularPayAmount";
            this.colspif_EndOfMonthRegularPayAmount.Name = "colspif_EndOfMonthRegularPayAmount";
            this.colspif_EndOfMonthRegularPayAmount.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "spif_EndOfMonthRegularPayAmount", "Sum = {0:c2}")});
            this.colspif_EndOfMonthRegularPayAmount.Visible = true;
            this.colspif_EndOfMonthRegularPayAmount.VisibleIndex = 14;
            this.colspif_EndOfMonthRegularPayAmount.Width = 153;
            // 
            // uctlSpiffsViewGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "uctlSpiffsViewGrid";
            this.Size = new System.Drawing.Size(1023, 311);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemComboBoxGridLayouts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditMoney)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditNote)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemHyperLinkEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private BusinessObjects.SpiffsViewBO spiffsViewBO1;
        private DevExpress.XtraBars.BarButtonItem bbtnDeletedBonusChecks;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_CashAmount;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEditMoney;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_Amount;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_IsEndOfMonthYesNo;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_SaleDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_PayrollDate;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_CustomerName;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_StockNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_Note;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEditNote;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_ApprovedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_CreatedByName;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_CreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_ModifiedByName;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_ModifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_RowVersion;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_IsApprovedYesNo;
        private DevExpress.XtraEditors.Repository.RepositoryItemHyperLinkEdit repositoryItemHyperLinkEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_ApprovedBy_us_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_sp_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_sp_EmployeeNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_sp_loc_Description;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreviewCashReceivedReport;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_sp_IsSalesManagerYesNo;
        private DevExpress.XtraBars.BarEditItem barEditItemGridLayouts;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox repositoryItemComboBoxGridLayouts;
        private DevExpress.XtraBars.BarButtonItem bbtnSaveGridLayout;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_da_Count;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_IsVerifiedYesNo;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_VerifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_VerifiedBy_us_DisplayName;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreviewGrid;
        private DevExpress.XtraBars.BarButtonItem bbtnRefresh;
        private DevExpress.XtraBars.BarEditItem bedtStartDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit2;
        private DevExpress.XtraBars.BarEditItem bedtEndDate;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEdit3;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_IsEndOfMonthRegularPay_YesNo;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_ExpenseMonthDate;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_sp_IsFinance_YesNo;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_sp_IsService_YesNo;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_sp_IsParts_YesNo;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_sp_IsBDC_YesNo;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_EndOfMonthAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colspif_EndOfMonthRegularPayAmount;
    }
}
