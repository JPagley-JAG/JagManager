namespace JAGManager.Forms
{
    partial class MainMDIForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMDIForm));
            this.defaultLookAndFeel1 = new DevExpress.LookAndFeel.DefaultLookAndFeel(this.components);
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.toolBarSalesCompensation = new DevExpress.XtraBars.BarButtonItem();
            this.toolBarBonusCheckAproval = new DevExpress.XtraBars.BarButtonItem();
            this.toolBarInternetSales = new DevExpress.XtraBars.BarButtonItem();
            this.bar2 = new DevExpress.XtraBars.Bar();
            this.mnuFile = new DevExpress.XtraBars.BarSubItem();
            this.mnuFile_Exit = new DevExpress.XtraBars.BarButtonItem();
            this.mnuBonusChecks = new DevExpress.XtraBars.BarSubItem();
            this.mnuBonusChecks_Approval = new DevExpress.XtraBars.BarButtonItem();
            this.mnuBonusChecks_ApprovalHistory = new DevExpress.XtraBars.BarButtonItem();
            this.mnuBonusChecks_Add = new DevExpress.XtraBars.BarButtonItem();
            this.mnuTools = new DevExpress.XtraBars.BarSubItem();
            this.mnuTools_SalesCompensationExport = new DevExpress.XtraBars.BarButtonItem();
            this.mnuTools_Maintenance = new DevExpress.XtraBars.BarSubItem();
            this.mnuTools_Maintenance_InternetMTDReportLockedMonths = new DevExpress.XtraBars.BarButtonItem();
            this.mnuTools_Maintenance_Locations = new DevExpress.XtraBars.BarButtonItem();
            this.mnuTools_Maintenance_SalesPeople = new DevExpress.XtraBars.BarButtonItem();
            this.mnuTools_RoleBaseSecurityEditor = new DevExpress.XtraBars.BarButtonItem();
            this.mnuHelp = new DevExpress.XtraBars.BarSubItem();
            this.mnuHelp_EmailSettings = new DevExpress.XtraBars.BarButtonItem();
            this.mnuHelp_SalesCompensationCalculator = new DevExpress.XtraBars.BarButtonItem();
            this.mnuHelp_About = new DevExpress.XtraBars.BarButtonItem();
            this.mnuHelp_Test = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.barButtonItem1 = new DevExpress.XtraBars.BarButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // defaultLookAndFeel1
            // 
            this.defaultLookAndFeel1.LookAndFeel.SkinName = "Blue";
            // 
            // barManager1
            // 
            this.barManager1.Bars.AddRange(new DevExpress.XtraBars.Bar[] {
            this.bar1,
            this.bar2});
            this.barManager1.DockControls.Add(this.barDockControlTop);
            this.barManager1.DockControls.Add(this.barDockControlBottom);
            this.barManager1.DockControls.Add(this.barDockControlLeft);
            this.barManager1.DockControls.Add(this.barDockControlRight);
            this.barManager1.Form = this;
            this.barManager1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.mnuFile,
            this.mnuTools,
            this.mnuHelp,
            this.mnuTools_RoleBaseSecurityEditor,
            this.toolBarSalesCompensation,
            this.mnuFile_Exit,
            this.mnuHelp_About,
            this.mnuHelp_SalesCompensationCalculator,
            this.barButtonItem1,
            this.mnuTools_Maintenance,
            this.mnuTools_Maintenance_SalesPeople,
            this.mnuTools_Maintenance_Locations,
            this.mnuHelp_EmailSettings,
            this.mnuTools_Maintenance_InternetMTDReportLockedMonths,
            this.mnuBonusChecks_Add,
            this.toolBarBonusCheckAproval,
            this.mnuBonusChecks,
            this.mnuBonusChecks_Approval,
            this.mnuBonusChecks_ApprovalHistory,
            this.mnuHelp_Test,
            this.toolBarInternetSales,
            this.mnuTools_SalesCompensationExport});
            this.barManager1.MainMenu = this.bar2;
            this.barManager1.MaxItemId = 22;
            // 
            // bar1
            // 
            this.bar1.BarName = "Tools";
            this.bar1.DockCol = 0;
            this.bar1.DockRow = 1;
            this.bar1.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar1.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.toolBarSalesCompensation),
            new DevExpress.XtraBars.LinkPersistInfo(this.toolBarBonusCheckAproval),
            new DevExpress.XtraBars.LinkPersistInfo(this.toolBarInternetSales)});
            this.bar1.OptionsBar.AllowQuickCustomization = false;
            this.bar1.OptionsBar.DrawDragBorder = false;
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.Text = "Tools";
            // 
            // toolBarSalesCompensation
            // 
            this.toolBarSalesCompensation.Caption = "Sales Compensation";
            this.toolBarSalesCompensation.Glyph = global::JAGManager.Properties.Resources.money;
            this.toolBarSalesCompensation.Id = 4;
            this.toolBarSalesCompensation.Name = "toolBarSalesCompensation";
            this.toolBarSalesCompensation.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.toolBarSalesCompensation.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.toolBarSalesCompensation_ItemClick);
            // 
            // toolBarBonusCheckAproval
            // 
            this.toolBarBonusCheckAproval.Caption = "Bonus Check Approval";
            this.toolBarBonusCheckAproval.Glyph = global::JAGManager.Properties.Resources.element_ok;
            this.toolBarBonusCheckAproval.Id = 15;
            this.toolBarBonusCheckAproval.Name = "toolBarBonusCheckAproval";
            this.toolBarBonusCheckAproval.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.toolBarBonusCheckAproval.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.toolBarBonusCheckAproval_ItemClick);
            // 
            // toolBarInternetSales
            // 
            this.toolBarInternetSales.Caption = "Internet MTD Report";
            this.toolBarInternetSales.Glyph = global::JAGManager.Properties.Resources.earth;
            this.toolBarInternetSales.Id = 20;
            this.toolBarInternetSales.Name = "toolBarInternetSales";
            this.toolBarInternetSales.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.toolBarInternetSales.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.toolBarInternetSales.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.toolBarInternetSales_ItemClick);
            // 
            // bar2
            // 
            this.bar2.BarName = "Main menu";
            this.bar2.DockCol = 0;
            this.bar2.DockRow = 0;
            this.bar2.DockStyle = DevExpress.XtraBars.BarDockStyle.Top;
            this.bar2.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuFile),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuBonusChecks),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuTools),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuHelp)});
            this.bar2.OptionsBar.AllowQuickCustomization = false;
            this.bar2.OptionsBar.DrawDragBorder = false;
            this.bar2.OptionsBar.MultiLine = true;
            this.bar2.OptionsBar.UseWholeRow = true;
            this.bar2.Text = "Main menu";
            // 
            // mnuFile
            // 
            this.mnuFile.Caption = "File";
            this.mnuFile.Id = 0;
            this.mnuFile.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuFile_Exit)});
            this.mnuFile.Name = "mnuFile";
            // 
            // mnuFile_Exit
            // 
            this.mnuFile_Exit.Caption = "Exit";
            this.mnuFile_Exit.Id = 5;
            this.mnuFile_Exit.Name = "mnuFile_Exit";
            this.mnuFile_Exit.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuFile_Exit_ItemClick);
            // 
            // mnuBonusChecks
            // 
            this.mnuBonusChecks.Caption = "Bonus Checks";
            this.mnuBonusChecks.Id = 16;
            this.mnuBonusChecks.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuBonusChecks_Approval),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuBonusChecks_ApprovalHistory),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuBonusChecks_Add)});
            this.mnuBonusChecks.Name = "mnuBonusChecks";
            // 
            // mnuBonusChecks_Approval
            // 
            this.mnuBonusChecks_Approval.Caption = "Approval";
            this.mnuBonusChecks_Approval.Glyph = global::JAGManager.Properties.Resources.element_ok;
            this.mnuBonusChecks_Approval.Id = 17;
            this.mnuBonusChecks_Approval.Name = "mnuBonusChecks_Approval";
            this.mnuBonusChecks_Approval.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuBonusChecks_Approval_ItemClick);
            // 
            // mnuBonusChecks_ApprovalHistory
            // 
            this.mnuBonusChecks_ApprovalHistory.Caption = "Approval History";
            this.mnuBonusChecks_ApprovalHistory.Glyph = global::JAGManager.Properties.Resources.element_view;
            this.mnuBonusChecks_ApprovalHistory.Id = 18;
            this.mnuBonusChecks_ApprovalHistory.Name = "mnuBonusChecks_ApprovalHistory";
            this.mnuBonusChecks_ApprovalHistory.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuBonusChecks_ApprovalHistory_ItemClick);
            // 
            // mnuBonusChecks_Add
            // 
            this.mnuBonusChecks_Add.Caption = "Add Bonus Check";
            this.mnuBonusChecks_Add.Glyph = global::JAGManager.Properties.Resources.element_add;
            this.mnuBonusChecks_Add.Id = 14;
            this.mnuBonusChecks_Add.Name = "mnuBonusChecks_Add";
            this.mnuBonusChecks_Add.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuBonusChecks_Add_ItemClick);
            // 
            // mnuTools
            // 
            this.mnuTools.Caption = "Tools";
            this.mnuTools.Id = 1;
            this.mnuTools.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuTools_SalesCompensationExport),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuTools_Maintenance),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuTools_RoleBaseSecurityEditor)});
            this.mnuTools.Name = "mnuTools";
            // 
            // mnuTools_SalesCompensationExport
            // 
            this.mnuTools_SalesCompensationExport.Caption = "Sales Compensation Export";
            this.mnuTools_SalesCompensationExport.Glyph = global::JAGManager.Properties.Resources.application_go;
            this.mnuTools_SalesCompensationExport.Id = 21;
            this.mnuTools_SalesCompensationExport.Name = "mnuTools_SalesCompensationExport";
            this.mnuTools_SalesCompensationExport.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuTools_SalesCompensationExport_ItemClick);
            // 
            // mnuTools_Maintenance
            // 
            this.mnuTools_Maintenance.Caption = "Maintenance";
            this.mnuTools_Maintenance.Glyph = global::JAGManager.Properties.Resources.documents_gear;
            this.mnuTools_Maintenance.Id = 9;
            this.mnuTools_Maintenance.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuTools_Maintenance_InternetMTDReportLockedMonths),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuTools_Maintenance_Locations),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuTools_Maintenance_SalesPeople)});
            this.mnuTools_Maintenance.Name = "mnuTools_Maintenance";
            // 
            // mnuTools_Maintenance_InternetMTDReportLockedMonths
            // 
            this.mnuTools_Maintenance_InternetMTDReportLockedMonths.Caption = "Internet MTD Report Locked Months";
            this.mnuTools_Maintenance_InternetMTDReportLockedMonths.Id = 13;
            this.mnuTools_Maintenance_InternetMTDReportLockedMonths.Name = "mnuTools_Maintenance_InternetMTDReportLockedMonths";
            this.mnuTools_Maintenance_InternetMTDReportLockedMonths.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuTools_Maintenance_InternetMTDReportLockedMonths_ItemClick);
            // 
            // mnuTools_Maintenance_Locations
            // 
            this.mnuTools_Maintenance_Locations.Caption = "Locations";
            this.mnuTools_Maintenance_Locations.Id = 11;
            this.mnuTools_Maintenance_Locations.Name = "mnuTools_Maintenance_Locations";
            this.mnuTools_Maintenance_Locations.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuTools_Maintenance_Locations_ItemClick);
            // 
            // mnuTools_Maintenance_SalesPeople
            // 
            this.mnuTools_Maintenance_SalesPeople.Caption = "Sales People";
            this.mnuTools_Maintenance_SalesPeople.Id = 10;
            this.mnuTools_Maintenance_SalesPeople.Name = "mnuTools_Maintenance_SalesPeople";
            this.mnuTools_Maintenance_SalesPeople.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuTools_Maintenance_SalesPeople_ItemClick);
            // 
            // mnuTools_RoleBaseSecurityEditor
            // 
            this.mnuTools_RoleBaseSecurityEditor.Caption = "Role Base Security Editor";
            this.mnuTools_RoleBaseSecurityEditor.Glyph = global::JAGManager.Properties.Resources.shield_yellow;
            this.mnuTools_RoleBaseSecurityEditor.Id = 3;
            this.mnuTools_RoleBaseSecurityEditor.Name = "mnuTools_RoleBaseSecurityEditor";
            this.mnuTools_RoleBaseSecurityEditor.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuTools_RoleBaseSecurityEditor_ItemClick);
            // 
            // mnuHelp
            // 
            this.mnuHelp.Caption = "Help";
            this.mnuHelp.Id = 2;
            this.mnuHelp.LinksPersistInfo.AddRange(new DevExpress.XtraBars.LinkPersistInfo[] {
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuHelp_EmailSettings),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuHelp_SalesCompensationCalculator),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuHelp_About),
            new DevExpress.XtraBars.LinkPersistInfo(this.mnuHelp_Test)});
            this.mnuHelp.Name = "mnuHelp";
            // 
            // mnuHelp_EmailSettings
            // 
            this.mnuHelp_EmailSettings.Caption = "Email Settings";
            this.mnuHelp_EmailSettings.Id = 12;
            this.mnuHelp_EmailSettings.Name = "mnuHelp_EmailSettings";
            this.mnuHelp_EmailSettings.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuHelp_EmailSettings_ItemClick);
            // 
            // mnuHelp_SalesCompensationCalculator
            // 
            this.mnuHelp_SalesCompensationCalculator.Caption = "Sales Compensation Calculator";
            this.mnuHelp_SalesCompensationCalculator.Id = 7;
            this.mnuHelp_SalesCompensationCalculator.Name = "mnuHelp_SalesCompensationCalculator";
            this.mnuHelp_SalesCompensationCalculator.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.mnuHelp_SalesCompensationCalculator.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuHelp_SalesCompensationCalculator_ItemClick);
            // 
            // mnuHelp_About
            // 
            this.mnuHelp_About.Caption = "About";
            this.mnuHelp_About.Id = 6;
            this.mnuHelp_About.Name = "mnuHelp_About";
            this.mnuHelp_About.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuHelp_About_ItemClick);
            // 
            // mnuHelp_Test
            // 
            this.mnuHelp_Test.Caption = "Open Internet Sales";
            this.mnuHelp_Test.Id = 19;
            this.mnuHelp_Test.Name = "mnuHelp_Test";
            this.mnuHelp_Test.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.mnuHelp_Test.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.mnuHelp_Test_ItemClick);
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.barDockControlTop.Size = new System.Drawing.Size(1207, 54);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 727);
            this.barDockControlBottom.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.barDockControlBottom.Size = new System.Drawing.Size(1207, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 54);
            this.barDockControlLeft.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 673);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(1207, 54);
            this.barDockControlRight.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 673);
            // 
            // barButtonItem1
            // 
            this.barButtonItem1.Caption = "barButtonItem1";
            this.barButtonItem1.Id = 8;
            this.barButtonItem1.Name = "barButtonItem1";
            // 
            // MainMDIForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1207, 727);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MainMDIForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainMDIForm";
            this.Load += new System.EventHandler(this.MainMDIForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevExpress.LookAndFeel.DefaultLookAndFeel defaultLookAndFeel1;
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.Bar bar2;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraBars.BarSubItem mnuFile;
        private DevExpress.XtraBars.BarSubItem mnuTools;
        private DevExpress.XtraBars.BarButtonItem mnuTools_RoleBaseSecurityEditor;
        private DevExpress.XtraBars.BarSubItem mnuHelp;
        private DevExpress.XtraBars.BarButtonItem toolBarSalesCompensation;
        private DevExpress.XtraBars.BarButtonItem mnuFile_Exit;
        private DevExpress.XtraBars.BarButtonItem mnuHelp_About;
        private DevExpress.XtraBars.BarButtonItem mnuHelp_SalesCompensationCalculator;
        private DevExpress.XtraBars.BarSubItem mnuTools_Maintenance;
        private DevExpress.XtraBars.BarButtonItem mnuTools_Maintenance_SalesPeople;
        private DevExpress.XtraBars.BarButtonItem barButtonItem1;
        private DevExpress.XtraBars.BarButtonItem mnuTools_Maintenance_Locations;
        private DevExpress.XtraBars.BarButtonItem mnuHelp_EmailSettings;
        private DevExpress.XtraBars.BarButtonItem mnuTools_Maintenance_InternetMTDReportLockedMonths;
        private DevExpress.XtraBars.BarButtonItem mnuBonusChecks_Add;
        private DevExpress.XtraBars.BarButtonItem toolBarBonusCheckAproval;
        private DevExpress.XtraBars.BarSubItem mnuBonusChecks;
        private DevExpress.XtraBars.BarButtonItem mnuBonusChecks_Approval;
        private DevExpress.XtraBars.BarButtonItem mnuBonusChecks_ApprovalHistory;
        private DevExpress.XtraBars.BarButtonItem mnuHelp_Test;
        private DevExpress.XtraBars.BarButtonItem toolBarInternetSales;
        private DevExpress.XtraBars.BarButtonItem mnuTools_SalesCompensationExport;


    }
}

