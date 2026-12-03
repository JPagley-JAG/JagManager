namespace JAGManager.Forms
{
    partial class InternetSalesEntryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InternetSalesEntryForm));
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.uctlInternetSalesEdit1 = new JAGManager.UserControls.uctlInternetSalesEdit();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.uctlInternetSalesGrid1 = new JAGManager.UserControls.uctlInternetSalesGrid();
            this.dockManager1 = new DevExpress.XtraBars.Docking.DockManager(this.components);
            this.dockPanel1 = new DevExpress.XtraBars.Docking.DockPanel();
            this.dockPanel1_Container = new DevExpress.XtraBars.Docking.ControlContainer();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uctlInternetSalesEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uctlInternetSalesGrid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dockManager1)).BeginInit();
            this.dockPanel1.SuspendLayout();
            this.dockPanel1_Container.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.uctlInternetSalesEdit1);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 0);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(1184, 359);
            this.PanelControl1.TabIndex = 0;
            // 
            // uctlInternetSalesEdit1
            // 
            this.uctlInternetSalesEdit1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uctlInternetSalesEdit1.IsHideNewButton = false;
            this.uctlInternetSalesEdit1.Location = new System.Drawing.Point(2, 2);
            this.uctlInternetSalesEdit1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uctlInternetSalesEdit1.Name = "uctlInternetSalesEdit1";
            this.uctlInternetSalesEdit1.ParentContainer = this;
            this.uctlInternetSalesEdit1.Size = new System.Drawing.Size(1180, 355);
            this.uctlInternetSalesEdit1.TabIndex = 0;
            this.uctlInternetSalesEdit1.BOSaved += new JAGManager.UserControls.uctlInternetSalesEdit.BOEventHandler(this.uctlInternetSalesEdit1_BOSaved);
            this.uctlInternetSalesEdit1.BOEditing += new JAGManager.UserControls.uctlInternetSalesEdit.EventHandler(this.uctlInternetSalesEdit1_BOEditing);
            this.uctlInternetSalesEdit1.BOUndo += new JAGManager.UserControls.uctlInternetSalesEdit.EventHandler(this.uctlInternetSalesEdit1_BOUndo);
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.uctlInternetSalesGrid1);
            this.groupControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl1.Location = new System.Drawing.Point(0, 0);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(1176, 211);
            this.groupControl1.TabIndex = 1;
            this.groupControl1.Text = "Select a record in the grid to view or edit.";
            // 
            // uctlInternetSalesGrid1
            // 
            this.uctlInternetSalesGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uctlInternetSalesGrid1.Location = new System.Drawing.Point(2, 20);
            this.uctlInternetSalesGrid1.Name = "uctlInternetSalesGrid1";
            this.uctlInternetSalesGrid1.ParentContainer = this;
            this.uctlInternetSalesGrid1.Size = new System.Drawing.Size(1172, 189);
            this.uctlInternetSalesGrid1.TabIndex = 0;
            this.uctlInternetSalesGrid1.Navigated += new JAGManager.UserControls.uctlInternetSalesGrid.GridEventHandler(this.uctlInternetSalesGrid1_Navigated);
            // 
            // dockManager1
            // 
            this.dockManager1.Form = this;
            this.dockManager1.RootPanels.AddRange(new DevExpress.XtraBars.Docking.DockPanel[] {
            this.dockPanel1});
            this.dockManager1.TopZIndexControls.AddRange(new string[] {
            "DevExpress.XtraBars.BarDockControl",
            "DevExpress.XtraBars.StandaloneBarDockControl",
            "System.Windows.Forms.StatusBar",
            "System.Windows.Forms.MenuStrip",
            "System.Windows.Forms.StatusStrip",
            "DevExpress.XtraBars.Ribbon.RibbonStatusBar",
            "DevExpress.XtraBars.Ribbon.RibbonControl",
            "DevExpress.XtraBars.Navigation.OfficeNavigationBar",
            "DevExpress.XtraBars.Navigation.TileNavPane"});
            // 
            // dockPanel1
            // 
            this.dockPanel1.Controls.Add(this.dockPanel1_Container);
            this.dockPanel1.Dock = DevExpress.XtraBars.Docking.DockingStyle.Bottom;
            this.dockPanel1.ID = new System.Guid("457c4d2c-7d52-40d5-9311-e835f19d1f8b");
            this.dockPanel1.Image = global::JAGManager.Properties.Resources.SFBrowse;
            this.dockPanel1.Location = new System.Drawing.Point(0, 359);
            this.dockPanel1.Name = "dockPanel1";
            this.dockPanel1.Options.AllowDockAsTabbedDocument = false;
            this.dockPanel1.Options.AllowDockFill = false;
            this.dockPanel1.Options.AllowDockLeft = false;
            this.dockPanel1.Options.AllowDockRight = false;
            this.dockPanel1.Options.AllowDockTop = false;
            this.dockPanel1.Options.AllowFloating = false;
            this.dockPanel1.Options.ShowCloseButton = false;
            this.dockPanel1.Options.ShowMaximizeButton = false;
            this.dockPanel1.OriginalSize = new System.Drawing.Size(200, 238);
            this.dockPanel1.Size = new System.Drawing.Size(1184, 238);
            this.dockPanel1.TabStop = false;
            this.dockPanel1.Text = "Search";
            // 
            // dockPanel1_Container
            // 
            this.dockPanel1_Container.Controls.Add(this.groupControl1);
            this.dockPanel1_Container.Location = new System.Drawing.Point(4, 23);
            this.dockPanel1_Container.Name = "dockPanel1_Container";
            this.dockPanel1_Container.Size = new System.Drawing.Size(1176, 211);
            this.dockPanel1_Container.TabIndex = 0;
            // 
            // InternetSalesEntryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoShowDeleteConfirmation = false;
            this.ClientSize = new System.Drawing.Size(1184, 597);
            this.Controls.Add(this.PanelControl1);
            this.Controls.Add(this.dockPanel1);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "InternetSalesEntryForm";
            this.Text = "Internet MTD Report";
            this.Load += new System.EventHandler(this.InternetSalesEntryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uctlInternetSalesEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uctlInternetSalesGrid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dockManager1)).EndInit();
            this.dockPanel1.ResumeLayout(false);
            this.dockPanel1_Container.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl PanelControl1;

        #endregion
        private UserControls.uctlInternetSalesEdit uctlInternetSalesEdit1;
        private UserControls.uctlInternetSalesGrid uctlInternetSalesGrid1;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraBars.Docking.DockPanel dockPanel1;
        private DevExpress.XtraBars.Docking.ControlContainer dockPanel1_Container;
        private DevExpress.XtraBars.Docking.DockManager dockManager1;

    }
}

