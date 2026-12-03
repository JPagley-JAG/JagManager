namespace JAGManager.UserControls
{
    partial class uctlSalesCompensationDetailsViewGrid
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
            this.salesCompensationDetailsViewBO1 = new JAGManager.BusinessObjects.SalesCompensationDetailsViewBO(this.components);
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.bbtnPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colsc_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_PayrollDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_DealNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_CustomerName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_Commission_NewVehicleAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_Commission_UsedVehicleAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_Commission_OtherAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_Commission_ChristmasClubAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_SpiffAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_spif_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_ARAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_MonthEndSpiffAmount = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colscd_StockNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_DisplayName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsc_sp_EmployeeNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // salesCompensationDetailsViewBO1
            // 
            this.salesCompensationDetailsViewBO1.ParentContainer = this;
            this.salesCompensationDetailsViewBO1.SynchronizingObject = this;
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.salesCompensationDetailsViewBO1;
            this.businessBindingSource1.ParentForm = this;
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
            this.bbtnPrintPreview});
            this.barManager1.MaxItemId = 1;
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 0;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.bbtnPrintPreview)});
            this.bar1.OptionsBar.AllowQuickCustomization = false;
            this.bar1.OptionsBar.DrawDragBorder = false;
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.Text = "Tools";
            // 
            // bbtnPrintPreview
            // 
            this.bbtnPrintPreview.Caption = "Print Preview";
            this.bbtnPrintPreview.Glyph = global::JAGManager.Properties.Resources.document_view;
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
            this.barDockControlTop.Size = new System.Drawing.Size(821, 26);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 325);
            this.barDockControlBottom.Size = new System.Drawing.Size(821, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 26);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 299);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(821, 26);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 299);
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.businessBindingSource1;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 26);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.barManager1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(821, 299);
            this.gridControl1.TabIndex = 4;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colsc_PK,
            this.colsc_sp_PK,
            this.colsc_PayrollDate,
            this.colscd_PK,
            this.colscd_DealNumber,
            this.colscd_CustomerName,
            this.colscd_Commission_NewVehicleAmount,
            this.colscd_Commission_UsedVehicleAmount,
            this.colscd_Commission_OtherAmount,
            this.colscd_Commission_ChristmasClubAmount,
            this.colscd_SpiffAmount,
            this.colscd_spif_PK,
            this.colscd_ARAmount,
            this.colscd_MonthEndSpiffAmount,
            this.colscd_StockNumber,
            this.colsc_sp_DisplayName,
            this.colsc_sp_EmployeeNumber});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // colsc_PK
            // 
            this.colsc_PK.Caption = "Sales Compensation ID";
            this.colsc_PK.FieldName = "sc_PK";
            this.colsc_PK.Name = "colsc_PK";
            this.colsc_PK.Width = 196;
            // 
            // colsc_sp_PK
            // 
            this.colsc_sp_PK.Caption = "Sales Person ID";
            this.colsc_sp_PK.FieldName = "sc_sp_PK";
            this.colsc_sp_PK.Name = "colsc_sp_PK";
            this.colsc_sp_PK.Width = 149;
            // 
            // colsc_PayrollDate
            // 
            this.colsc_PayrollDate.Caption = "Payroll Date";
            this.colsc_PayrollDate.FieldName = "sc_PayrollDate";
            this.colsc_PayrollDate.Name = "colsc_PayrollDate";
            this.colsc_PayrollDate.Visible = true;
            this.colsc_PayrollDate.VisibleIndex = 0;
            this.colsc_PayrollDate.Width = 149;
            // 
            // colscd_PK
            // 
            this.colscd_PK.Caption = "Detail ID";
            this.colscd_PK.FieldName = "scd_PK";
            this.colscd_PK.Name = "colscd_PK";
            // 
            // colscd_DealNumber
            // 
            this.colscd_DealNumber.Caption = "Deal Number";
            this.colscd_DealNumber.FieldName = "scd_DealNumber";
            this.colscd_DealNumber.Name = "colscd_DealNumber";
            this.colscd_DealNumber.Visible = true;
            this.colscd_DealNumber.VisibleIndex = 3;
            this.colscd_DealNumber.Width = 132;
            // 
            // colscd_CustomerName
            // 
            this.colscd_CustomerName.Caption = "Customer Name";
            this.colscd_CustomerName.FieldName = "scd_CustomerName";
            this.colscd_CustomerName.Name = "colscd_CustomerName";
            this.colscd_CustomerName.Visible = true;
            this.colscd_CustomerName.VisibleIndex = 5;
            this.colscd_CustomerName.Width = 145;
            // 
            // colscd_Commission_NewVehicleAmount
            // 
            this.colscd_Commission_NewVehicleAmount.Caption = "New Vehicle Commission $";
            this.colscd_Commission_NewVehicleAmount.FieldName = "scd_Commission_NewVehicleAmount";
            this.colscd_Commission_NewVehicleAmount.Name = "colscd_Commission_NewVehicleAmount";
            this.colscd_Commission_NewVehicleAmount.Visible = true;
            this.colscd_Commission_NewVehicleAmount.VisibleIndex = 6;
            this.colscd_Commission_NewVehicleAmount.Width = 149;
            // 
            // colscd_Commission_UsedVehicleAmount
            // 
            this.colscd_Commission_UsedVehicleAmount.Caption = "Used Vehicle Commission $";
            this.colscd_Commission_UsedVehicleAmount.FieldName = "scd_Commission_UsedVehicleAmount";
            this.colscd_Commission_UsedVehicleAmount.Name = "colscd_Commission_UsedVehicleAmount";
            this.colscd_Commission_UsedVehicleAmount.Visible = true;
            this.colscd_Commission_UsedVehicleAmount.VisibleIndex = 7;
            this.colscd_Commission_UsedVehicleAmount.Width = 147;
            // 
            // colscd_Commission_OtherAmount
            // 
            this.colscd_Commission_OtherAmount.Caption = "Other Vehicle Commission $";
            this.colscd_Commission_OtherAmount.FieldName = "scd_Commission_OtherAmount";
            this.colscd_Commission_OtherAmount.Name = "colscd_Commission_OtherAmount";
            this.colscd_Commission_OtherAmount.Visible = true;
            this.colscd_Commission_OtherAmount.VisibleIndex = 9;
            this.colscd_Commission_OtherAmount.Width = 166;
            // 
            // colscd_Commission_ChristmasClubAmount
            // 
            this.colscd_Commission_ChristmasClubAmount.Caption = "Christmas Club $";
            this.colscd_Commission_ChristmasClubAmount.FieldName = "scd_Commission_ChristmasClubAmount";
            this.colscd_Commission_ChristmasClubAmount.Name = "colscd_Commission_ChristmasClubAmount";
            this.colscd_Commission_ChristmasClubAmount.Visible = true;
            this.colscd_Commission_ChristmasClubAmount.VisibleIndex = 8;
            this.colscd_Commission_ChristmasClubAmount.Width = 118;
            // 
            // colscd_SpiffAmount
            // 
            this.colscd_SpiffAmount.Caption = "Spiff $";
            this.colscd_SpiffAmount.FieldName = "scd_SpiffAmount";
            this.colscd_SpiffAmount.Name = "colscd_SpiffAmount";
            this.colscd_SpiffAmount.Visible = true;
            this.colscd_SpiffAmount.VisibleIndex = 11;
            this.colscd_SpiffAmount.Width = 94;
            // 
            // colscd_spif_PK
            // 
            this.colscd_spif_PK.Caption = "Spiff PK";
            this.colscd_spif_PK.FieldName = "scd_spif_PK";
            this.colscd_spif_PK.Name = "colscd_spif_PK";
            // 
            // colscd_ARAmount
            // 
            this.colscd_ARAmount.Caption = "A/R $";
            this.colscd_ARAmount.FieldName = "scd_ARAmount";
            this.colscd_ARAmount.Name = "colscd_ARAmount";
            this.colscd_ARAmount.Visible = true;
            this.colscd_ARAmount.VisibleIndex = 10;
            // 
            // colscd_MonthEndSpiffAmount
            // 
            this.colscd_MonthEndSpiffAmount.Caption = "Month End Spiff $";
            this.colscd_MonthEndSpiffAmount.FieldName = "scd_MonthEndSpiffAmount";
            this.colscd_MonthEndSpiffAmount.Name = "colscd_MonthEndSpiffAmount";
            this.colscd_MonthEndSpiffAmount.Visible = true;
            this.colscd_MonthEndSpiffAmount.VisibleIndex = 12;
            this.colscd_MonthEndSpiffAmount.Width = 118;
            // 
            // colscd_StockNumber
            // 
            this.colscd_StockNumber.Caption = "Stock Number";
            this.colscd_StockNumber.FieldName = "scd_StockNumber";
            this.colscd_StockNumber.Name = "colscd_StockNumber";
            this.colscd_StockNumber.Visible = true;
            this.colscd_StockNumber.VisibleIndex = 4;
            this.colscd_StockNumber.Width = 111;
            // 
            // colsc_sp_DisplayName
            // 
            this.colsc_sp_DisplayName.Caption = "Sales Person";
            this.colsc_sp_DisplayName.FieldName = "sc_sp_DisplayName";
            this.colsc_sp_DisplayName.Name = "colsc_sp_DisplayName";
            this.colsc_sp_DisplayName.Visible = true;
            this.colsc_sp_DisplayName.VisibleIndex = 1;
            this.colsc_sp_DisplayName.Width = 134;
            // 
            // colsc_sp_EmployeeNumber
            // 
            this.colsc_sp_EmployeeNumber.Caption = "Employee Number";
            this.colsc_sp_EmployeeNumber.FieldName = "sc_sp_EmployeeNumber";
            this.colsc_sp_EmployeeNumber.Name = "colsc_sp_EmployeeNumber";
            this.colsc_sp_EmployeeNumber.Visible = true;
            this.colsc_sp_EmployeeNumber.VisibleIndex = 2;
            this.colsc_sp_EmployeeNumber.Width = 153;
            // 
            // uctlSalesCompensationDetailsViewGrid
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "uctlSalesCompensationDetailsViewGrid";
            this.Size = new System.Drawing.Size(821, 325);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private BusinessObjects.SalesCompensationDetailsViewBO salesCompensationDetailsViewBO1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreview;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_PayrollDate;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_DealNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_CustomerName;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_Commission_NewVehicleAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_Commission_UsedVehicleAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_Commission_OtherAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_Commission_ChristmasClubAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_SpiffAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_spif_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_ARAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_MonthEndSpiffAmount;
        private DevExpress.XtraGrid.Columns.GridColumn colscd_StockNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_DisplayName;
        private DevExpress.XtraGrid.Columns.GridColumn colsc_sp_EmployeeNumber;
    }
}
