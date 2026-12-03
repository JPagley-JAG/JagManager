namespace JAGManager.Forms
{

    public partial class InternertSalesLockedMonthDatesMaintenanceForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        //Form overrides dispose to clean up the component list.
        [System.Diagnostics.DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        //Required by the Windows Form Designer
        private System.ComponentModel.IContainer components = null;

        //NOTE: The following procedure is required by the Windows Form Designer
        //It can be modified using the Windows Form Designer.  
        //Do not modify it using the code editor.
        [System.Diagnostics.DebuggerStepThrough()]
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.MaintenanceFormBarManager1 = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.MaintenanceFormBarManager(this.components);
            this.barDockControlTop = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlBottom = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlLeft = new DevExpress.XtraBars.BarDockControl();
            this.barDockControlRight = new DevExpress.XtraBars.BarDockControl();
            this.PanelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.groupControl1 = new DevExpress.XtraEditors.GroupControl();
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.internetSalesLockedMonthDatesBO1 = new JAGManager.BusinessObjects.InternetSalesLockedMonthDatesBO(this.components);
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colislmd_IsLocked = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colislmd_MonthDate = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colislmd_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.panelControl3 = new DevExpress.XtraEditors.PanelControl();
            this.dte_islmd_CreatedAt = new DevExpress.XtraEditors.DateEdit();
            this.dte_islmd_ModifiedAt = new DevExpress.XtraEditors.DateEdit();
            this.islmd_CreatedBy_us_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.labelControl17 = new DevExpress.XtraEditors.LabelControl();
            this.islmd_ModifiedBy_us_PK_ComboBox = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit();
            this.labelControl14 = new DevExpress.XtraEditors.LabelControl();
            this.dte_islmd_MonthDate = new DevExpress.XtraEditors.DateEdit();
            this.islmd_IsLocked_CheckEdit = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit();
            this.lbl_SysAdminViewOnly = new DevExpress.XtraEditors.LabelControl();
            this.islmd_PK_Text = new MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit();
            this.lbl_lpd_PK = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.colislmd_CreatedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colislmd_CreatedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colislmd_ModifiedBy_us_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colislmd_ModifiedAt = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.MaintenanceFormBarManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).BeginInit();
            this.PanelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).BeginInit();
            this.groupControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).BeginInit();
            this.panelControl3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_CreatedAt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_CreatedAt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_ModifiedAt.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_ModifiedAt.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.islmd_CreatedBy_us_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.islmd_ModifiedBy_us_PK_ComboBox.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_MonthDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_MonthDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.islmd_IsLocked_CheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.islmd_PK_Text.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // MaintenanceFormBarManager1
            // 
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlTop);
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlBottom);
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlLeft);
            this.MaintenanceFormBarManager1.DockControls.Add(this.barDockControlRight);
            this.MaintenanceFormBarManager1.Form = this;
            this.MaintenanceFormBarManager1.IncludeDeleteButton = false;
            this.MaintenanceFormBarManager1.IncludeNavigationButtons = false;
            this.MaintenanceFormBarManager1.MaxItemId = 12;
            this.MaintenanceFormBarManager1.ParentContainer = this;
            // 
            // barDockControlTop
            // 
            this.barDockControlTop.CausesValidation = false;
            this.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.barDockControlTop.Location = new System.Drawing.Point(0, 0);
            this.barDockControlTop.Size = new System.Drawing.Size(427, 31);
            // 
            // barDockControlBottom
            // 
            this.barDockControlBottom.CausesValidation = false;
            this.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.barDockControlBottom.Location = new System.Drawing.Point(0, 512);
            this.barDockControlBottom.Size = new System.Drawing.Size(427, 0);
            // 
            // barDockControlLeft
            // 
            this.barDockControlLeft.CausesValidation = false;
            this.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.barDockControlLeft.Location = new System.Drawing.Point(0, 31);
            this.barDockControlLeft.Size = new System.Drawing.Size(0, 481);
            // 
            // barDockControlRight
            // 
            this.barDockControlRight.CausesValidation = false;
            this.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.barDockControlRight.Location = new System.Drawing.Point(427, 31);
            this.barDockControlRight.Size = new System.Drawing.Size(0, 481);
            // 
            // PanelControl1
            // 
            this.PanelControl1.Controls.Add(this.groupControl1);
            this.PanelControl1.Controls.Add(this.panelControl2);
            this.PanelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PanelControl1.Location = new System.Drawing.Point(0, 31);
            this.PanelControl1.Name = "PanelControl1";
            this.PanelControl1.Size = new System.Drawing.Size(427, 481);
            this.PanelControl1.TabIndex = 5;
            // 
            // groupControl1
            // 
            this.groupControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl1.Controls.Add(this.gridControl1);
            this.groupControl1.Location = new System.Drawing.Point(12, 60);
            this.groupControl1.Name = "groupControl1";
            this.groupControl1.Size = new System.Drawing.Size(410, 416);
            this.groupControl1.TabIndex = 16;
            this.groupControl1.Text = "Select a record in grid to view or edit";
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.businessBindingSource1;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(2, 20);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.MenuManager = this.MaintenanceFormBarManager1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(406, 394);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.internetSalesLockedMonthDatesBO1;
            this.businessBindingSource1.ParentForm = this;
            // 
            // internetSalesLockedMonthDatesBO1
            // 
            this.internetSalesLockedMonthDatesBO1.ParentContainer = this;
            this.internetSalesLockedMonthDatesBO1.SynchronizingObject = this;
            this.internetSalesLockedMonthDatesBO1.BeforeSave += new MicroFour.StrataFrame.Business.BusinessLayer.BeforeSaveEventHandler(this.internetSalesLockedMonthDatesBO1_BeforeSave);
            this.internetSalesLockedMonthDatesBO1.EditingStateChanged += new MicroFour.StrataFrame.Business.BusinessLayer.EditingStateChangedEventHandler(this.internetSalesLockedMonthDatesBO1_EditingStateChanged);
            this.internetSalesLockedMonthDatesBO1.Navigated += new MicroFour.StrataFrame.Business.BusinessLayer.NavigatedEventHandler(this.internetSalesLockedMonthDatesBO1_Navigated);
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colislmd_IsLocked,
            this.colislmd_MonthDate,
            this.colislmd_PK,
            this.colislmd_CreatedBy_us_PK,
            this.colislmd_CreatedAt,
            this.colislmd_ModifiedBy_us_PK,
            this.colislmd_ModifiedAt});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.ShowAutoFilterRow = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colislmd_MonthDate, DevExpress.Data.ColumnSortOrder.Descending)});
            // 
            // colislmd_IsLocked
            // 
            this.colislmd_IsLocked.Caption = "Is Locked";
            this.colislmd_IsLocked.FieldName = "islmd_IsLocked";
            this.colislmd_IsLocked.Name = "colislmd_IsLocked";
            this.colislmd_IsLocked.Visible = true;
            this.colislmd_IsLocked.VisibleIndex = 1;
            // 
            // colislmd_MonthDate
            // 
            this.colislmd_MonthDate.Caption = "Month";
            this.colislmd_MonthDate.DisplayFormat.FormatString = "y";
            this.colislmd_MonthDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colislmd_MonthDate.FieldName = "islmd_MonthDate";
            this.colislmd_MonthDate.Name = "colislmd_MonthDate";
            this.colislmd_MonthDate.Visible = true;
            this.colislmd_MonthDate.VisibleIndex = 0;
            this.colislmd_MonthDate.Width = 136;
            // 
            // colislmd_PK
            // 
            this.colislmd_PK.Caption = "ID";
            this.colislmd_PK.FieldName = "islmd_PK";
            this.colislmd_PK.Name = "colislmd_PK";
            this.colislmd_PK.Width = 57;
            // 
            // panelControl2
            // 
            this.panelControl2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelControl2.Controls.Add(this.panelControl3);
            this.panelControl2.Controls.Add(this.dte_islmd_MonthDate);
            this.panelControl2.Controls.Add(this.islmd_IsLocked_CheckEdit);
            this.panelControl2.Controls.Add(this.lbl_SysAdminViewOnly);
            this.panelControl2.Controls.Add(this.islmd_PK_Text);
            this.panelControl2.Controls.Add(this.lbl_lpd_PK);
            this.panelControl2.Controls.Add(this.labelControl2);
            this.panelControl2.Location = new System.Drawing.Point(12, 6);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(410, 48);
            this.panelControl2.TabIndex = 15;
            // 
            // panelControl3
            // 
            this.panelControl3.Controls.Add(this.dte_islmd_CreatedAt);
            this.panelControl3.Controls.Add(this.dte_islmd_ModifiedAt);
            this.panelControl3.Controls.Add(this.islmd_CreatedBy_us_PK_ComboBox);
            this.panelControl3.Controls.Add(this.labelControl17);
            this.panelControl3.Controls.Add(this.islmd_ModifiedBy_us_PK_ComboBox);
            this.panelControl3.Controls.Add(this.labelControl14);
            this.panelControl3.Location = new System.Drawing.Point(16, 35);
            this.panelControl3.Name = "panelControl3";
            this.panelControl3.Size = new System.Drawing.Size(258, 13);
            this.panelControl3.TabIndex = 136;
            this.panelControl3.Visible = false;
            // 
            // dte_islmd_CreatedAt
            // 
            this.dte_islmd_CreatedAt.EditValue = null;
            this.dte_islmd_CreatedAt.Enabled = false;
            this.dte_islmd_CreatedAt.Location = new System.Drawing.Point(195, 5);
            this.dte_islmd_CreatedAt.Name = "dte_islmd_CreatedAt";
            this.dte_islmd_CreatedAt.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.dte_islmd_CreatedAt.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.dte_islmd_CreatedAt.Properties.Appearance.Options.UseBackColor = true;
            this.dte_islmd_CreatedAt.Properties.Appearance.Options.UseForeColor = true;
            this.dte_islmd_CreatedAt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dte_islmd_CreatedAt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dte_islmd_CreatedAt.Properties.DisplayFormat.FormatString = "g";
            this.dte_islmd_CreatedAt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dte_islmd_CreatedAt.Properties.ReadOnly = true;
            this.dte_islmd_CreatedAt.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.DoubleClick;
            this.dte_islmd_CreatedAt.Size = new System.Drawing.Size(139, 20);
            this.dte_islmd_CreatedAt.TabIndex = 6;
            this.dte_islmd_CreatedAt.TabStop = false;
            // 
            // dte_islmd_ModifiedAt
            // 
            this.dte_islmd_ModifiedAt.EditValue = null;
            this.dte_islmd_ModifiedAt.Enabled = false;
            this.dte_islmd_ModifiedAt.Location = new System.Drawing.Point(195, 24);
            this.dte_islmd_ModifiedAt.Name = "dte_islmd_ModifiedAt";
            this.dte_islmd_ModifiedAt.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.dte_islmd_ModifiedAt.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.dte_islmd_ModifiedAt.Properties.Appearance.Options.UseBackColor = true;
            this.dte_islmd_ModifiedAt.Properties.Appearance.Options.UseForeColor = true;
            this.dte_islmd_ModifiedAt.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dte_islmd_ModifiedAt.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dte_islmd_ModifiedAt.Properties.DisplayFormat.FormatString = "g";
            this.dte_islmd_ModifiedAt.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.dte_islmd_ModifiedAt.Properties.ReadOnly = true;
            this.dte_islmd_ModifiedAt.Properties.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            this.dte_islmd_ModifiedAt.Size = new System.Drawing.Size(139, 20);
            this.dte_islmd_ModifiedAt.TabIndex = 10;
            this.dte_islmd_ModifiedAt.TabStop = false;
            // 
            // islmd_CreatedBy_us_PK_ComboBox
            // 
            this.islmd_CreatedBy_us_PK_ComboBox.BindingField = "islmd_CreatedBy_us_PK";
            this.islmd_CreatedBy_us_PK_ComboBox.BusinessObject = this.internetSalesLockedMonthDatesBO1;
            this.islmd_CreatedBy_us_PK_ComboBox.BusinessObjectEvaluated = true;
            this.islmd_CreatedBy_us_PK_ComboBox.Location = new System.Drawing.Point(69, 5);
            this.islmd_CreatedBy_us_PK_ComboBox.Name = "islmd_CreatedBy_us_PK_ComboBox";
            this.islmd_CreatedBy_us_PK_ComboBox.ParentContainer = this;
            this.islmd_CreatedBy_us_PK_ComboBox.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.islmd_CreatedBy_us_PK_ComboBox.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.islmd_CreatedBy_us_PK_ComboBox.Properties.Appearance.Options.UseBackColor = true;
            this.islmd_CreatedBy_us_PK_ComboBox.Properties.Appearance.Options.UseForeColor = true;
            this.islmd_CreatedBy_us_PK_ComboBox.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.islmd_CreatedBy_us_PK_ComboBox.Properties.ReadOnly = true;
            this.islmd_CreatedBy_us_PK_ComboBox.Size = new System.Drawing.Size(122, 20);
            this.islmd_CreatedBy_us_PK_ComboBox.TabIndex = 5;
            this.islmd_CreatedBy_us_PK_ComboBox.TabStop = false;
            // 
            // labelControl17
            // 
            this.labelControl17.Location = new System.Drawing.Point(9, 8);
            this.labelControl17.Name = "labelControl17";
            this.labelControl17.Size = new System.Drawing.Size(54, 13);
            this.labelControl17.TabIndex = 4;
            this.labelControl17.Text = "Created By";
            // 
            // islmd_ModifiedBy_us_PK_ComboBox
            // 
            this.islmd_ModifiedBy_us_PK_ComboBox.AllowHtmlTextInToolTip = DevExpress.Utils.DefaultBoolean.True;
            this.islmd_ModifiedBy_us_PK_ComboBox.BindingField = "islmd_ModifiedBy_us_PK";
            this.islmd_ModifiedBy_us_PK_ComboBox.BusinessObject = this.internetSalesLockedMonthDatesBO1;
            this.islmd_ModifiedBy_us_PK_ComboBox.BusinessObjectEvaluated = true;
            this.islmd_ModifiedBy_us_PK_ComboBox.Location = new System.Drawing.Point(69, 24);
            this.islmd_ModifiedBy_us_PK_ComboBox.Name = "islmd_ModifiedBy_us_PK_ComboBox";
            this.islmd_ModifiedBy_us_PK_ComboBox.ParentContainer = this;
            this.islmd_ModifiedBy_us_PK_ComboBox.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.islmd_ModifiedBy_us_PK_ComboBox.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.islmd_ModifiedBy_us_PK_ComboBox.Properties.Appearance.Options.UseBackColor = true;
            this.islmd_ModifiedBy_us_PK_ComboBox.Properties.Appearance.Options.UseForeColor = true;
            this.islmd_ModifiedBy_us_PK_ComboBox.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.islmd_ModifiedBy_us_PK_ComboBox.Properties.ReadOnly = true;
            this.islmd_ModifiedBy_us_PK_ComboBox.Size = new System.Drawing.Size(122, 20);
            this.islmd_ModifiedBy_us_PK_ComboBox.TabIndex = 9;
            this.islmd_ModifiedBy_us_PK_ComboBox.TabStop = false;
            // 
            // labelControl14
            // 
            this.labelControl14.Location = new System.Drawing.Point(8, 28);
            this.labelControl14.Name = "labelControl14";
            this.labelControl14.Size = new System.Drawing.Size(55, 13);
            this.labelControl14.TabIndex = 8;
            this.labelControl14.Text = "Modified By";
            // 
            // dte_islmd_MonthDate
            // 
            this.dte_islmd_MonthDate.AllowHtmlTextInToolTip = DevExpress.Utils.DefaultBoolean.True;
            this.dte_islmd_MonthDate.EditValue = null;
            this.dte_islmd_MonthDate.Enabled = false;
            this.dte_islmd_MonthDate.EnterMoveNextControl = true;
            this.dte_islmd_MonthDate.Location = new System.Drawing.Point(83, 10);
            this.dte_islmd_MonthDate.Name = "dte_islmd_MonthDate";
            this.dte_islmd_MonthDate.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.White;
            this.dte_islmd_MonthDate.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Black;
            this.dte_islmd_MonthDate.Properties.AppearanceDisabled.Options.UseBackColor = true;
            this.dte_islmd_MonthDate.Properties.AppearanceDisabled.Options.UseForeColor = true;
            this.dte_islmd_MonthDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dte_islmd_MonthDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dte_islmd_MonthDate.Size = new System.Drawing.Size(117, 20);
            this.dte_islmd_MonthDate.TabIndex = 134;
            this.dte_islmd_MonthDate.TabStop = false;
            // 
            // islmd_IsLocked_CheckEdit
            // 
            this.islmd_IsLocked_CheckEdit.BindingField = "islmd_IsLocked";
            this.islmd_IsLocked_CheckEdit.BusinessObject = this.internetSalesLockedMonthDatesBO1;
            this.islmd_IsLocked_CheckEdit.BusinessObjectEvaluated = true;
            this.islmd_IsLocked_CheckEdit.Location = new System.Drawing.Point(211, 10);
            this.islmd_IsLocked_CheckEdit.MenuManager = this.MaintenanceFormBarManager1;
            this.islmd_IsLocked_CheckEdit.Name = "islmd_IsLocked_CheckEdit";
            this.islmd_IsLocked_CheckEdit.ParentContainer = this;
            this.islmd_IsLocked_CheckEdit.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.islmd_IsLocked_CheckEdit.Properties.Appearance.Options.UseForeColor = true;
            this.islmd_IsLocked_CheckEdit.Properties.Caption = "Is Locked";
            this.islmd_IsLocked_CheckEdit.Size = new System.Drawing.Size(75, 19);
            this.islmd_IsLocked_CheckEdit.TabIndex = 133;
            // 
            // lbl_SysAdminViewOnly
            // 
            this.lbl_SysAdminViewOnly.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_SysAdminViewOnly.Location = new System.Drawing.Point(304, 31);
            this.lbl_SysAdminViewOnly.Name = "lbl_SysAdminViewOnly";
            this.lbl_SysAdminViewOnly.Size = new System.Drawing.Size(101, 13);
            this.lbl_SysAdminViewOnly.TabIndex = 130;
            this.lbl_SysAdminViewOnly.Text = "Sys Admin View Only";
            this.lbl_SysAdminViewOnly.Visible = false;
            // 
            // islmd_PK_Text
            // 
            this.islmd_PK_Text.BindingField = "islmd_PK";
            this.islmd_PK_Text.BusinessObject = this.internetSalesLockedMonthDatesBO1;
            this.islmd_PK_Text.BusinessObjectEvaluated = true;
            this.islmd_PK_Text.Location = new System.Drawing.Point(338, 10);
            this.islmd_PK_Text.Name = "islmd_PK_Text";
            this.islmd_PK_Text.Properties.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.islmd_PK_Text.Properties.Appearance.ForeColor = System.Drawing.Color.Black;
            this.islmd_PK_Text.Properties.Appearance.Options.UseBackColor = true;
            this.islmd_PK_Text.Properties.Appearance.Options.UseForeColor = true;
            this.islmd_PK_Text.Size = new System.Drawing.Size(43, 20);
            this.islmd_PK_Text.TabIndex = 128;
            this.islmd_PK_Text.TabStop = false;
            this.islmd_PK_Text.Visible = false;
            // 
            // lbl_lpd_PK
            // 
            this.lbl_lpd_PK.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_lpd_PK.Location = new System.Drawing.Point(321, 13);
            this.lbl_lpd_PK.Name = "lbl_lpd_PK";
            this.lbl_lpd_PK.Size = new System.Drawing.Size(12, 13);
            this.lbl_lpd_PK.TabIndex = 129;
            this.lbl_lpd_PK.Text = "ID";
            this.lbl_lpd_PK.Visible = false;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(33, 13);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(30, 13);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "Month";
            // 
            // colislmd_CreatedBy_us_PK
            // 
            this.colislmd_CreatedBy_us_PK.Caption = "Created By ID";
            this.colislmd_CreatedBy_us_PK.FieldName = "islmd_CreatedBy_us_PK";
            this.colislmd_CreatedBy_us_PK.Name = "colislmd_CreatedBy_us_PK";
            this.colislmd_CreatedBy_us_PK.Width = 105;
            // 
            // colislmd_CreatedAt
            // 
            this.colislmd_CreatedAt.Caption = "Created At";
            this.colislmd_CreatedAt.DisplayFormat.FormatString = "g";
            this.colislmd_CreatedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colislmd_CreatedAt.FieldName = "islmd_CreatedAt";
            this.colislmd_CreatedAt.Name = "colislmd_CreatedAt";
            this.colislmd_CreatedAt.Width = 121;
            // 
            // colislmd_ModifiedBy_us_PK
            // 
            this.colislmd_ModifiedBy_us_PK.Caption = "Modified By ID";
            this.colislmd_ModifiedBy_us_PK.FieldName = "islmd_ModifiedBy_us_PK";
            this.colislmd_ModifiedBy_us_PK.Name = "colislmd_ModifiedBy_us_PK";
            this.colislmd_ModifiedBy_us_PK.Width = 102;
            // 
            // colislmd_ModifiedAt
            // 
            this.colislmd_ModifiedAt.Caption = "Modified At";
            this.colislmd_ModifiedAt.DisplayFormat.FormatString = "g";
            this.colislmd_ModifiedAt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colislmd_ModifiedAt.FieldName = "islmd_ModifiedAt";
            this.colislmd_ModifiedAt.Name = "colislmd_ModifiedAt";
            this.colislmd_ModifiedAt.Width = 188;
            // 
            // InternertSalesLockedMonthDatesMaintenanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(427, 512);
            this.Controls.Add(this.PanelControl1);
            this.Controls.Add(this.barDockControlLeft);
            this.Controls.Add(this.barDockControlRight);
            this.Controls.Add(this.barDockControlBottom);
            this.Controls.Add(this.barDockControlTop);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.Name = "InternertSalesLockedMonthDatesMaintenanceForm";
            this.PrimaryBusinessObject = this.internetSalesLockedMonthDatesBO1;
            this.Text = "Locked Payroll Dates Maintenance Form";
            this.Load += new System.EventHandler(this.InternertSalesLockedMonthDatesMaintenanceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.MaintenanceFormBarManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PanelControl1)).EndInit();
            this.PanelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl1)).EndInit();
            this.groupControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl3)).EndInit();
            this.panelControl3.ResumeLayout(false);
            this.panelControl3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_CreatedAt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_CreatedAt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_ModifiedAt.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_ModifiedAt.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.islmd_CreatedBy_us_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.islmd_ModifiedBy_us_PK_ComboBox.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_MonthDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dte_islmd_MonthDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.islmd_IsLocked_CheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.islmd_PK_Text.Properties)).EndInit();
            this.ResumeLayout(false);

        }
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.MaintenanceFormBarManager MaintenanceFormBarManager1;
        private DevExpress.XtraBars.BarDockControl barDockControlTop;
        private DevExpress.XtraBars.BarDockControl barDockControlBottom;
        private DevExpress.XtraBars.BarDockControl barDockControlLeft;
        private DevExpress.XtraBars.BarDockControl barDockControlRight;
        private DevExpress.XtraEditors.PanelControl PanelControl1;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.CheckEdit islmd_IsLocked_CheckEdit;
        private DevExpress.XtraEditors.LabelControl lbl_SysAdminViewOnly;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.TextEdit islmd_PK_Text;
        private DevExpress.XtraEditors.LabelControl lbl_lpd_PK;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.GroupControl groupControl1;
        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private DevExpress.XtraEditors.DateEdit dte_islmd_MonthDate;
        private DevExpress.XtraEditors.PanelControl panelControl3;
        private DevExpress.XtraEditors.DateEdit dte_islmd_CreatedAt;
        private DevExpress.XtraEditors.DateEdit dte_islmd_ModifiedAt;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit islmd_CreatedBy_us_PK_ComboBox;
        private DevExpress.XtraEditors.LabelControl labelControl17;
        private MicroFour.StrataFrame.UI.Windows.Forms.DevEx.ComboBoxEdit islmd_ModifiedBy_us_PK_ComboBox;
        private DevExpress.XtraEditors.LabelControl labelControl14;
        private BusinessObjects.InternetSalesLockedMonthDatesBO internetSalesLockedMonthDatesBO1;
        private DevExpress.XtraGrid.Columns.GridColumn colislmd_IsLocked;
        private DevExpress.XtraGrid.Columns.GridColumn colislmd_MonthDate;
        private DevExpress.XtraGrid.Columns.GridColumn colislmd_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colislmd_CreatedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colislmd_CreatedAt;
        private DevExpress.XtraGrid.Columns.GridColumn colislmd_ModifiedBy_us_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colislmd_ModifiedAt;
    }
}
