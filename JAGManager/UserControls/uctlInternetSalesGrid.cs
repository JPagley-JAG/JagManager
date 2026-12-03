using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using JAGManager.Classes;
using JAGManager.BusinessObjects;

namespace JAGManager.UserControls
{
    public partial class uctlInternetSalesGrid : MicroFour.StrataFrame.UI.Windows.Forms.UserControl
    {
        #region Constructors

        public uctlInternetSalesGrid()
        {
            InitializeComponent();
        }

        #endregion

        #region Event Args Class

        public class GridEventArgs : EventArgs
        {

            // Class Properties
            private int _PK;
            public int PK
            {
                get { return _PK; }
                //set { _SearchDBKey = value; }
            }

            // Class Constructor
            public GridEventArgs(int PK)
            {
                _PK = PK;
            }

        }

        #endregion

        #region Public Events

        //public delegate void EventHandler(object sender, EventArgs e);
        public delegate void GridEventHandler(object sender, GridEventArgs e);

        public event GridEventHandler Navigated;
        protected virtual void OnNavigated(GridEventArgs e)
        {
            if (Navigated != null)
            { Navigated(this, e); }
        }

        // No args Event Handler
        public event EventHandler GridColumnFilterChanged;
        protected virtual void OnGridColumnFilterChanged()
        {
            if (GridColumnFilterChanged != null)
            { GridColumnFilterChanged(this, new EventArgs()); }
        }

        #endregion

        #region Private Fields

        //string _ActiveFilterString = string.Empty;
        object _SelectedPKObj = -1;
        bool _IsGridControlConfigureForSelection;

        #endregion

        #region Methods

        public void Init()
        {
            ConfigureGridControl();

            // Initialize toolbar and set the visibility of the buttons
            //if (this.ShowAddEditButton | this.ShowPrintPreviewButton | this.ShowDateRangeButtons | this.ShowRefreshButton | this.ShowEmailButton | this.ShowImportSpiffsButton)
            //{
            //    this.bbtnAddEdit.Visibility = (this.ShowAddEditButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);
            //    this.bbtnRefresh.Visibility = (this.ShowRefreshButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);
            //    this.bbtnEmail.Visibility = (this.ShowEmailButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);
            //    this.bbtnPrintPreview.Visibility = (this.ShowPrintPreviewButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);
            //    this.bbtnImportSpiffs.Visibility = (this.ShowImportSpiffsButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);

            //    if (this.ShowDateRangeButtons)
            //    {
            //        //    this.bedtEndDate.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            //        //    this.bedtStartDate.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;

            //        //    // Change the filter pop up mode do work with the Date Range controls
            //        //    this.colprsl_ApprovedAt.OptionsFilter.FilterPopupMode = FilterPopupMode.List;
            //        //    this.colprsl_CreatedAt.OptionsFilter.FilterPopupMode = FilterPopupMode.List;
            //        //    this.colprsl_ModifiedAt.OptionsFilter.FilterPopupMode = FilterPopupMode.List;
            //    }
            //    else
            //    {
            //        //this.bedtEndDate.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            //        //this.bedtStartDate.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            //    }
            //}
            //else
            {
                //this.barTools.Visible = false;
                //this.barStatus.Visible = false;
            }
        }

        private void ConfigureGridControl()
        {
            // Selection settings - Configure grid control not to auto select the first row
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridView1.OptionsSelection.EnableAppearanceHideSelection = false;
            this.gridView1.OptionsSelection.MultiSelect = false;

            // Set Column Behavior settings
            //this.gridView1.OptionsBehavior.Editable = false;
            //DevExpressMethods.SetGridColumnsReadOnly(this.gridView1);
            List<string> loMemoExEditRepoList = new List<string>();
            //loMemoExEditRepoList.Add(ProjectsWarehousePostShowReportsViewBO.ProjectsShipListsViewBOFieldNames.prsl_EmailRecipients.ToString());
            //loMemoExEditRepoList.Add(ProjectsWarehousePostShowReportsViewBO.ProjectsShipListsViewBOFieldNames.prsl_Notes.ToString());
            //DevExpressMethods.SetGridColumnsReadOnlyPropertiesForMemoExEditRepository(this.gridView1, loMemoExEditRepoList);


            // Set visibility of status bar
            // this.gridView1.OptionsView.ShowFooter = this.ShowGridFooter;

            // Set the visibility of the job number column
            //this.colpwpsr_proj_PK.Visible = this.ShowJobNumberColumn;


            // Set the visibility of the grid's auto filter row
            // this.gridView1.OptionsView.ShowAutoFilterRow = this.ShowGridAutoFilterRow;

        }


        public void FillByUserLocationsPermissions(DateTime startDateValue, DateTime endDateValue)
        {
            // Fill the BO datatable and assigned it to the grid control
            this.internetSalesViewBO1.FillByUserLocationsPermissions(startDateValue, endDateValue);

            // Fill the Unbound data table with the records from the BO
            //this.internetSalesViewBO1.FillUnboundDataTable();
            //this.gridControl1.DataSource = this.internetSalesViewBO1.UnboundDataTable;

            this.gridView1.ClearSorting();

            this.gridView1.Columns[InternetSalesViewBO.InternetSalesViewBOFieldNames.is_CreatedAt.ToString()].SortOrder = DevExpress.Data.ColumnSortOrder.Descending;

            this.gridControl1.DataSource = this.internetSalesViewBO1.CurrentDataTable;

        }

        public void ResetRowFocus(int primaryPK)
        {

            // Reset the focus on the current row after updating the data source by FillGrid().
            // Note: The gridView1.OptionsSelection.MultiSelect must be equal to 'false' for this code
            //       to work right.

            DevExpress.XtraGrid.Columns.GridColumn loCol = this.gridView1.Columns.ColumnByFieldName(InternetSalesBO.InternetSalesBOFieldNames.is_PK.ToString());
            this.gridView1.FocusedRowHandle = gridView1.LocateByValue(0, loCol, primaryPK);

        }


        #endregion

        private void gridControl1_Click(object sender, EventArgs e)
        {
            if (!this._IsGridControlConfigureForSelection)
            {
                // Configure grid control for selection
                this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = true;
                this.gridView1.OptionsSelection.EnableAppearanceFocusedRow = true;
                this.gridView1.OptionsSelection.EnableAppearanceHideSelection = true;
                this.gridView1.OptionsSelection.MultiSelect = false;
                this._IsGridControlConfigureForSelection = true;
            }

            if (this.internetSalesViewBO1.Count > 0)
            {
                _SelectedPKObj = DevExpressMethods.GetGridFocusedRowColumnValue(this.gridView1, InternetSalesViewBO.InternetSalesViewBOFieldNames.is_PK.ToString());
                if (_SelectedPKObj != null)
                {
                    int loPK = (int)_SelectedPKObj;
                    GridEventArgs loArgs = new GridEventArgs(loPK);
                    this.OnNavigated(loArgs);
                }
            }
        }

        private void bbtnPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.gridView1.ShowPrintPreview();
        }

    }
}
