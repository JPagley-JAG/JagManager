using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraGrid.Views.Grid;
using JAGManager.BusinessObjects;
using JAGManager.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class SalesPeopleMaintenanceForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        #region Constructors

        public SalesPeopleMaintenanceForm()
        {
            InitializeComponent();
            this.Init();
        }

        #endregion

        #region Private Fields

        private bool _IsGridControlConfigureForSelection;
        
        #endregion

        #region Methods

        private void ClearDates()
        {
            this.dte_sp_InactiveDate.EditValue = null;
            this.dte_sp_CreatedAt.EditValue = null;
            this.dte_sp_ModifiedAt.EditValue = null;
        }

        private void DisableDates()
        {
            this.dte_sp_InactiveDate.Enabled = false;
        }

        private void DisplayDates()
        {
            // Determine if the BO is empty
            if (this.salesPeopleBO1.IsEmpty)
            {
                ClearDates();
            }
            else
            {
                DateTime loNullDate = new DateTime(1800, 1, 1, 0, 0, 0);

                // InactiveDate
                if (salesPeopleBO1.sp_InactiveDate == loNullDate)
                    this.dte_sp_InactiveDate.EditValue = null;
                else
                    this.dte_sp_InactiveDate.EditValue = salesPeopleBO1.sp_InactiveDate;
                
                // Created At date
                if (salesPeopleBO1.sp_CreatedAt == loNullDate)
                    this.dte_sp_CreatedAt.EditValue = null;
                else
                    this.dte_sp_CreatedAt.EditValue = salesPeopleBO1.sp_CreatedAt;
                
                // Modified At date
                if (salesPeopleBO1.sp_ModifiedAt == loNullDate)
                    this.dte_sp_ModifiedAt.EditValue = null;
                else
                    this.dte_sp_ModifiedAt.EditValue = salesPeopleBO1.sp_ModifiedAt;
            }
        }

        private void DisplayUnboundData()
        {
            this.DisplayDates();
        }

        private void EnableDates()
        {
            this.dte_sp_InactiveDate.Enabled = true;
        }

        private void SaveDates(bool isUndo)
        {

            DateTime loNullDate = new DateTime(1800, 1, 1);

            if (isUndo)
            {
                // Show date
                if (this.salesPeopleBO1.sp_InactiveDate == loNullDate)
                {
                    this.dte_sp_InactiveDate.EditValue = null;
                }
                else
                {
                    this.dte_sp_InactiveDate.EditValue = this.salesPeopleBO1.sp_InactiveDate;
                }

            }
            else
            {
                this.salesPeopleBO1.sp_InactiveDate = (this.dte_sp_InactiveDate.EditValue == null ? loNullDate : (DateTime)this.dte_sp_InactiveDate.EditValue);
            }
        }

        private void SaveUnboundData(bool isUndo)
        {
            SaveDates(isUndo);
        }

        private void SetUnboundControlsEnableState(bool isEnabled)
        {
            if (isEnabled)
            {
                EnableDates();
            }
            else
            {
                DisableDates();
            }
        }

        private void ConfigureGridControl()
        {
            // Selection settings - Configure grid control not to auto select the first row
            this.gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridView1.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridView1.OptionsSelection.EnableAppearanceHideSelection = false;
            this.gridView1.OptionsSelection.MultiSelect = false;


            // Set visibility of status bar
            //this.gridView1.OptionsView.ShowFooter = this.ShowGridFooter;

            // Set the visibility of the job number column
            //this.colpwpsr_proj_PK.Visible = this.ShowJobNumberColumn;


            // Set the visibility of the grid's auto filter row
            //this.gridView1.OptionsView.ShowAutoFilterRow = this.ShowGridAutoFilterRow;

        }

        public void ResetRowFocus()
        {

            // Reset the focus on the current row after updating the data source by FillGrid().
            // Note: The gridView1.OptionsSelection.MultiSelect must be equal to 'false' for this code
            //       to work right.

            DevExpress.XtraGrid.Columns.GridColumn loCol = this.gridView1.Columns.ColumnByFieldName(SalesPeopleBO.SalesPeopleBOFieldNames.sp_PK.ToString());
            this.gridView1.FocusedRowHandle = gridView1.LocateByValue(0, loCol, this.salesPeopleBO1.sp_PK);

        }

        #endregion

        #region Event Handlers

        private void SalesPeopleMaintenanceForm_Load(object sender, EventArgs e)
        {
            // Instantiate the Locations BO class
            using (LocationsBO loLocationBO = new LocationsBO())
            {
                // Attempt to fill the BO with records
                loLocationBO.FillByUserPermissions();

                // Setup the Carrier combo box to display the venues
                this.sp_loc_PK_ComboBox.DisplayMember = LocationsBO.LocationsBOFieldNames.loc_Description.ToString();
                this.sp_loc_PK_ComboBox.ValueMember = LocationsBO.LocationsBOFieldNames.loc_PK.ToString();
                this.sp_loc_PK_ComboBox.DataSource = loLocationBO.CurrentDataTable;
            }

            // Instantiate the SFS users BO class
            using (SFSUsersViewBO loUserBO = new SFSUsersViewBO())
            {
                // Attempt to fill the BO with records
                loUserBO.FillAll();

                // Setup the Carrier combo box to display the venues
                this.sp_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.sp_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.sp_us_PK_ComboBox.DataSource = loUserBO.CurrentDataTable;
            }

            if (MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.IsAdministrator)
            {
                this.lbl_sp_PK.Visible = true;
                this.lbl_SysAdminViewOnly.Visible = true;
                this.txt_sp_PK.Visible = true;
            }

            this.ConfigureGridControl();

            this.salesPeopleBO1.FillByUserLocationsPermissionsAndOrderByLastName();

            this.salesPeopleViewBO1.FillByUserLocationsPermissionsAndOrderByLastName();
            this.gridControl1.DataSource = this.salesPeopleViewBO1.CurrentDataTable;

        }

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

            if (this.salesPeopleViewBO1.Count > 0)
            {
                object loSelectedPK;
                loSelectedPK = DevExpressMethods.GetGridFocusedRowColumnValue(this.gridView1, SalesPeopleViewBO.SalesPeopleViewBOFieldNames.sp_PK.ToString());
                if (loSelectedPK != null)
                {
                    int loPK = (int)loSelectedPK;
                    // Attempt to fill the BO
                    this.salesPeopleBO1.FillByPrimaryKey(loSelectedPK);
                }
            }
        }

        private void salesPeopleBO1_AfterSave(MicroFour.StrataFrame.Data.AfterSaveUndoEventArgs e)
        {
            this.salesPeopleViewBO1.FillAll();
            this.gridControl1.DataSource = this.salesPeopleViewBO1.CurrentDataTable;

            // Set row focus after updating the grid's datasource
            this.ResetRowFocus();
        }

        private void salesPeopleBO1_EditingStateChanged(MicroFour.StrataFrame.Business.EditingStateChangedEventArgs e)
        {
            switch (e.EditingState)
            {
                case MicroFour.StrataFrame.Business.BusinessEditingState.Adding:
                    this.SetUnboundControlsEnableState(true);
                    this.DisplayUnboundData();
                    this.gridControl1.Enabled = false;
                    this.btnViewChanges.Enabled = false;
                    break;
                case MicroFour.StrataFrame.Business.BusinessEditingState.Editing:
                    this.SetUnboundControlsEnableState(true);
                    this.gridControl1.Enabled = false;
                    this.btnViewChanges.Enabled = false;
                    break;
                default:  //Idle state
                    this.SetUnboundControlsEnableState(false);
                    this.DisplayUnboundData();
                    this.gridControl1.Enabled = true;
                    this.btnViewChanges.Enabled = true;
                    break;
            }
        }

        private void bbtnGridPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.gridControl1.ShowPrintPreview();
        }

        private void bbtnGridGroupByLocation_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.colsp_loc_Description.Group();
            this.gridView1.ExpandAllGroups();
        }


        #endregion

      

        private void salesPeopleBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            
            using (SalesPeopleBO loBO = new SalesPeopleBO())
            {
                if (this.salesPeopleBO1.EditingState == MicroFour.StrataFrame.Business.BusinessEditingState.Adding)
                {
                    loBO.FillByEmployeeNumber(this.salesPeopleBO1.sp_EmployeeNumber);
                    if (loBO.Count > 0)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show("The employee number exists.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        e.Cancel = true;
                        return;
                    }
                }
                if (this.salesPeopleBO1.EditingState == MicroFour.StrataFrame.Business.BusinessEditingState.Editing)
                {
                    loBO.FillByEmployeeNumberAndNotEqualToPrimaryKeyValue(this.salesPeopleBO1.sp_EmployeeNumber, this.salesPeopleBO1.sp_PK);
                    if (loBO.Count > 0)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show("The employee number exists.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        e.Cancel = true;
                        return;
                    }
                }

            }


            // You must save any unbound data before calling SaveAudit and ExecuteSystemNotifications
            this.SaveUnboundData(false);

            // Determine if this is an existing record.
            if (this.salesPeopleBO1.sp_PK > 0)
            {
                this.salesPeopleBO1.SaveAudit(this.salesPeopleBO1.sp_PK);
            }
        }



        public void Init()
        {
            // Instantiate the user details view BO class
            using (SFSUsersViewBO loBO = new SFSUsersViewBO())
            {
                // Attempt to fill the BO
                loBO.FillAll();

                // Setup the Created By combo box to display all user names
                this.sp_CreatedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.sp_CreatedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.sp_CreatedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

                // Setup the Modified By combo box to display all user names
                this.sp_ModifiedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.sp_ModifiedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.sp_ModifiedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;
            }
        }

        private void btnViewChanges_Click(object sender, EventArgs e)
        {
            // Determine if the BO has records
            if (this.salesPeopleBO1.Count > 0)
            {
                // Instantiate and show the form
                using (DataAuditsHistoryForm loDlg = new DataAuditsHistoryForm(this.salesPeopleBO1.sp_PK, this.salesPeopleBO1.TableName))
                {
                    loDlg.ShowDialog();
                }
            }
        }

        private void gridView1_ShowFilterPopupListBox(object sender, DevExpress.XtraGrid.Views.Grid.FilterPopupListBoxEventArgs e)
        {
            if (e.Column.FieldName == SalesPeopleViewBO.SalesPeopleViewBOFieldNames.sp_InactiveDate.ToString())
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ShowFormDueDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ShowDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ShopDueDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ShipDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ClosedDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_BillingDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ModifiedAt.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_CreatedAt.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_DesignDueDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_GraphicsDueDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ShowEndDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ViewDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_EstimatedReturnDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_InteractiveMediaDueDate.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ClosedDateAssignedAt.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_ClosedStatusAssignedAt.ToString()
            //| e.Column.FieldName == ProjectsViewBO.ProjectsViewBOFieldNames.proj_InterimStatusAssignedAt.ToString())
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

        protected virtual string getFilterString(string columnName, GlobalEnums.GridViewColumnItemType itemType)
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
        protected virtual string getFilterDisplayText(string columnName, GlobalEnums.GridViewColumnItemType itemType)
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