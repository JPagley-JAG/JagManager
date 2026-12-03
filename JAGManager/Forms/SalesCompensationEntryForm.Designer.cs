namespace JAGManager.Forms
{
    partial class SalesCompensationEntryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SalesCompensationEntryForm));
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.uctlSalesCompensationEdit1 = new JAGManager.UserControls.uctlSalesCompensationEdit();
            this.xtraTabControl1 = new DevExpress.XtraTab.XtraTabControl();
            this.xtraTabPage1 = new DevExpress.XtraTab.XtraTabPage();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.uctlSalesCompensationGrid1 = new JAGManager.UserControls.uctlSalesCompensationGrid();
            this.xtraTabPage2 = new DevExpress.XtraTab.XtraTabPage();
            this.uctlSpiffsViewGrid1 = new JAGManager.UserControls.uctlSpiffsViewGrid();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).BeginInit();
            this.splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uctlSalesCompensationEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).BeginInit();
            this.xtraTabControl1.SuspendLayout();
            this.xtraTabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uctlSalesCompensationGrid1)).BeginInit();
            this.xtraTabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uctlSpiffsViewGrid1)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.splitContainerControl1);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 0);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(1266, 743);
            this.PanelControl1.TabIndex = 0;
            // 
            // splitContainerControl1
            // 
            this.splitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerControl1.Horizontal = false;
            this.splitContainerControl1.Location = new System.Drawing.Point(2, 2);
            this.splitContainerControl1.Name = "splitContainerControl1";
            this.splitContainerControl1.Panel1.Controls.Add(this.uctlSalesCompensationEdit1);
            this.splitContainerControl1.Panel1.Text = "Panel1";
            this.splitContainerControl1.Panel2.Controls.Add(this.xtraTabControl1);
            this.splitContainerControl1.Panel2.Text = "Panel2";
            this.splitContainerControl1.Size = new System.Drawing.Size(1262, 739);
            this.splitContainerControl1.SplitterPosition = 352;
            this.splitContainerControl1.TabIndex = 0;
            this.splitContainerControl1.Text = "splitContainerControl1";
            // 
            // uctlSalesCompensationEdit1
            // 
            this.uctlSalesCompensationEdit1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uctlSalesCompensationEdit1.IsHideNewButton = false;
            this.uctlSalesCompensationEdit1.Location = new System.Drawing.Point(0, 0);
            this.uctlSalesCompensationEdit1.Name = "uctlSalesCompensationEdit1";
            this.uctlSalesCompensationEdit1.ParentContainer = this;
            this.uctlSalesCompensationEdit1.Size = new System.Drawing.Size(1262, 352);
            this.uctlSalesCompensationEdit1.TabIndex = 0;
            this.uctlSalesCompensationEdit1.BOSaved += new JAGManager.UserControls.uctlSalesCompensationEdit.BOEventHandler(this.uctlSalesCompensationEdit1_BOSaved);
            this.uctlSalesCompensationEdit1.BOEditing += new JAGManager.UserControls.uctlSalesCompensationEdit.EventHandler(this.uctlSalesCompensationEdit1_BOEditing);
            this.uctlSalesCompensationEdit1.BOUndo += new JAGManager.UserControls.uctlSalesCompensationEdit.EventHandler(this.uctlSalesCompensationEdit1_BOUndo);
            // 
            // xtraTabControl1
            // 
            this.xtraTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xtraTabControl1.Location = new System.Drawing.Point(0, 0);
            this.xtraTabControl1.Name = "xtraTabControl1";
            this.xtraTabControl1.SelectedTabPage = this.xtraTabPage1;
            this.xtraTabControl1.Size = new System.Drawing.Size(1262, 382);
            this.xtraTabControl1.TabIndex = 2;
            this.xtraTabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.xtraTabPage1,
            this.xtraTabPage2});
            // 
            // xtraTabPage1
            // 
            this.xtraTabPage1.Controls.Add(this.groupControl1);
            this.xtraTabPage1.Name = "xtraTabPage1";
            this.xtraTabPage1.Size = new System.Drawing.Size(1256, 354);
            this.xtraTabPage1.Text = "Sales Compensations";
            // 
            // groupControl1
            // 
            this.groupControl1.Controls.Add(this.uctlSalesCompensationGrid1);
            this.groupControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupControl1.Location = new System.Drawing.Point(0, 0);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(1256, 354);
            this.groupControl1.TabIndex = 1;
            this.groupControl1.Text = "Select a record in the grid to view or edit.";
            // 
            // uctlSalesCompensationGrid1
            // 
            this.uctlSalesCompensationGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uctlSalesCompensationGrid1.Location = new System.Drawing.Point(2, 20);
            this.uctlSalesCompensationGrid1.Name = "uctlSalesCompensationGrid1";
            this.uctlSalesCompensationGrid1.ParentContainer = this;
            this.uctlSalesCompensationGrid1.ShowEmailButton = true;
            this.uctlSalesCompensationGrid1.ShowGridAutoFilterRow = true;
            this.uctlSalesCompensationGrid1.ShowGridFooter = true;
            this.uctlSalesCompensationGrid1.ShowImportSpiffsButton = true;
            this.uctlSalesCompensationGrid1.ShowPrintPreviewButton = true;
            this.uctlSalesCompensationGrid1.Size = new System.Drawing.Size(1252, 332);
            this.uctlSalesCompensationGrid1.TabIndex = 0;
            this.uctlSalesCompensationGrid1.Navigated += new JAGManager.UserControls.uctlSalesCompensationGrid.GridEventHandler(this.uctlSalesCompensationGrid1_Navigated);
            this.uctlSalesCompensationGrid1.GridEditing += new System.EventHandler(this.uctlSalesCompensationGrid1_GridEditing);
            this.uctlSalesCompensationGrid1.GridSave += new System.EventHandler(this.uctlSalesCompensationGrid1_GridSave);
            this.uctlSalesCompensationGrid1.ImportSpiffStart += new System.EventHandler(this.uctlSalesCompensationGrid1_ImportSpiffStart);
            this.uctlSalesCompensationGrid1.ImportSpiffEnd += new System.EventHandler(this.uctlSalesCompensationGrid1_ImportSpiffEnd);
            this.uctlSalesCompensationGrid1.FillByDateRange += new System.EventHandler(this.uctlSalesCompensationGrid1_FillByDateRange);
            this.uctlSalesCompensationGrid1.EmailReportStart += new System.EventHandler(this.uctlSalesCompensationGrid1_EmailReportStart);
            this.uctlSalesCompensationGrid1.EmailReportEnd += new System.EventHandler(this.uctlSalesCompensationGrid1_EmailReportEnd);
            // 
            // xtraTabPage2
            // 
            this.xtraTabPage2.Controls.Add(this.uctlSpiffsViewGrid1);
            this.xtraTabPage2.Name = "xtraTabPage2";
            this.xtraTabPage2.Size = new System.Drawing.Size(1256, 354);
            this.xtraTabPage2.Text = "Approved Spiffs Not Imported";
            // 
            // uctlSpiffsViewGrid1
            // 
            this.uctlSpiffsViewGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uctlSpiffsViewGrid1.Location = new System.Drawing.Point(0, 0);
            this.uctlSpiffsViewGrid1.Name = "uctlSpiffsViewGrid1";
            this.uctlSpiffsViewGrid1.ParentContainer = this;
            this.uctlSpiffsViewGrid1.ShowPrintPreviewButton = true;
            this.uctlSpiffsViewGrid1.ShowRefreshButton = true;
            this.uctlSpiffsViewGrid1.Size = new System.Drawing.Size(1256, 354);
            this.uctlSpiffsViewGrid1.TabIndex = 0;
            // 
            // SalesCompensationEntryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoShowDeleteConfirmation = false;
            this.ClientSize = new System.Drawing.Size(1266, 743);
            this.Controls.Add(this.PanelControl1);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "SalesCompensationEntryForm";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "Sales Compensation Entry";
            this.Load += new System.EventHandler(this.SalesCompensatoinEntryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerControl1)).EndInit();
            this.splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uctlSalesCompensationEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xtraTabControl1)).EndInit();
            this.xtraTabControl1.ResumeLayout(false);
            this.xtraTabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uctlSalesCompensationGrid1)).EndInit();
            this.xtraTabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uctlSpiffsViewGrid1)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl PanelControl1;

        #endregion
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private UserControls.uctlSalesCompensationEdit uctlSalesCompensationEdit1;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private UserControls.uctlSalesCompensationGrid uctlSalesCompensationGrid1;
        private DevExpress.XtraTab.XtraTabControl xtraTabControl1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage1;
        private DevExpress.XtraTab.XtraTabPage xtraTabPage2;
        private UserControls.uctlSpiffsViewGrid uctlSpiffsViewGrid1;

    }
}

