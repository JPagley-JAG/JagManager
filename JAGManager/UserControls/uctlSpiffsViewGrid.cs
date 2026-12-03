using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using JAGManager.Forms;
using JAGManager.BusinessObjects;
using JAGManager.Classes;
using JAGManager.Reports;
using System.Collections;
using DevExpress.XtraGrid.Views.Base;
using MicroFour.StrataFrame.Security;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Localization;

namespace JAGManager.UserControls
{
    public partial class uctlSpiffsViewGrid : MicroFour.StrataFrame.UI.Windows.Forms.UserControl
    {
        public uctlSpiffsViewGrid()
        {
            InitializeComponent();
 
        }

        #region Properties

        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the grid's group panel")]
        [DefaultValue(false)]
        public bool ShowGridGroupPanel { get; set; }

        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the Grid's Auto Filter Row")]
        [DefaultValue(false)]
        public bool ShowGridAutoFilterRow { get; set; }


        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the Date Ranges toolbar buttons")]
        [DefaultValue(false)]
        public bool ShowDateRangeButtons { get; set; }


        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the Print Preview toolbar button")]
        [DefaultValue(false)]
        public bool ShowPrintPreviewButton { get; set; }


        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the Grid's Footer")]
        [DefaultValue(false)]
        public bool ShowGridFooter { get; set; }

        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the Refresh toolbar button")]
        [DefaultValue(false)]
        public bool ShowRefreshButton { get; set; }

        [Description("Gets or sets the visibility of Grid Layouts Option")]
        [DefaultValue(false)]
        public bool ShowGridLayoutsOption { get; set; }

       
        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the Print Preview Cash Received Report button")]
        [DefaultValue(false)]
        public bool ShowCashReceivedReportButton { get; set; }

        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the Display Deleted Bonus Checks records button")]
        [DefaultValue(false)]
        public bool ShowDeletedBonusChecks { get; set; }

        #endregion



        #region Methods

        private void Fill_barEditItem_DefaultGridLayout()
        {
            repositoryItemComboBoxGridLayouts.Items.Clear();
            repositoryItemComboBoxGridLayouts.Items.Add(GlobalVariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION);
            barEditItemGridLayouts.EditValue = GlobalVariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION;
            repositoryItemComboBoxGridLayouts.ReadOnly = true;
        }


        private void Fill_barEditItem_UserGridLayouts()
        {
            if (!this.ShowGridLayoutsOption) return;

            repositoryItemComboBoxGridLayouts.Items.Clear();
            System.Collections.ArrayList loList = DevExpressMethods.GetGridLayoutList(SecurityBasics.CurrentUser.UserPK, GlobalEnums.FormGridID.uctlSpiffsViewGrid);
            foreach (string loItem in loList)
            {
                repositoryItemComboBoxGridLayouts.Items.Add(loItem);
            }
        }

        public void FillByUserPermissionsIsApproved()
        {
            //Classes.Queries.DisplayGridView(this.spiffsViewBO1.CurrentDataTable, "SpiffsView");
            this.spiffsViewBO1.FillByUserLocationsPermissionsIsApproved();
            this.gridControl1.DataSource = this.spiffsViewBO1.CurrentDataTable;

        }

        public void FillByUserLocationsPermissionsApprovedSpiffsNotImported()
        {
            this.spiffsViewBO1.FillByUserLocationsPermissionsApprovedSpiffsNotImported();
            this.gridControl1.DataSource = this.spiffsViewBO1.CurrentDataTable;
        }

        //public void FillByUserPermissionsIsNotApproved()
        //{
        //    this.spiffsViewBO1.FillByUserLocationsPermissionsIsNotApproved();
        //    this.gridControl1.DataSource = this.spiffsViewBO1.CurrentDataTable;
        //}

        public void Init()
        {
            this.InitGridControl();

            if (GlobalMethods.ValidatePermission("Bonus Check View All", false))
            {
                this.bbtnDeletedBonusChecks.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            }
            else
            {
                this.bbtnDeletedBonusChecks.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            }

            if (!this.ShowGridLayoutsOption)
            {
                this.barEditItemGridLayouts.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                this.bbtnSaveGridLayout.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            }

            if (!this.ShowCashReceivedReportButton)
                this.bbtnPrintPreviewCashReceivedReport.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;

            if (!this.ShowDeletedBonusChecks)
                this.bbtnDeletedBonusChecks.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;

            if (!this.ShowPrintPreviewButton)
                this.bbtnPrintPreviewGrid.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;


            if (!this.ShowRefreshButton)
                this.bbtnRefresh.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;

            this.Fill_barEditItem_UserGridLayouts();
            
            this.RestoreGridLayout();

            this.InitAdministatorSettings();
        }

