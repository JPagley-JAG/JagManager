namespace JAGManager.Forms
{
    partial class SalesPeopleSearchDialog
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
            this.pnlBackground = new DevExpress.XtraEditors.PanelControl();
            this.btnCancel = new DevExpress.XtraEditors.SimpleButton();
            this.btnOK = new DevExpress.XtraEditors.SimpleButton();
            this.groupControl = new DevExpress.XtraEditors.GroupControl();
            this.gridControl = new DevExpress.XtraGrid.GridControl();
            this.businessBindingSource1 = new MicroFour.StrataFrame.Business.BusinessBindingSource(this.components);
            this.salesPeopleViewBO1 = new JAGManager.BusinessObjects.SalesPeopleViewBO(this.components);
            this.gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colsp_EmployeeNumber = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_loc_Description = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_EmailAddress = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_FirstName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_LastName = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_PK = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colsp_IsInactive_YesNo = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBackground)).BeginInit();
            this.pnlBackground.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.groupControl)).BeginInit();
            this.groupControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBackground
            // 
            this.pnlBackground.Controls.Add(this.btnCancel);
            this.pnlBackground.Controls.Add(this.btnOK);
            this.pnlBackground.Controls.Add(this.groupControl);
            this.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBackground.Location = new System.Drawing.Point(0, 0);
            this.pnlBackground.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pnlBackground.Name = "pnlBackground";
            this.pnlBackground.Size = new System.Drawing.Size(1150, 558);
            this.pnlBackground.TabIndex = 0;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Appearance.ForeColor = System.Drawing.Color.Red;
            this.btnCancel.Appearance.Options.UseForeColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(972, 505);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(112, 35);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Cancel";
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Location = new System.Drawing.Point(806, 505);
            this.btnOK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(112, 35);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "OK";
            // 
            // groupControl
            // 
            this.groupControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupControl.Controls.Add(this.gridControl);
            this.groupControl.Location = new System.Drawing.Point(9, 9);
            this.groupControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupControl.Name = "groupControl";
            this.groupControl.Size = new System.Drawing.Size(1134, 475);
            this.groupControl.TabIndex = 1;
            this.groupControl.Text = "Search by typing a description in the empty box at top of column. Select by doubl" +
    "e clicking on name or click on name and click [OK]. ";
            // 
            // gridControl
            // 
            this.gridControl.DataSource = this.businessBindingSource1;
            this.gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gridControl.Location = new System.Drawing.Point(2, 32);
            this.gridControl.MainView = this.gridView;
            this.gridControl.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gridControl.Name = "gridControl";
            this.gridControl.Size = new System.Drawing.Size(1130, 441);
            this.gridControl.TabIndex = 0;
            this.gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView});
            this.gridControl.DoubleClick += new System.EventHandler(this.gridControl_DoubleClick);
            // 
            // businessBindingSource1
            // 
            this.businessBindingSource1.BusinessObject = this.salesPeopleViewBO1;
            this.businessBindingSource1.ParentForm = this;
            // 
            // salesPeopleViewBO1
            // 
            this.salesPeopleViewBO1.ParentContainer = this;
            this.salesPeopleViewBO1.SynchronizingObject = this;
            this.salesPeopleViewBO1.Navigated += new MicroFour.StrataFrame.Business.BusinessLayer.NavigatedEventHandler(this.salesPeopleViewBO1_Navigated);
            // 
            // gridView
            // 
            this.gridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colsp_EmployeeNumber,
            this.colsp_loc_Description,
            this.colsp_EmailAddress,
            this.colsp_FirstName,
            this.colsp_LastName,
            this.colsp_PK,
            this.colsp_IsInactive_YesNo});
            this.gridView.GridControl = this.gridControl;
            this.gridView.Name = "gridView";
            this.gridView.OptionsBehavior.Editable = false;
            this.gridView.OptionsView.ColumnAutoWidth = false;
            this.gridView.OptionsView.ShowAutoFilterRow = true;
            this.gridView.OptionsView.ShowGroupPanel = false;
            // 
            // colsp_EmployeeNumber
            // 
            this.colsp_EmployeeNumber.Caption = "Emp #";
            this.colsp_EmployeeNumber.FieldName = "sp_EmployeeNumber";
            this.colsp_EmployeeNumber.Name = "colsp_EmployeeNumber";
            this.colsp_EmployeeNumber.Visible = true;
            this.colsp_EmployeeNumber.VisibleIndex = 2;
            this.colsp_EmployeeNumber.Width = 115;
            // 
            // colsp_loc_Description
            // 
            this.colsp_loc_Description.Caption = "Location";
            this.colsp_loc_Description.FieldName = "sp_loc_Description";
            this.colsp_loc_Description.Name = "colsp_loc_Description";
            this.colsp_loc_Description.Visible = true;
            this.colsp_loc_Description.VisibleIndex = 3;
            this.colsp_loc_Description.Width = 161;
            // 
            // colsp_EmailAddress
            // 
            this.colsp_EmailAddress.Caption = "Email Address";
            this.colsp_EmailAddress.FieldName = "sp_EmailAddress";
            this.colsp_EmailAddress.Name = "colsp_EmailAddress";
            this.colsp_EmailAddress.Visible = true;
            this.colsp_EmailAddress.VisibleIndex = 4;
            this.colsp_EmailAddress.Width = 189;
            // 
            // colsp_FirstName
            // 
            this.colsp_FirstName.Caption = "First Name";
            this.colsp_FirstName.FieldName = "sp_FirstName";
            this.colsp_FirstName.Name = "colsp_FirstName";
            this.colsp_FirstName.Visible = true;
            this.colsp_FirstName.VisibleIndex = 1;
            this.colsp_FirstName.Width = 141;
            // 
            // colsp_LastName
            // 
            this.colsp_LastName.Caption = "Last Name";
            this.colsp_LastName.FieldName = "sp_LastName";
            this.colsp_LastName.Name = "colsp_LastName";
            this.colsp_LastName.Visible = true;
            this.colsp_LastName.VisibleIndex = 0;
            this.colsp_LastName.Width = 148;
            // 
            // colsp_PK
            // 
            this.colsp_PK.Caption = "ID";
            this.colsp_PK.FieldName = "sp_PK";
            this.colsp_PK.Name = "colsp_PK";
            this.colsp_PK.Visible = true;
            this.colsp_PK.VisibleIndex = 6;
            this.colsp_PK.Width = 58;
            // 
            // colsp_IsInactive_YesNo
            // 
            this.colsp_IsInactive_YesNo.Caption = "Is Inactive";
            this.colsp_IsInactive_YesNo.FieldName = "sp_IsInactive_YesNo";
            this.colsp_IsInactive_YesNo.Name = "colsp_IsInactive_YesNo";
            this.colsp_IsInactive_YesNo.Visible = true;
            this.colsp_IsInactive_YesNo.VisibleIndex = 5;
            // 
            // SalesPeopleSearchDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 558);
            this.Controls.Add(this.pnlBackground);
            this.ErrorProviderBlinkStyle = System.Windows.Forms.ErrorBlinkStyle.BlinkIfDifferentError;
            this.ErrorProviderIconAlignment = System.Windows.Forms.ErrorIconAlignment.MiddleRight;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "SalesPeopleSearchDialog";
            this.PrimaryBusinessObject = this.salesPeopleViewBO1;
            this.Text = "Sales Person Search Dialog";
            ((System.ComponentModel.ISupportInitialize)(this.pnlBackground)).EndInit();
            this.pnlBackground.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.groupControl)).EndInit();
            this.groupControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView)).EndInit();
            this.ResumeLayout(false);

        }

        private DevExpress.XtraEditors.PanelControl pnlBackground;

        #endregion
        private DevExpress.XtraEditors.GroupControl groupControl;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
        private DevExpress.XtraEditors.SimpleButton btnOK;
        private MicroFour.StrataFrame.Business.BusinessBindingSource businessBindingSource1;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_EmployeeNumber;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_loc_Description;
        private BusinessObjects.SalesPeopleViewBO salesPeopleViewBO1;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_EmailAddress;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_FirstName;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_LastName;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_PK;
        private DevExpress.XtraGrid.Columns.GridColumn colsp_IsInactive_YesNo;

    }
}

