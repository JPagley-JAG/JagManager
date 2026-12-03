namespace JAGManager.Forms
{
    partial class DataDeletedHistoryForm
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
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.coldd_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coldd_us_PK_DeletedBy = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coldd_us_PK_DeletedBy_Name = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coldd_DeletedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coldd_us_PK_Owner = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coldd_us_PK_Owner_Name = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coldd_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemMemoEditDescription = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.coldd_TableName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.coldd_Parent_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.bbtnPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.gridView2 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.dataDeletedViewBO1 = new JAGManager.BusinessObjects.DataDeletedViewBO(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEditDescription)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.gridControl1);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 26);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(676, 352);
            this.PanelControl1.TabIndex = 0;
            // 
            // gridControl1
            // 
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(2, 2);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.barManager1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemMemoEditDescription});
            this.gridControl1.Size = new System.Drawing.Size(672, 348);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1,
            this.gridView2});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.coldd_PK,
            this.coldd_us_PK_DeletedBy,
            this.coldd_us_PK_DeletedBy_Name,
            this.coldd_DeletedAt,
            this.coldd_us_PK_Owner,
            this.coldd_us_PK_Owner_Name,
            this.coldd_Description,
            this.coldd_TableName,
            this.coldd_Parent_PK});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsCustomization.AllowRowSizing = true;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.RowAutoHeight = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // coldd_PK
            // 
            this.coldd_PK.Caption = "System DB ID";
            this.coldd_PK.FieldName = "dd_PK";
            this.coldd_PK.Name = "coldd_PK";
            this.coldd_PK.Width = 55;
            // 
            // coldd_us_PK_DeletedBy
            // 
            this.coldd_us_PK_DeletedBy.Caption = "Deleted By User System ID";
            this.coldd_us_PK_DeletedBy.FieldName = "dd_us_PK_DeletedBy";
            this.coldd_us_PK_DeletedBy.Name = "coldd_us_PK_DeletedBy";
            this.coldd_us_PK_DeletedBy.Width = 158;
            // 
            // coldd_us_PK_DeletedBy_Name
            // 
            this.coldd_us_PK_DeletedBy_Name.AppearanceCell.Options.UseTextOptions = true;
            this.coldd_us_PK_DeletedBy_Name.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.coldd_us_PK_DeletedBy_Name.Caption = "Deleted By";
            this.coldd_us_PK_DeletedBy_Name.FieldName = "dd_us_PK_DeletedBy_Name";
            this.coldd_us_PK_DeletedBy_Name.Name = "coldd_us_PK_DeletedBy_Name";
            this.coldd_us_PK_DeletedBy_Name.Visible = true;
            this.coldd_us_PK_DeletedBy_Name.VisibleIndex = 0;
            this.coldd_us_PK_DeletedBy_Name.Width = 106;
            // 
            // coldd_DeletedAt
            // 
            this.coldd_DeletedAt.AppearanceCell.Options.UseTextOptions = true;
            this.coldd_DeletedAt.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.coldd_DeletedAt.Caption = "Deleted Date";
            this.coldd_DeletedAt.DisplayFormat.FormatString = "g";
            this.coldd_DeletedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.coldd_DeletedAt.FieldName = "dd_DeletedAt";
            this.coldd_DeletedAt.Name = "coldd_DeletedAt";
            this.coldd_DeletedAt.Visible = true;
            this.coldd_DeletedAt.VisibleIndex = 1;
            this.coldd_DeletedAt.Width = 112;
            // 
            // coldd_us_PK_Owner
            // 
            this.coldd_us_PK_Owner.Caption = "Owner User System ID";
            this.coldd_us_PK_Owner.FieldName = "dd_us_PK_Owner";
            this.coldd_us_PK_Owner.Name = "coldd_us_PK_Owner";
            this.coldd_us_PK_Owner.Width = 53;
            // 
            // coldd_us_PK_Owner_Name
            // 
            this.coldd_us_PK_Owner_Name.Caption = "Owner User Name";
            this.coldd_us_PK_Owner_Name.FieldName = "dd_us_PK_Owner_Name";
            this.coldd_us_PK_Owner_Name.Name = "coldd_us_PK_Owner_Name";
            this.coldd_us_PK_Owner_Name.Width = 53;
            // 
            // coldd_Description
            // 
            this.coldd_Description.Caption = "Deleted Record";
            this.coldd_Description.ColumnEdit = this.repositoryItemMemoEditDescription;
            this.coldd_Description.FieldName = "dd_Description";
            this.coldd_Description.Name = "coldd_Description";
            this.coldd_Description.Visible = true;
            this.coldd_Description.VisibleIndex = 2;
            this.coldd_Description.Width = 410;
            // 
            // repositoryItemMemoEditDescription
            // 
            this.repositoryItemMemoEditDescription.Name = "repositoryItemMemoEditDescription";
            // 
            // coldd_TableName
            // 
            this.coldd_TableName.Caption = "Table Name";
            this.coldd_TableName.FieldName = "dd_TableName";
            this.coldd_TableName.Name = "coldd_TableName";
            this.coldd_TableName.Width = 43;
            // 
            // coldd_Parent_PK
            // 
            this.coldd_Parent_PK.Caption = "Parent System ID";
            this.coldd_Parent_PK.FieldName = "dd_Parent_PK";
            this.coldd_Parent_PK.Name = "coldd_Parent_PK";
            this.coldd_Parent_PK.Width = 95;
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
            this.bbtnPrintPreview.Id = 0;
            this.bbtnPrintPreview.Name = "bbtnPrintPreview";
            this.bbtnPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnPrintPreview.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnPrintPreview_ItemClick);
            // 
            // gridView2
            // 
            this.gridView2.GridControl = this.gridControl1;
            this.gridView2.Name = "gridView2";
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.dataDeletedViewBO1;
            this.businessBindingSource1.ParentForm = this;
            // 
            // dataDeletedViewBO1
            // 
            this.dataDeletedViewBO1.ParentContainer = this;
            this.dataDeletedViewBO1.SynchronizingObject = this;
            // 
            // DataDeletedHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(676, 378);
            this.Controls.Add(this.PanelControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.Name = "DataDeletedHistoryForm";
            this.PrimaryBusinessObject = this.dataDeletedViewBO1;
            this.Text = "Deleted Data History";
            this.Load += new System.EventHandler(this.DataDeletedHistoryForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEditDescription)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl PanelControl1;

        #endregion

        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreview;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private JAGManager.BusinessObjects.DataDeletedViewBO dataDeletedViewBO1;
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView2;
        private DevExpress.XtraGrid.Columns.GridColumn coldd_PK;
        private DevExpress.XtraGrid.Columns.GridColumn coldd_us_PK_DeletedBy;
        private DevExpress.XtraGrid.Columns.GridColumn coldd_us_PK_DeletedBy_Name;
        private DevExpress.XtraGrid.Columns.GridColumn coldd_DeletedAt;
        private DevExpress.XtraGrid.Columns.GridColumn coldd_us_PK_Owner;
        private DevExpress.XtraGrid.Columns.GridColumn coldd_us_PK_Owner_Name;
        private DevExpress.XtraGrid.Columns.GridColumn coldd_Description;
        private DevExpress.XtraGrid.Columns.GridColumn coldd_TableName;
        private DevExpress.XtraGrid.Columns.GridColumn coldd_Parent_PK;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEditDescription;

    }
}

