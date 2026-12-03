namespace JAGManager.Forms
{
    partial class DataAuditsHistoryForm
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
            this.colda_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colda_usbh_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colda_tej_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colda_ModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colda_FieldName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colda_FieldDescription = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colda_OldValue = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemMemoEditOldValue = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.colda_NewValue = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemMemoEditNewValue = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
            this.colda_us_pk_ModifiedBy = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colda_us_pk_ModifiedBy_Name = new DevExpress.XtraGrid.Columns.GridColumn();
            this.barManager1 = new DevExpress.XtraBars.BarManager(this.components);
            this.bar1 = new DevExpress.XtraBars.Bar();
            this.bbtnPrintPreview = new DevExpress.XtraBars.BarButtonItem();
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.bbtnPrintPreviewGrid = new DevExpress.XtraBars.BarButtonItem();
            this.dataAuditsViewBO1 = new JAGManager.BusinessObjects.DataAuditsViewBO(this.components);
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEditOldValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEditNewValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.gridControl1);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 24);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(842, 403);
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
            this.repositoryItemMemoEditOldValue,
            this.repositoryItemMemoEditNewValue});
            this.gridControl1.Size = new System.Drawing.Size(838, 399);
            this.gridControl1.TabIndex = 20;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colda_PK,
            this.colda_usbh_PK,
            this.colda_tej_PK,
            this.colda_ModifiedAt,
            this.colda_FieldName,
            this.colda_FieldDescription,
            this.colda_OldValue,
            this.colda_NewValue,
            this.colda_us_pk_ModifiedBy,
            this.colda_us_pk_ModifiedBy_Name});
            this.gridView1.CustomizationFormBounds = new System.Drawing.Rectangle(338, 408, 216, 199);
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridView1.OptionsSelection.MultiSelect = true;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.RowAutoHeight = true;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // colda_PK
            // 
            this.colda_PK.Caption = "ID";
            this.colda_PK.FieldName = "da_PK";
            this.colda_PK.Name = "colda_PK";
            // 
            // colda_usbh_PK
            // 
            this.colda_usbh_PK.Caption = "User Benefits Hours ID";
            this.colda_usbh_PK.FieldName = "da_usbh_PK";
            this.colda_usbh_PK.Name = "colda_usbh_PK";
            // 
            // colda_tej_PK
            // 
            this.colda_tej_PK.Caption = "Journal ID";
            this.colda_tej_PK.FieldName = "da_tej_PK";
            this.colda_tej_PK.Name = "colda_tej_PK";
            // 
            // colda_ModifiedAt
            // 
            this.colda_ModifiedAt.AppearanceCell.Options.UseTextOptions = true;
            this.colda_ModifiedAt.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.colda_ModifiedAt.Caption = "Modified At";
            this.colda_ModifiedAt.DisplayFormat.FormatString = "g";
            this.colda_ModifiedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colda_ModifiedAt.FieldName = "da_ModifiedAt";
            this.colda_ModifiedAt.Name = "colda_ModifiedAt";
            this.colda_ModifiedAt.Visible = true;
            this.colda_ModifiedAt.VisibleIndex = 4;
            this.colda_ModifiedAt.Width = 135;
            // 
            // colda_FieldName
            // 
            this.colda_FieldName.Caption = "Table Field Name";
            this.colda_FieldName.FieldName = "da_FieldName";
            this.colda_FieldName.Name = "colda_FieldName";
            // 
            // colda_FieldDescription
            // 
            this.colda_FieldDescription.AppearanceCell.Options.UseTextOptions = true;
            this.colda_FieldDescription.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.colda_FieldDescription.Caption = "Field";
            this.colda_FieldDescription.FieldName = "da_FieldDescription";
            this.colda_FieldDescription.Name = "colda_FieldDescription";
            this.colda_FieldDescription.Visible = true;
            this.colda_FieldDescription.VisibleIndex = 0;
            this.colda_FieldDescription.Width = 143;
            // 
            // colda_OldValue
            // 
            this.colda_OldValue.Caption = "Old Value";
            this.colda_OldValue.ColumnEdit = this.repositoryItemMemoEditOldValue;
            this.colda_OldValue.FieldName = "da_OldValue";
            this.colda_OldValue.Name = "colda_OldValue";
            this.colda_OldValue.Visible = true;
            this.colda_OldValue.VisibleIndex = 1;
            this.colda_OldValue.Width = 178;
            // 
            // repositoryItemMemoEditOldValue
            // 
            this.repositoryItemMemoEditOldValue.Name = "repositoryItemMemoEditOldValue";
            // 
            // colda_NewValue
            // 
            this.colda_NewValue.Caption = "New Value";
            this.colda_NewValue.ColumnEdit = this.repositoryItemMemoEditNewValue;
            this.colda_NewValue.FieldName = "da_NewValue";
            this.colda_NewValue.Name = "colda_NewValue";
            this.colda_NewValue.Visible = true;
            this.colda_NewValue.VisibleIndex = 2;
            this.colda_NewValue.Width = 205;
            // 
            // repositoryItemMemoEditNewValue
            // 
            this.repositoryItemMemoEditNewValue.Name = "repositoryItemMemoEditNewValue";
            // 
            // colda_us_pk_ModifiedBy
            // 
            this.colda_us_pk_ModifiedBy.Caption = "Modified By ID";
            this.colda_us_pk_ModifiedBy.FieldName = "da_us_pk_ModifiedBy";
            this.colda_us_pk_ModifiedBy.Name = "colda_us_pk_ModifiedBy";
            // 
            // colda_us_pk_ModifiedBy_Name
            // 
            this.colda_us_pk_ModifiedBy_Name.AppearanceCell.Options.UseTextOptions = true;
            this.colda_us_pk_ModifiedBy_Name.AppearanceCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
            this.colda_us_pk_ModifiedBy_Name.Caption = "Modified By";
            this.colda_us_pk_ModifiedBy_Name.FieldName = "da_us_pk_ModifiedBy_Name";
            this.colda_us_pk_ModifiedBy_Name.Name = "colda_us_pk_ModifiedBy_Name";
            this.colda_us_pk_ModifiedBy_Name.Visible = true;
            this.colda_us_pk_ModifiedBy_Name.VisibleIndex = 3;
            this.colda_us_pk_ModifiedBy_Name.Width = 121;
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
            this.bbtnPrintPreviewGrid,
            this.bbtnPrintPreview});
            this.barManager1.MaxItemId = 2;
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
            this.bar1.OptionsBar.DisableCustomization = true;
            this.bar1.OptionsBar.DrawDragBorder = false;
            this.bar1.OptionsBar.UseWholeRow = true;
            this.bar1.Text = "Tools";
            // 
            // bbtnPrintPreview
            // 
            this.bbtnPrintPreview.Caption = "Print Preview Grid";
            this.bbtnPrintPreview.Id = 1;
            this.bbtnPrintPreview.Name = "bbtnPrintPreview";
            this.bbtnPrintPreview.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnPrintPreview.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnPrintPreview_ItemClick);
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Size = new System.Drawing.Size(842, 24);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 427);
            this.barDockControlBottom.Size = new System.Drawing.Size(842, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 24);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 403);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(842, 24);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 403);
            // 
            // bbtnPrintPreviewGrid
            // 
            this.bbtnPrintPreviewGrid.Caption = "Print Preview Grid";
            this.bbtnPrintPreviewGrid.Id = 0;
            this.bbtnPrintPreviewGrid.Name = "bbtnPrintPreviewGrid";
            this.bbtnPrintPreviewGrid.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph;
            this.bbtnPrintPreviewGrid.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbtnPrintPreviewGrid_ItemClick);
            // 
            // dataAuditsViewBO1
            // 
            this.dataAuditsViewBO1.ParentContainer = this;
            this.dataAuditsViewBO1.SynchronizingObject = this;
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.dataAuditsViewBO1;
            this.businessBindingSource1.ParentForm = this;
            // 
            // DataAuditsHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(842, 427);
            this.Controls.Add(this.PanelControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.Name = "DataAuditsHistoryForm";
            this.PrimaryBusinessObject = this.dataAuditsViewBO1;
            this.Text = "Data Audits History";
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEditOldValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoEditNewValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barManager1)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl PanelControl1;

        #endregion
        private DevExpress.XtraBars.BarManager barManager1;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreviewGrid;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        //private CEIProject.Business.UserControls.uctlSearchCriteria uctlSearchCriteria1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.Columns.GridColumn colda_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colda_usbh_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colda_tej_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colda_ModifiedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colda_FieldName;
        private DevExpress.XtraGrid.Columns.GridColumn colda_FieldDescription;
        private DevExpress.XtraGrid.Columns.GridColumn colda_OldValue;
        private DevExpress.XtraGrid.Columns.GridColumn colda_NewValue;
        private JAGManager.BusinessObjects.DataAuditsViewBO dataAuditsViewBO1;
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private DevExpress.XtraGrid.Columns.GridColumn colda_us_pk_ModifiedBy;
        private DevExpress.XtraGrid.Columns.GridColumn colda_us_pk_ModifiedBy_Name;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEditOldValue;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit repositoryItemMemoEditNewValue;
        private DevExpress.XtraBars.Bar bar1;
        private DevExpress.XtraBars.BarButtonItem bbtnPrintPreview;

    }
}