        private void InitAdministatorSettings()
        {
            // Determine if user is NOT an administrator
            if (SecurityBasics.CurrentUser.IsAdministrator)
            {
                //bbtnLoadAllProjects.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                //bbtnLoadClosedProjects.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                //bbtnLoadOpenProjects.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                //bbtnLoadAllClosedProjects.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                //barStaticItemAdmin.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            }
        }

        private void InitGridControl()
        {
            // Selection settings - Configure grid control not to auto select the first row
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridView1.OptionsSelection.EnableAppearanceHideSelection = false;

            this.gridView1.OptionsSelection.MultiSelect = true;

            //this.gridView1.OptionsView.ShowGroupPanel = this.ShowGridGroupPanel;

        }

        private void RestoreGridLayout()
        {

            if (!this.ShowGridLayoutsOption) return;

            // Establish locals
            object loLayout = barEditItemGridLayouts.EditValue;

            //if (loLayout.Equals(VariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION))
            //{
            //    MessageBox.Show("Reset grid layout to default");
            //    gridView.PopulateColumns();
            //}
            //else
            //{

            // Determine if the user selected a layout
            if (loLayout == null)
            {
                // Load the default layout if no layout was selected
                DevExpressMethods.RestoreGridLayoutFromDB(this.gridView1,
                            MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK,
                            GlobalVariablesConstants.GRID_LAYOUT_DEFAULT_DESCRIPTION, GlobalEnums.FormGridID.uctlSpiffsViewGrid);
            }
            else
            {
                // Load the user's selected layout
                DevExpressMethods.RestoreGridLayoutFromDB(this.gridView1,
                            MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK,
                            (string)loLayout, GlobalEnums.FormGridID.uctlSpiffsViewGrid);
            }
            //}
        }

 

        private void SaveGridLayout()
        {
            if (this.barEditItemGridLayouts.EditValue == null || (string)this.barEditItemGridLayouts.EditValue == String.Empty)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Please type a new description in the box before saving.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                string loDescription = (string)this.barEditItemGridLayouts.EditValue;

                if (DevExpressMethods.SaveGridLayoutToDB(gridView1,
                        MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK,
                        loDescription, GlobalEnums.FormGridID.uctlSpiffsViewGrid))
                {
                    // If a new layout is added, refresh control and set control's value 
                    // to new layout description.
                    this.Fill_barEditItem_UserGridLayouts();
                    this.barEditItemGridLayouts.EditValue = loDescription;
                }
            }
        }


        #endregion


        private void bbtnDeletedBonusChecks_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Instantiate and show the form
            using (DataDeletedHistoryForm loDlg = new DataDeletedHistoryForm("Spiffs"))
            {
                loDlg.ShowDialog();
            }
        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            // Determine what column was clicked
            if (e.Column.FieldName == "spif_da_Count")
            {
                // Get selected record key from grid and show changes
                object loPK = this.gridView1.GetRowCellValue(this.gridView1.FocusedRowHandle, SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString());
                if (loPK != null)
                {
                    //MessageBox.Show(string.Format("Bonus Check ID = {0}", loPK.ToString()));
                    // Instantiate and show the form
                    using (DataAuditsHistoryForm dlg = new DataAuditsHistoryForm((int)loPK, "Spiffs"))
                    {
                        dlg.ShowDialog();
                    }
                }
            }
        }

        //private DataView GetFilteredData(ColumnView view)
        //{
        //    if (view == null) return null;
        //    if (view == null) return null;
        //    if (view.ActiveFilter == null || !view.ActiveFilterEnabled
        //        || view.ActiveFilter.Expression == "")
        //        return view.DataSource as DataView;

        //    //DataTable table = ((DataView)view.DataSource).Table;
        //    DataView filteredDataView = this.spiffsViewBO1.CurrentView; // new DataView(table);
        //    filteredDataView.RowFilter = DevExpress.Data.Filtering.CriteriaToWhereClauseHelper.GetDataSetWhere(view.ActiveFilterCriteria);
        //    return filteredDataView;
        //}

        private void bbtnPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                if (!GlobalMethods.ValidatePermission("Bonus Check Cash Report View", true)) return;

                // Raise event
                //this.OnPrintReportStart(this, new System.EventArgs());
                this.Cursor = Cursors.WaitCursor;

                System.Collections.ArrayList colValues = new System.Collections.ArrayList();

                ArrayList loSpiffPKList = DevExpressMethods.GetGridRowColumnValues(this.gridView1, SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString());

