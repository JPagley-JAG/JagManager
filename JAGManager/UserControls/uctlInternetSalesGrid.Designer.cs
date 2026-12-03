namespace JAGManager.UserControls
{
    partial class uctlInternetSalesGrid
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
            this.bbtnPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.internetSalesViewBO1 = new JAGManager.BusinessObjects.InternetSalesViewBO(this.components);
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colis_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_loc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_loc_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_Leads = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_SubprimeLeads = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_Appointments = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_StoreSalesPercentage = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEditPercentage = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colis_CreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_CreatedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_CreatedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_ModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_ModifiedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_ModifiedBy_us_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_AppointmentShows = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_MonthDateString = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colis_LeadsTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemDateEditMonthYear = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditPercentage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditMonthYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditMonthYear.CalendarTimeProperties)).BeginInit();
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
            this.bbtnPrintPreview});
            this.barManager1.MaxItemId = 1;
            // 
            // barTools
            // 
            this.barTools.BarName = "Tools";
            this.barTools.DockCol = 0;
            this.barTools.DockRow = 0;
            this.barTools.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.barTools.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnPrintPreview)});
            this.barTools.OptionsBar.AllowQuickCustomization = false;
            this.barTools.OptionsBar.DrawDragBorder = false;
            this.barTools.OptionsBar.UseWholeRow = true;
            this.barTools.Text = "Tools";
            // 
            // bbtnPrintPreview
            // 
            this.bbtnPrintPreview.Caption = "Print Preview";
            this.bbtnPrintPreview.Glyph = global::JAGManager.Properties.Resources.document_view;
            this.bbtnPrintPreview.Hint = "Print preview the records showing in the grid";
            this.bbtnPrintPreview.Id = 0;
            this.bbtnPrintPreview.Name = "bbtnPrintPreview";
            this.bbtnPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnPrintPreview.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnPrintPreview_ItemClick);
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Size = new System.Drawing.Size(1097, 31);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 211);
            this.barDockControlBottom.Size = new System.Drawing.Size(1097, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 31);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 180);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1097, 31);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 180);
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.internetSalesViewBO1;
            this.businessBindingSource1.ParentForm = this;
            // 
            // internetSalesViewBO1
            // 
            this.internetSalesViewBO1.ParentContainer = this;
            this.internetSalesViewBO1.SynchronizingObject = this;
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.businessBindingSource1;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 31);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.barManager1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemDateEditMonthYear,
            this.repositoryItemTextEditPercentage});
            this.gridControl1.Size = new System.Drawing.Size(1097, 180);
            this.gridControl1.TabIndex = 4;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.Click += new System.EventHandler(this.gridControl1_Click);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colis_PK,
            this.colis_loc_PK,
            this.colis_loc_Description,
            this.colis_Leads,
            this.colis_SubprimeLeads,
            this.colis_Appointments,
            this.colis_StoreSalesPercentage,
            this.colis_CreatedAt,
            this.colis_CreatedBy_us_PK,
            this.colis_CreatedBy_us_DisplayName,
            this.colis_ModifiedAt,
            this.colis_ModifiedBy_us_PK,
            this.colis_ModifiedBy_us_DisplayName,
            this.colis_AppointmentShows,
            this.colis_MonthDateString,
            this.colis_LeadsTotal});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colis_CreatedBy_us_PK, DevExpress.Data.ColumnSortOrder.Descending),
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colis_CreatedAt, DevExpress.Data.ColumnSortOrder.Descending)});
            // 
            // colis_PK
            // 
            this.colis_PK.Caption = "ID";
            this.colis_PK.FieldName = "is_PK";
            this.colis_PK.Name = "colis_PK";
            this.colis_PK.OptionsColumn.ReadOnly = true;
            this.colis_PK.OptionsColumn.TabStop = false;
            this.colis_PK.Width = 56;
            // 
            // colis_loc_PK
            // 
            this.colis_loc_PK.Caption = "Location ID";
            this.colis_loc_PK.FieldName = "is_loc_PK";
            this.colis_loc_PK.Name = "colis_loc_PK";
            // 
            // colis_loc_Description
            // 
            this.colis_loc_Description.Caption = "Location";
            this.colis_loc_Description.FieldName = "is_loc_Description";
            this.colis_loc_Description.Name = "colis_loc_Description";
            this.colis_loc_Description.Visible = true;
            this.colis_loc_Description.VisibleIndex = 1;
            this.colis_loc_Description.Width = 147;
            // 
            // colis_Leads
            // 
            this.colis_Leads.Caption = "Leads";
            this.colis_Leads.FieldName = "is_Leads";
            this.colis_Leads.Name = "colis_Leads";
            this.colis_Leads.Visible = true;
            this.colis_Leads.VisibleIndex = 2;
            // 
            // colis_SubprimeLeads
            // 
            this.colis_SubprimeLeads.Caption = "Subprime Leads";
            this.colis_SubprimeLeads.FieldName = "is_SubprimeLeads";
            this.colis_SubprimeLeads.Name = "colis_SubprimeLeads";
            this.colis_SubprimeLeads.Visible = true;
            this.colis_SubprimeLeads.VisibleIndex = 3;
            this.colis_SubprimeLeads.Width = 104;
            // 
            // colis_Appointments
            // 
            this.colis_Appointments.Caption = "Appts Set";
            this.colis_Appointments.FieldName = "is_Appointments";
            this.colis_Appointments.Name = "colis_Appointments";
            this.colis_Appointments.Visible = true;
            this.colis_Appointments.VisibleIndex = 5;
            this.colis_Appointments.Width = 80;
            // 
            // colis_StoreSalesPercentage
            // 
            this.colis_StoreSalesPercentage.Caption = "Store %";
            this.colis_StoreSalesPercentage.ColumnEdit = this.repositoryItemTextEditPercentage;
            this.colis_StoreSalesPercentage.FieldName = "is_StoreSalesPercentage";
            this.colis_StoreSalesPercentage.Name = "colis_StoreSalesPercentage";
            this.colis_StoreSalesPercentage.Visible = true;
            this.colis_StoreSalesPercentage.VisibleIndex = 7;
            // 
            // repositoryItemTextEditPercentage
            // 
            this.repositoryItemTextEditPercentage.AutoHeight = false;
            this.repositoryItemTextEditPercentage.Mask.EditMask = "P0";
            this.repositoryItemTextEditPercentage.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.repositoryItemTextEditPercentage.Mask.UseMaskAsDisplayFormat = true;
            this.repositoryItemTextEditPercentage.Name = "repositoryItemTextEditPercentage";
            // 
            // colis_CreatedAt
            // 
            this.colis_CreatedAt.Caption = "Created At";
            this.colis_CreatedAt.DisplayFormat.FormatString = "g";
            this.colis_CreatedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colis_CreatedAt.FieldName = "is_CreatedAt";
            this.colis_CreatedAt.Name = "colis_CreatedAt";
            this.colis_CreatedAt.Visible = true;
            this.colis_CreatedAt.VisibleIndex = 11;
            this.colis_CreatedAt.Width = 183;
            // 
            // colis_CreatedBy_us_PK
            // 
            this.colis_CreatedBy_us_PK.Caption = "Created By ID";
            this.colis_CreatedBy_us_PK.FieldName = "is_CreatedBy_us_PK";
            this.colis_CreatedBy_us_PK.Name = "colis_CreatedBy_us_PK";
            this.colis_CreatedBy_us_PK.Width = 110;
            // 
            // colis_CreatedBy_us_DisplayName
            // 
            this.colis_CreatedBy_us_DisplayName.Caption = "Created By";
            this.colis_CreatedBy_us_DisplayName.FieldName = "is_CreatedBy_us_DisplayName";
            this.colis_CreatedBy_us_DisplayName.Name = "colis_CreatedBy_us_DisplayName";
            this.colis_CreatedBy_us_DisplayName.Visible = true;
            this.colis_CreatedBy_us_DisplayName.VisibleIndex = 10;
            this.colis_CreatedBy_us_DisplayName.Width = 147;
            // 
            // colis_ModifiedAt
            // 
            this.colis_ModifiedAt.Caption = "Modified At";
            this.colis_ModifiedAt.DisplayFormat.FormatString = "g";
            this.colis_ModifiedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colis_ModifiedAt.FieldName = "is_ModifiedAt";
            this.colis_ModifiedAt.Name = "colis_ModifiedAt";
            this.colis_ModifiedAt.Visible = true;
            this.colis_ModifiedAt.VisibleIndex = 9;
            this.colis_ModifiedAt.Width = 151;
            // 
            // colis_ModifiedBy_us_PK
            // 
            this.colis_ModifiedBy_us_PK.Caption = "Modified By ID";
            this.colis_ModifiedBy_us_PK.FieldName = "is_ModifiedBy_us_PK";
            this.colis_ModifiedBy_us_PK.Name = "colis_ModifiedBy_us_PK";
            this.colis_ModifiedBy_us_PK.Width = 158;
            // 
            // colis_ModifiedBy_us_DisplayName
            // 
            this.colis_ModifiedBy_us_DisplayName.Caption = "Modified By";
            this.colis_ModifiedBy_us_DisplayName.FieldName = "is_ModifiedBy_us_DisplayName";
            this.colis_ModifiedBy_us_DisplayName.Name = "colis_ModifiedBy_us_DisplayName";
            this.colis_ModifiedBy_us_DisplayName.Visible = true;
            this.colis_ModifiedBy_us_DisplayName.VisibleIndex = 8;
            this.colis_ModifiedBy_us_DisplayName.Width = 150;
            // 
            // colis_AppointmentShows
            // 
            this.colis_AppointmentShows.Caption = "Shows";
            this.colis_AppointmentShows.FieldName = "is_AppointmentShows";
            this.colis_AppointmentShows.Name = "colis_AppointmentShows";
            this.colis_AppointmentShows.Visible = true;
            this.colis_AppointmentShows.VisibleIndex = 6;
            this.colis_AppointmentShows.Width = 69;
            // 
            // colis_MonthDateString
            // 
            this.colis_MonthDateString.Caption = "Month";
            this.colis_MonthDateString.FieldName = "is_MonthDateString";
            this.colis_MonthDateString.Name = "colis_MonthDateString";
            this.colis_MonthDateString.Visible = true;
            this.colis_MonthDateString.VisibleIndex = 0;
            this.colis_MonthDateString.Width = 80;
            // 
            // colis_LeadsTotal
            // 
            this.colis_LeadsTotal.Caption = "Total Leads";
            this.colis_LeadsTotal.FieldName = "is_LeadsTotal";
            this.colis_LeadsTotal.Name = "colis_LeadsTotal";
            this.colis_LeadsTotal.Visible = true;
            this.colis_LeadsTotal.VisibleIndex = 4;
            // 
            // repositoryItemDateEditMonthYear
            // 
            this.repositoryItemDateEditMonthYear.AutoHeight = false;
            this.repositoryItemDateEditMonthYear.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEditMonthYear.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemDateEditMonthYear.DisplayFormat.FormatString = "{0:mm/yyyy}";
            this.repositoryItemDateEditMonthYear.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemDateEditMonthYear.EditFormat.FormatString = "";
            this.repositoryItemDateEditMonthYear.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.repositoryItemDateEditMonthYear.Mask.EditMask = "";
            this.repositoryItemDateEditMonthYear.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.repositoryItemDateEditMonthYear.Name = "repositoryItemDateEditMonthYear";
            // 
            // uctlInternetSalesGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "uctlInternetSalesGrid";
            this.Size = new System.Drawing.Size(1097, 211);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEditPercentage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditMonthYear.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemDateEditMonthYear)).EndInit();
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
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private BusinessObjects.InternetSalesViewBO internetSalesViewBO1;
        private DevExpress.XtraGrid.Columns.GridColumn colis_PK;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit repositoryItemDateEditMonthYear;
        private DevExpress.XtraGrid.Columns.GridColumn colis_loc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colis_loc_Description;
        private DevExpress.XtraGrid.Columns.GridColumn colis_Leads;
        private DevExpress.XtraGrid.Columns.GridColumn colis_SubprimeLeads;
        private DevExpress.XtraGrid.Columns.GridColumn colis_Appointments;
        private DevExpress.XtraGrid.Columns.GridColumn colis_StoreSalesPercentage;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEditPercentage;
        private DevExpress.XtraGrid.Columns.GridColumn colis_CreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colis_CreatedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colis_CreatedBy_us_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colis_ModifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colis_ModifiedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colis_ModifiedBy_us_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colis_AppointmentShows;
        private DevExpress.XtraGrid.Columns.GridColumn colis_MonthDateString;
        private DevExpress.XtraGrid.Columns.GridColumn colis_LeadsTotal;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreview;
    }
}