                using (SpiffsViewBO loBO = new SpiffsViewBO())
                {
                    loBO.FillByPrimaryKeyValuesList(loSpiffPKList);
                    if (loBO.IsEmpty)
                    {
                        MessageBox.Show("Unexpected Error: No records found.  Method: bbtnPrintPreview_ItemClick()");
                        return;
                    }

                    SpiffsCashReceivedReport loReport = new SpiffsCashReceivedReport();

                    // Set the report name
                    loReport.Name = "Bonus Checks Cash Received Report";

                    // Set the report record source
                    loReport.DataSource = loBO.CurrentDataTable;

                    //Classes.Queries.DisplayGridView(loBO.UnboundDataTable, "UnboundDataTable");

                    // Assign the report to the report viewer
                    DevExpress.XtraReports.UI.ReportPrintTool rptPrintTool = new DevExpress.XtraReports.UI.ReportPrintTool(loReport);

                    // Display or view the report
                    rptPrintTool.ShowPreviewDialog();
                }

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;

                // Raise event
                //this.OnPrintReportEnd(this, new System.EventArgs());
            } 
        }

        private void bbtnSaveGridLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.SaveGridLayout();
        }

        private void barEditItemGridLayouts_EditValueChanged(object sender, EventArgs e)
        {
            this.RestoreGridLayout();
        }

        private void bbtnPrintPreviewGrid_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                this.gridView1.ShowPrintPreview();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void bbtnRefresh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.FillByUserLocationsPermissionsApprovedSpiffsNotImported();
        }

        private void gridView1_ShowFilterPopupListBox(object sender, DevExpress.XtraGrid.Views.Grid.FilterPopupListBoxEventArgs e)
        {
            if (e.Column.FieldName == SpiffsViewBO.SpiffsViewBOFieldNames.spif_PayrollDate.ToString()
                | e.Column.FieldName == SpiffsViewBO.SpiffsViewBOFieldNames.spif_SaleDate.ToString()
                | e.Column.FieldName == SpiffsViewBO.SpiffsViewBOFieldNames.spif_ExpenseMonthDate.ToString())
            {
                int index = 0;
                //for (index = 0; index <= e.ComboBox.Items.Count - 1; index++)
                //{
                //    object item = e.ComboBox.Items[index];
                //    if (item is FilterItem)
                //    {
                //        object itemValue = item.;
                //        if ((!itemValue is FilterItem) & (!itemValue is ColumnFilterInfo))
                //            break; // TODO: might not be correct. Was : Exit For
                //    }
                //}
                ColumnFilterInfo fInfo = new ColumnFilterInfo(getFilterString(e.Column.FieldName, GlobalEnums.GridViewColumnItemType.itToday), getFilterDisplayText(e.Column.Caption, GlobalEnums.GridViewColumnItemType.itToday));
                e.ComboBox.Items.Insert(index, new FilterItem("TODAY", fInfo));

                fInfo = new ColumnFilterInfo(getFilterString(e.Column.FieldName, GlobalEnums.GridViewColumnItemType.itThisMonth), getFilterDisplayText(e.Column.Caption, GlobalEnums.GridViewColumnItemType.itThisMonth));
                e.ComboBox.Items.Insert(index + 1, new FilterItem("THIS MONTH", fInfo));

                fInfo = new ColumnFilterInfo(getFilterString(e.Column.FieldName, GlobalEnums.GridViewColumnItemType.itDateRange), getFilterDisplayText(e.Column.Caption, GlobalEnums.GridViewColumnItemType.itDateRange));
                e.ComboBox.Items.Insert(index + 2, new FilterItem("DATE RANGE", fInfo));

                //fInfo = new ColumnFilterInfo(getFilterString(e.Column.FieldName, Enums.GridViewColumnItemType.itPreviousWeekMonToSun), getFilterDisplayText(e.Column.Caption, Enums.GridViewColumnItemType.itPreviousWeekMonToSun));
                //e.ComboBox.Items.Insert(index + 3, new FilterItem("PREVIOUS WEEK (MON - SUN)", fInfo));
            }

            // Custom filter to handle (Blanks) pop up option
            string custom = GridLocalizer.Active.GetLocalizedString(GridStringId.PopupFilterBlanks);
            foreach (object item in e.ComboBox.Items)
            {
                if (!(item is FilterItem)) continue;
                if (((FilterItem)item).Text == custom)
                {
                    string filterText = "[" + e.Column.FieldName + "] " + "Is Null Or " + "[" + e.Column.FieldName + "] = ''";
                    ColumnFilterInfo filterInfo = new ColumnFilterInfo(ColumnFilterType.Custom, null, filterText, filterText);
                    FilterItem i = new FilterItem(((FilterItem)item).Text, filterInfo);
                    int index = e.ComboBox.Items.IndexOf(item);
                    e.ComboBox.Items.Remove(item);
                    e.ComboBox.Items.Insert(index, i);
                    break;
                }
            }

            // Custom filter to handle (NonBlanks) pop up option to eliminate empty strings as NonBlanks
            string customNonBlanks = GridLocalizer.Active.GetLocalizedString(GridStringId.PopupFilterNonBlanks);
            foreach (object item in e.ComboBox.Items)
            {
                if (!(item is FilterItem)) continue;
                if (((FilterItem)item).Text == customNonBlanks)
                {
                    string filterText = "[" + e.Column.FieldName + "] Is Not Null";
                    ColumnFilterInfo filterInfo = new ColumnFilterInfo(ColumnFilterType.Custom, null, filterText, filterText);
                    FilterItem i = new FilterItem(((FilterItem)item).Text, filterInfo);
                    int index = e.ComboBox.Items.IndexOf(item);
                    e.ComboBox.Items.Remove(item);
                    e.ComboBox.Items.Insert(index, i);
                    break;
                }
            }

        }

        protected virtual string getFilterString(string columnName, JAGManager.Classes.GlobalEnums.GridViewColumnItemType itemType)
        {
            try
            {
                string filter = "";
                DateTime date1, date2;
                string date1Str, date2Str;
                switch (itemType)
                {
                    case GlobalEnums.GridViewColumnItemType.itToday:
                        // The filter expression for the Today item.
                        date1 = DateTime.Today;
                        date2 = date1.AddDays(1);
                        date1Str = "#" + date1.ToString("g") + "#";
                        date2Str = "#" + date2.ToString("g") + "#";
                        filter = "([" + columnName + "] >= " + date1Str + " AND [" + columnName + "] < " + date2Str + ")";
                        break;
                    case GlobalEnums.GridViewColumnItemType.itThisMonth:
                        // The filter expression for the THIS MONTH item.
                        date1 = DateTime.Today.AddDays(1 - DateTime.Today.Day);
                        date2 = date1.AddMonths(1);
                        date1Str = "#" + date1.ToString("g") + "#";
                        date2Str = "#" + date2.ToString("g") + "#";
                        filter = "([" + columnName + "] >= " + date1Str + " AND [" + columnName + "] < " + date2Str + ")";
                        break;

                    //case Enums.GridViewColumnItemType.itPreviousWeekMonToSun:
                    //    // The filter expression for the Last Week (Mon-Sun)
                    //    date1 = Calendar.GetMondayOfPreviousWeekByMonToSunSpan(DateTime.Now);
                    //    date2 = Calendar.GetSundayOfPreviousWeekByMonToSunSpan(DateTime.Now);

                    //    // Add one day for filter to work correctly for filtering for SQL dates between Monday Midnight 
                    //    // to Sunday Midnight ( < Monday Morning 0:00:00 am )
                    //    date2 = date2.AddDays(1);

                    //    date1Str = "#" + date1.ToString("g") + "#";
                    //    date2Str = "#" + date2.ToString("g") + "#";
                    //    filter = "([" + columnName + "] >= " + date1Str + " AND [" + columnName + "] < " + date2Str + ")";
                    //    break;

                    case GlobalEnums.GridViewColumnItemType.itDateRange:
                        if (bedtEndDate.EditValue == null || bedtStartDate.EditValue == null)
                        {
                            filter = string.Empty;
                        }
                        else
                        {
                            date1 = (DateTime)bedtStartDate.EditValue;
                            date2 = (DateTime)bedtEndDate.EditValue;
                            if (date1 == date2)
                            {
                                date2 = date1.AddDays(1);
                                //MsgBox("Dates equal")
                                date1Str = "#" + date1.ToString("d") + "#"; // + " 00:00:00 AM" + "#";
                                date2Str = "#" + date2.ToString("d") + "#"; //" 11:59:00 PM" + "#";
                            }
                            else
                            {
                                date2 = date2.AddDays(1);
                                date1Str = "#" + date1.ToString("d") + "#";
                                date2Str = "#" + date2.ToString("d") + "#";
                            }
                            filter = "([" + columnName + "] >= " + date1Str + " AND [" + columnName + "] < " + date2Str + ")";
                        }
                        break;
                }
                return filter;
            }
            catch (Exception _ex)
            {
                throw new ApplicationException(_ex.Message);
            }

        }


        // Returns the filter display text for a custom filter item.
        protected virtual string getFilterDisplayText(string columnName, JAGManager.Classes.GlobalEnums.GridViewColumnItemType itemType)
        {
            string displayText = "";
            switch (itemType)
            {
                case GlobalEnums.GridViewColumnItemType.itToday:
                    displayText = columnName + " = TODAY";
                    break;

                //case Enums.GridViewColumnItemType.itPreviousWeekMonToSun:
                //    displayText = columnName + " = PREVIOUS WEEK (MON - SUN)";
                //    break;

                case GlobalEnums.GridViewColumnItemType.itThisMonth:
                    displayText = columnName + " = THIS MONTH";
                    break;
                case GlobalEnums.GridViewColumnItemType.itDateRange:
                    displayText = columnName + " = DATE RANGE";
                    break;
            }
            return displayText;
        }


    }
}
