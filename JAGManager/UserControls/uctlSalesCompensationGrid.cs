using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using JAGManager.BusinessObjects;
using JAGManager.Classes;
using DevExpress.XtraGrid.Columns;
using System.Collections;
using JAGManager.Reports;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Localization;

namespace JAGManager.UserControls
{
    public partial class uctlSalesCompensationGrid : MicroFour.StrataFrame.UI.Windows.Forms.UserControl
    {

        #region Constructors

        public uctlSalesCompensationGrid()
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

        // No args Event Handler
        public event EventHandler GridEditing;
        protected virtual void OnGridEditing()
        {
            if (GridEditing != null)
            { GridEditing(this, new EventArgs()); }
        }

        // No args Event Handler
        public event EventHandler GridSave;
        protected virtual void OnGridSave()
        {
            if (GridSave != null)
            { GridSave(this, new EventArgs()); }
        }


        public event EventHandler PrintReportStart;
        public event EventHandler PrintReportEnd;

        // Method to raise the PrintReportStart event
        protected virtual void OnPrintReportStart(Object sender, EventArgs e)
        {
            if (PrintReportStart != null)
            { PrintReportStart(this, e); }
        }

        // Method to raise the PrintReportEnd event
        protected virtual void OnPrintReportEnd(Object sender, EventArgs e)
        {
            if (PrintReportEnd != null)
            { PrintReportEnd(this, e); }
        }

        public event EventHandler ImportSpiffStart;
        public event EventHandler ImportSpiffEnd;
        public event EventHandler FillByDateRange;

        // Method to raise the PrintReportStart event
        protected virtual void OnImportSpiffStart(Object sender, EventArgs e)
        {
            if (ImportSpiffStart != null)
            { ImportSpiffStart(this, e); }
        }

        // Method to raise the PrintReportEnd event
        protected virtual void OnImportSpiffEnd(Object sender, EventArgs e)
        {
            if (ImportSpiffEnd != null)
            { ImportSpiffEnd(this, e); }
        }

        public event EventHandler EmailReportStart;
        public event EventHandler EmailReportEnd;

        // Method to raise the PrintReportStart event
        protected virtual void OnEmailReportStart(Object sender, EventArgs e)
        {
            if (EmailReportStart != null)
            { EmailReportStart(this, e); }
        }

        // Method to raise the PrintReportEnd event
        protected virtual void OnEmailReportEnd(Object sender, EventArgs e)
        {
            if (EmailReportEnd != null)
            { EmailReportEnd(this, e); }
        }

        // Method to raise the FillByDateRange event
        protected virtual void OnFillByDateRange(Object sender, EventArgs e)
        {
            if (FillByDateRange != null)
            { FillByDateRange(this, e); }
        }

        public event EventHandler AddRecordsStart;
        public event EventHandler AddRecordsEnd;

        // Method to raise the PrintReportStart event
        protected virtual void OnAddRecordsStart(Object sender, EventArgs e)
        {
            if (AddRecordsStart != null)
            { AddRecordsStart(this, e); }
        }

        // Method to raise the PrintReportEnd event
        protected virtual void OnAddRecordsEnd(Object sender, EventArgs e)
        {
            if (AddRecordsEnd != null)
            { AddRecordsEnd(this, e); }
        }


        #endregion

        #region Properties

        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the AddEdit toolbar button")]
        [DefaultValue(false)]
        public bool ShowAddEditButton { get; set; }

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


        //// Code Rush auto-implement version of property
        ////[Browsable(true)]
        //[Description("Gets or sets the visibility of the Warehouse Post Show Report Number column")]
        //[DefaultValue(false)]
        //public bool ShowWarehousePostShowReportNumberColumn { get; set; }

        //// Code Rush auto-implement version of property
        ////[Browsable(true)]
        //[Description("Gets or sets the visibility of the Job Customer Name column")]
        //[DefaultValue(false)]
        //public bool ShowJobCustomerNameColumn { get; set; }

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

        [Description("Gets or sets the enable double-click to display record")]
        [DefaultValue(false)]
        public bool EnableDoubleClickToDisplayRecord { get; set; }


        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the Email toolbar button")]
        [DefaultValue(false)]
        public bool ShowEmailButton { get; set; }

        // Code Rush auto-implement version of property
        //[Browsable(true)]
        [Description("Gets or sets the visibility of the Email toolbar button")]
        [DefaultValue(false)]
        public bool ShowImportSpiffsButton { get; set; }

        #endregion

        #region Private Fields

        //string _ActiveFilterString = string.Empty;
        object _SelectedPKObj = -1;
        bool _IsGridControlConfigureForSelection;

        bool _LockSorting;
        int _SortInfoCount;

        string _UserDisplayName; // this.GetUserDisplayName(MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);


        #endregion

        #region Methods

        public void AddRecordsByPayrollDate()
        {
            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to add new records for all sales people?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            if (this.bedtPayrollDate.EditValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Payroll date is blank!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }


            DateTime loPayrollDay = (DateTime)this.bedtPayrollDate.EditValue;
            if (loPayrollDay.DayOfWeek != DayOfWeek.Sunday)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("The payroll date is NOT a Sunday!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                using (SalesCompensationBO loSCBO = new SalesCompensationBO())
                {
                    using (SalesCompensationViewBO loSCViewBO = new SalesCompensationViewBO())
                    {
                        loSCViewBO.FillByPayrollDate(loPayrollDay);

                        // Raise event
                        this.OnAddRecordsStart(this, new System.EventArgs());

                        bool loIsAdded = false;

                        using (SalesPeopleViewBO loSalesPeopleViewBO = new SalesPeopleViewBO())
                        {
                            //loSalesPeopleViewBO.FillByActiveAndUserLocationsPermissionsAndOrderByLastName();
                            //MessageBox.Show("Unfiltered Count = " + loSalesPeopleViewBO.Count.ToString());

                            // Fill BO  without IsService and IsFinance sales people
                            loSalesPeopleViewBO.FillByActiveAndUserLocationsPermissionsWithoutIsServiceAndIsFinanceAndIsPartsAndIsBDCAndOrderByLastName();
                            //MessageBox.Show("Filtered Count = " + loSalesPeopleViewBO.Count.ToString());

                            //return;

                            if (loSalesPeopleViewBO.Count == 0)
                            {
                                DevExpress.XtraEditors.XtraMessageBox.Show("Permissions denied.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }

                            foreach (SalesPeopleViewBO loBOItem in loSalesPeopleViewBO.GetEnumerable())
                            {
                                if (loSCViewBO.Count > 0 && loSCViewBO.IsSalesPersonFound(loBOItem.sp_PK))
                                {
                                    //DevExpress.XtraEditors.XtraMessageBox.Show(string.Format("Sales person found - {0}", loBOItem.sp_DisplayName), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    //loCount += 1;
                                    continue;
                                }
                                else
                                {
                                    //if (loBOItem.sp_PK != 93) continue;

                                    loSCBO.NewRow();
                                    loSCBO.sc_sp_PK = loBOItem.sp_PK;
                                    loSCBO.sc_PayrollDate = loPayrollDay;
                                    loSCBO.sc_PayrollWagePerHour = loBOItem.sp_loc_MinimumHourlyWage;
                                    loSCBO.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = loBOItem.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                                    loSCBO.sc_PayrollSalaryAmount = loBOItem.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount;
                                    loSCBO.sc_PayrollSalaryToIncludeCommissionsAmount = loBOItem.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount;
                                    loSCBO.sc_Note = loBOItem.sp_SalesCompensationNote;

                                    if (loSCBO.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
                                    {
                                        loIsAdded = true;
                                        //loCount += 1;
                                    }
                                    else
                                    {
                                        DevExpress.XtraEditors.XtraMessageBox.Show("Failed to add record.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    }
                                }
                            }
                        }


                        if (!loIsAdded)
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show("There were no records added.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show("Records have been added. Please refresh grid to see new payroll records.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                // Raise event
                this.OnAddRecordsEnd(this, new System.EventArgs());

                this.Cursor = Cursors.Default;
            }
        }

        private string GetUserDisplayName(int userPK)
        {
            using (SFSUsersViewBO loBO = new SFSUsersViewBO())
            {
                loBO.FillByUserPK(userPK);
                if (loBO.Count == 1)
                {
                    return loBO.us_DisplayName;
                }
                else
                {
                    return "Unknown";
                }
            }
        }

        public void Init()
        {
            ConfigureGridControl();

            this._UserDisplayName = this.GetUserDisplayName(MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);

            // Initialize toolbar and set the visibility of the buttons
            if (this.ShowAddEditButton | this.ShowPrintPreviewButton | this.ShowDateRangeButtons | this.ShowRefreshButton | this.ShowEmailButton | this.ShowImportSpiffsButton)
            {
                // this.bbtnAddSalesCompensationRecords.Visibility = (this.ShowAddEditButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);
                this.bbtnRefresh.Visibility = (this.ShowRefreshButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);
                this.bbtnEmail.Visibility = (this.ShowEmailButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);
                this.bbtnPrintPreview.Visibility = (this.ShowPrintPreviewButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);
                this.bbtnImportSpiffs.Visibility = (this.ShowImportSpiffsButton ? DevExpress.XtraBars.BarItemVisibility.Always : DevExpress.XtraBars.BarItemVisibility.Never);

                if (this.ShowDateRangeButtons)
                {
                    //    this.bedtEndDate.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    //    this.bedtStartDate.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;

                    //    // Change the filter pop up mode do work with the Date Range controls
                    //    this.colprsl_ApprovedAt.OptionsFilter.FilterPopupMode = FilterPopupMode.List;
                    //    this.colprsl_CreatedAt.OptionsFilter.FilterPopupMode = FilterPopupMode.List;
                    //    this.colprsl_ModifiedAt.OptionsFilter.FilterPopupMode = FilterPopupMode.List;
                }
                else
                {
                    //this.bedtEndDate.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    //this.bedtStartDate.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                }
            }
            else
            {
                this.barTools.Visible = false;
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
            this.gridView1.OptionsView.ShowFooter = this.ShowGridFooter;

            // Set the visibility of the job number column
            //this.colpwpsr_proj_PK.Visible = this.ShowJobNumberColumn;


            // Set the visibility of the grid's auto filter row
            this.gridView1.OptionsView.ShowAutoFilterRow = this.ShowGridAutoFilterRow;

            
            //this.bedtStartDate.EditValue = CalendarMethods.GetMondayWithinThurToWedSpan(DateTime.Now.AddDays(-30));
            //this.bedtEndDate.EditValue = CalendarMethods.GetMondayWithinThurToWedSpan(DateTime.Now);
            this.bedtStartDate.EditValue = CalendarMethods.GetSundayDateWithinMonToTuesSpan(DateTime.Now.AddDays(-30));
            this.bedtEndDate.EditValue = CalendarMethods.GetSundayDateWithinMonToTuesSpan(DateTime.Now);

            this.FillByUserLocationsPermissionsAndPayrollDateRange();

        }

        //public void FillByAll()
        //{
        //    // Fill the BO datatable and assigned it to the grid control
        //    //this.salesCompensationViewBO1.FillAll();
        //    //this.gridControl1.DataSource = this.salesCompensationViewBO1.CurrentDataTable;
        //}

        //public void FillByUserLocationsPermissions()
        //{
        //    //// Fill the BO datatable and assigned it to the grid control
        //    //this.salesCompensationViewBO1.FillByUserLocationsPermissions();
        //    //this.gridControl1.DataSource = this.salesCompensationViewBO1.CurrentDataTable;
        //}

        //private void EmailDrawBalanceReport()
        //{
        //    if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to preview the Draw Balance report?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
        //    {
        //        return;
        //    }

        //    if (this.bedtPayrollDate.EditValue == null)
        //    {
        //        DevExpress.XtraEditors.XtraMessageBox.Show("Payroll date is blank!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
        //        return;
        //    }

        //    DateTime loMonday = (DateTime)this.bedtPayrollDate.EditValue;
        //    if (loMonday.DayOfWeek != DayOfWeek.Monday)
        //    {
        //        DevExpress.XtraEditors.XtraMessageBox.Show("The payroll date is NOT a Monday!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
        //        return;
        //    }


        //    try
        //    {
        //        // Raise event
        //        this.OnPrintReportStart(this, new System.EventArgs());

        //        Reports.SalesCompensationDetailsReportMethods.EmailDrawBalanceReportByPayrollDateAndLocation()


        //        this.Cursor = Cursors.WaitCursor;

        //        DrawBalanceReport loReport = new DrawBalanceReport();

        //        // Set the report name
        //        loReport.Name = "Draw Balance Report By Location";

        //        using (DrawBalanceReportViewBO loBO = new DrawBalanceReportViewBO())
        //        {

        //            // Fill the Unbound data table with the records from the BO
        //            loBO.FillByPayrollDateAndLocationID((DateTime)this.bedtPayrollDate.EditValue, 1);

        //            // Set the report record source
        //            loReport.DataSource = loBO.CurrentDataTable;

        //            //Classes.Queries.DisplayGridView(loBO.UnboundDataTable, "UnboundDataTable");

        //            // Assign the report to the report viewer
        //            DevExpress.XtraReports.UI.ReportPrintTool rptPrintTool = new DevExpress.XtraReports.UI.ReportPrintTool(loReport);

        //            // Display or view the report
        //            rptPrintTool.ShowPreviewDialog();
        //        }


        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //    finally
        //    {
        //        this.Cursor = Cursors.Default;

        //        // Raise event
        //        this.OnPrintReportEnd(this, new System.EventArgs());
        //    }
        //}


        public void FillByUserLocationsPermissionsAndPayrollDateRange()
        {
            if (this.bedtStartDate.EditValue == null || this.bedtEndDate.EditValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Invalid dates for Date Range!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            // Fill the BO datatable and assigned it to the grid control
            using (SalesCompensationViewBO loBO = new SalesCompensationViewBO())
            {
                loBO.FillByUserLocationsPermissionsAndPayrollDateRange((DateTime)this.bedtStartDate.EditValue, (DateTime)this.bedtEndDate.EditValue);
                this.gridControl1.DataSource = loBO.CurrentDataTable;
            }
            //this.salesCompensationViewBO1.FillByUserLocationsPermissionsAndPayrollDateRange((DateTime)this.bedtStartDate.EditValue, (DateTime)this.bedtEndDate.EditValue);
            //this.gridControl1.DataSource = this.salesCompensationViewBO1.CurrentDataTable;

            // Raise event
            this.OnFillByDateRange(this, new System.EventArgs());
        }

        public void ImportSpiffs()
        {
            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish import spiffs for the records in the grid?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                // Raise event
                this.OnImportSpiffStart(this, new System.EventArgs());

                bool loIsSpiffImported = false;

                //Dictionary<int, DateTime> loDictValues = new Dictionary<int, DateTime>();
                System.Collections.ArrayList loSCColValues = new System.Collections.ArrayList();

                //this.SendReportEmailsToLocationsEmailRecipients(loIsSendEmailsToSalesPeople, loIsSendEmailsToLocationRecipients);

                // Get sales compensation keys by location of sales people from grid
                loSCColValues = DevExpressMethods.GetGridRowColumnValues(this.gridView1, SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PK.ToString());

                if (loSCColValues.Count > 0)
                {
                    using (SpiffsBO loSpiffBO = new SpiffsBO())
                    {
                        using (SalesCompensationBO loSCBO = new SalesCompensationBO())
                        {

                            foreach (var loSCValue in loSCColValues)
                            {
                                //Console.WriteLine("Find SC {0} =======", loSCValue);
                                loSCBO.FillByPrimaryKey(loSCValue);

                                if (loSCBO.Count > 0)
                                {
                                    //Console.WriteLine("Found SC {0} {1} {2}", loBO.sc_PK, loBO.sc_sp_PK, loBO.sc_PayrollDate);

                                    //loSpiffBO.FillByIsApprovedAndSalesPersonPKAndPayrollDate(loSCBO.sc_sp_PK, loSCBO.sc_PayrollDate);

                                    // Add only records that are not marked month end.
                                    loSpiffBO.FillByIsApprovedAndSalesPersonPKAndPayrollDateAndIsNotEndOfMonth(loSCBO.sc_sp_PK, loSCBO.sc_PayrollDate);

                                    // Determine if there are records to import
                                    if (loSpiffBO.Count > 0)
                                    {
                                        using (SalesCompensationDetailsBO loBODetail = new SalesCompensationDetailsBO())
                                        {

                                            foreach (SpiffsBO loSpiffBOItem in loSpiffBO.GetEnumerable())
                                            {

                                                // Determine if spiff has been imported
                                                loBODetail.FillBySpiffPK(loSpiffBOItem.spif_PK);

                                                if (loBODetail.Count > 0)
                                                {
                                                    //Console.WriteLine(" ------ {0} - Spiff Already Imported.", loSpiffBOItem.spif_PK);
                                                    continue;
                                                }
                                                else
                                                {
                                                    loIsSpiffImported = true;
                                                    //Console.WriteLine(" {0} - Add Spiff.", loSpiffBOItem.spif_PK);
                                                    this.ImportSpiffs_Add(loSpiffBOItem.spif_PK, (int)loSCValue);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (!loIsSpiffImported)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("There were no spiffs to import.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    //this.gridViewDetails.RefreshData();
                    //this.bbtnImportSpiffs.Enabled = false;

                    DevExpress.XtraEditors.XtraMessageBox.Show("The spiffs have been imported.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                // Raise event
                this.OnImportSpiffEnd(this, new System.EventArgs());
            }
        }

        private void ImportSpiffs_Add(int spif_PK, int sc_PK)
        {
            using (SalesCompensationDetailsBO loDetailBO = new SalesCompensationDetailsBO())
            {
                using (SpiffsBO loSpiffBO = new SpiffsBO())
                {
                    loSpiffBO.FillByPrimaryKey(spif_PK);
                    if (loSpiffBO.Count > 0)
                    {
                        loDetailBO.NewRow();

                        if (loSpiffBO.spif_IsEndOfMonth)
                        {
                            //loDetailBO.scd_MonthEndSpiffAmount
                            loDetailBO.scd_MonthEndSpiffAmount = loSpiffBO.spif_Amount;
                            loDetailBO.scd_SpiffAmount = 0;
                        }
                        else
                        {
                            loDetailBO.scd_MonthEndSpiffAmount = 0;
                            loDetailBO.scd_SpiffAmount = loSpiffBO.spif_Amount;
                        }

                        loDetailBO.scd_IsSpiffAmountApplyToPayrollDraw = loSpiffBO.spif_IsApplyToPayrollDraw;
                        
                        loDetailBO.scd_ARAmount = loSpiffBO.spif_CashAmount;

                        loDetailBO.scd_AccountingPostedAt = new DateTime(1800, 1, 1);
                        loDetailBO.scd_Commission_ChristmasClubAmount = 0;
                        loDetailBO.scd_Commission_NewVehicleAmount = 0;
                        loDetailBO.scd_Commission_SalesAmount = 0;
                        loDetailBO.scd_Commission_SalesGrossAmount = 0;
                        loDetailBO.scd_Commission_UsedVehicleAmount = 0;

                        loDetailBO.scd_CustomerName = loSpiffBO.spif_CustomerName;
                        loDetailBO.scd_Note = loSpiffBO.spif_Note;
                        loDetailBO.scd_SaleDate = loSpiffBO.spif_SaleDate;
                        loDetailBO.scd_sc_PK = sc_PK;
                        loDetailBO.scd_spif_PK = spif_PK;
                        loDetailBO.scd_StockNumber = loSpiffBO.spif_StockNumber;
                        loDetailBO.scd_ModifiedAt = DateTime.Now;
                        loDetailBO.scd_ModifiedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
                        loDetailBO.scd_CreatedAt = DateTime.Now;
                        loDetailBO.scd_CreatedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
                        loDetailBO.scd_RowVersion = 0;

                        loDetailBO.Save();
                    }
                }
            }
        }

        private void PrintPreviewDrawBalanceReport()
        {
            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to preview the Draw Balance report?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            if (this.bedtPayrollDate.EditValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Payroll date is blank!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            DateTime loPayrollDay = (DateTime)this.bedtPayrollDate.EditValue;
            if (loPayrollDay.DayOfWeek != DayOfWeek.Sunday)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("The payroll date is NOT a Sunday!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

 
            try
            {
                this.Cursor = Cursors.WaitCursor;

                // Raise event
                this.OnPrintReportStart(this, new System.EventArgs());

                DrawBalanceReport loReport = new DrawBalanceReport();

                // Set the report name
                loReport.Name = "Draw Balance Report";

                using (DrawBalanceReportViewBO loBO = new DrawBalanceReportViewBO())
                {

                    // Fill the Unbound data table with the records from the BO
                    loBO.FillByPayrollDate((DateTime)this.bedtPayrollDate.EditValue);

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
                this.OnPrintReportEnd(this, new System.EventArgs());
            }         
        }

        private void SendReportEmailsToLocationsEmailRecipients(bool isSendEmailsToSalesPeople, bool isSendEmailsToLocationRecipients)
        {
            System.Collections.ArrayList loLocUniquePKs = new System.Collections.ArrayList();
            System.Collections.ArrayList loLocationSalesCompensationPKs = new System.Collections.ArrayList();

            // Get sales people's location primary keys from grid
            System.Collections.ArrayList loLocPKs = DevExpressMethods.GetGridRowColumnValues(this.gridView1, SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_sp_loc_PK.ToString());

            // Find unique location primary keys
            foreach (int loLocPK in loLocPKs)
            {
                if (!loLocUniquePKs.Contains(loLocPK))
                    loLocUniquePKs.Add(loLocPK);
            }


            using (Chilkat.MailMan loMailMan = new Chilkat.MailMan())
            {
                // Set the SMTP server.
                loMailMan.SmtpHost = GlobalVariablesConstants.SMTPHostAddress_SystemNotifications;    //textEditSMTPServerDLL.Text;
                loMailMan.SmtpPort = GlobalVariablesConstants.SMTPHostPortNumber_SystemNotifications; // 587;

                loMailMan.SmtpUsername = GlobalVariablesConstants.SMTPAccountName_SystemNotifications; //textEditSMTPAccountNameDLL.Text;
                loMailMan.SmtpPassword = ""; //GlobalVariablesConstants.SMTPAccountPassword_SystemNotifications; //textEditSMTPAccountPasswordDLL.Text;

                loMailMan.OAuth2AccessToken = GlobalVariablesConstants.SMTP_OAuth2AccessToken;

                //Console.WriteLine(string.Format("mailman AccountName {0}  Password {1}", textEditSMTPAccountNameDLL.Text, textEditSMTPAccountPasswordDLL.Text));

                loMailMan.StartTLS = true;


                foreach (int loLocUniquePK in loLocUniquePKs)
                {
                    loLocationSalesCompensationPKs.Clear();

                    // Get sales compensation keys by location of sales people from grid
                    loLocationSalesCompensationPKs = DevExpressMethods.GetGridRowColumnValuesByIntegerFieldValue(this.gridView1, SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PK.ToString(),
                        SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_sp_loc_PK.ToString(), loLocUniquePK);

                    if (loLocationSalesCompensationPKs.Count > 0)
                    {
                        //Reports.SalesCompensationDetailsReportMethods.EmailSalesCompensationDetailsReportByPrimaryKeyList(loLocationSalesCompensationPKs, loLocUniquePK, isSendEmailsToSalesPeople, isSendEmailsToLocationRecipients);
                        Reports.SalesCompensationDetailsReportMethods.EmailSalesCompensationDetailsReportBySingleLocationForSCPksListChilkatDLL(loMailMan, loLocationSalesCompensationPKs, loLocUniquePK, isSendEmailsToSalesPeople, isSendEmailsToLocationRecipients);
                    }
                }




                // Close connnection
                bool successCloseFromError = loMailMan.CloseSmtpConnection();

                if (successCloseFromError != true)
                {
                    Console.WriteLine("Connection to SMTP server not closed cleanly.");
                    // Prompt user to send notification
                    GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, loMailMan.LastErrorText), "SalesCompensationDetailsReportMethods.SendEmailChilkatDLL()");
                    DevExpress.XtraEditors.XtraMessageBox.Show("Connection to SMTP server not closed cleanly.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
 
            }


        }

        public void ResetRowFocus(int primaryPK)
        {

            // Reset the focus on the current row after updating the data source by FillGrid().
            // Note: The gridView1.OptionsSelection.MultiSelect must be equal to 'false' for this code
            //       to work right.

            DevExpress.XtraGrid.Columns.GridColumn loCol = this.gridView1.Columns.ColumnByFieldName(SalesCompensationBO.SalesCompensationBOFieldNames.sc_PK.ToString());
            this.gridView1.FocusedRowHandle = gridView1.LocateByValue(0, loCol, primaryPK);

        }

        #endregion

        #region Event Handlers

        private void bbtnEmail_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            bool loIsSendEmailsToSalesPeople = false;
            bool loIsSendEmailsToLocationRecipients = false;

            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to send emails to the sales people listed in the grid?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                loIsSendEmailsToSalesPeople = true;
            }

            if (loIsSendEmailsToSalesPeople)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to copy in the location's email recipients (Wash Out List)?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    loIsSendEmailsToLocationRecipients = true;
                }
            }
            else
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to send emails to Location's email recipients?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    loIsSendEmailsToLocationRecipients = true;
                }
            }

            if (!loIsSendEmailsToSalesPeople & !loIsSendEmailsToLocationRecipients)
                return;
            
            try
            {
                // Raise event
                this.OnEmailReportStart(this, new System.EventArgs());

                this.Cursor = Cursors.WaitCursor;

                //this.SendEmailsToSalesPersons();

                this.SendReportEmailsToLocationsEmailRecipients(loIsSendEmailsToSalesPeople, loIsSendEmailsToLocationRecipients);

                DevExpress.XtraEditors.XtraMessageBox.Show("The emails have been sent.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;

                // Raise event
                this.OnEmailReportEnd(this, new System.EventArgs());
               
            }                

        }

        private void bbtnImportSpiffs_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.ImportSpiffs();
        }

        private void bbtnPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            try
            {
                // Raise event
                this.OnPrintReportStart(this, new System.EventArgs());

                ArrayList loSalesCompensationPKList = DevExpressMethods.GetGridRowColumnValues(this.gridView1, SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PK.ToString());

                using (SalesCompensationDetailsReportViewBO loBO = new SalesCompensationDetailsReportViewBO())
                {
                    loBO.FillByPrimaryKeyValuesListAndOrderByLastName(loSalesCompensationPKList);
                    if (loBO.IsEmpty)
                    {
                        MessageBox.Show("Unexpected Error: No records found.  Method: bbtnPrintPreview_ItemClick()");
                        return;
                    }

                    this.Cursor = Cursors.WaitCursor;

                    SalesCompensationDetailsReport loReport = new SalesCompensationDetailsReport();

                    // Set the report name
                    loReport.Name = "Sales Compensation Report";

                    // Fill the Unbound data table with the records from the BO
                    loBO.FillUnboundDataTable();

                    // Set the report record source
                    loReport.DataSource = loBO.UnboundDataTable; // loBO.CurrentDataTable;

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
                this.OnPrintReportEnd(this, new System.EventArgs());
            } 
        }
          
 //       private void SendReportEmailsToSalesPersons()
 //       { 
 //           // Send to individual sales persons
 //           System.Collections.ArrayList loList = DevExpressMethods.GetGridRowColumnValues(this.gridView1, SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PK.ToString());
 //           foreach (int loItem in loList)
 //           {
 //              //Console.WriteLine(string.Format("sc_PK = {0}", loItem));

 //               Reports.SalesCompensationDetailsReportMethods.EmailSalesCompensationDetailsReportByPrimaryKey(loItem, true);
 //           }
 //
 //       }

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

            //if (this.salesCompensationViewBO1.Count > 0)
            if (gridView1.DataRowCount > 0)
            {
                _SelectedPKObj = DevExpressMethods.GetGridFocusedRowColumnValue(this.gridView1, SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PK.ToString());
                if (_SelectedPKObj != null)
                {
                    int loPK = (int)_SelectedPKObj;
                    GridEventArgs loArgs = new GridEventArgs(loPK);
                    this.OnNavigated(loArgs);
                }
            }

        }

        private void gridView1_EndSorting(object sender, EventArgs e)
        {
            if (!this._LockSorting && this._SortInfoCount != this.gridView1.SortInfo.Count)
            {
                this._LockSorting = true;
                GridColumnSortInfo[] sortInfos = new GridColumnSortInfo[this.gridView1.SortInfo.Count];
                for (int i = this.gridView1.SortInfo.Count - 1, j = 0; i >= 0; i--, j++)
                {
                    sortInfos[j] = this.gridView1.SortInfo[i];
                }
                this.gridView1.SortInfo.ClearAndAddRange(sortInfos);
                this._LockSorting = false;
                this._SortInfoCount = this.gridView1.SortInfo.Count;
            }

        }

        #endregion

 
        private void bbtnRefresh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        #region Grid Control Events and Methods

        private void gridView1_ShowFilterPopupListBox(object sender, DevExpress.XtraGrid.Views.Grid.FilterPopupListBoxEventArgs e)
        {
            if (e.Column.FieldName == SalesCompensationBO.SalesCompensationBOFieldNames.sc_CreatedAt.ToString()
                | e.Column.FieldName == SalesCompensationBO.SalesCompensationBOFieldNames.sc_ModifiedAt.ToString())
        //| e.Column.FieldName == "pidst_proj_ShowEndDate"
        //| e.Column.FieldName == "pidst_SuperivsorTravelInDate"
        //| e.Column.FieldName == "pidst_SupervisorTravelOutDate")
            {
                int index = 0;

                ColumnFilterInfo fInfo = new ColumnFilterInfo(getFilterString(e.Column.FieldName, GlobalEnums.GridViewColumnItemType.itToday), getFilterDisplayText(e.Column.Caption, GlobalEnums.GridViewColumnItemType.itToday));
                e.ComboBox.Items.Insert(index, new FilterItem("TODAY", fInfo));

                fInfo = new ColumnFilterInfo(getFilterString(e.Column.FieldName, GlobalEnums.GridViewColumnItemType.itThisMonth), getFilterDisplayText(e.Column.Caption, GlobalEnums.GridViewColumnItemType.itThisMonth));
                e.ComboBox.Items.Insert(index + 1, new FilterItem("THIS MONTH", fInfo));

                fInfo = new ColumnFilterInfo(getFilterString(e.Column.FieldName, GlobalEnums.GridViewColumnItemType.itDateRange), getFilterDisplayText(e.Column.Caption, GlobalEnums.GridViewColumnItemType.itDateRange));
                e.ComboBox.Items.Insert(index + 2, new FilterItem("DATE RANGE", fInfo));

                //fInfo = new ColumnFilterInfo(getFilterString(e.Column.FieldName, GlobalEnums.GridViewColumnItemType.itLast4Weeks), getFilterDisplayText(e.Column.Caption, GlobalEnums.GridViewColumnItemType.itLast4Weeks));
                //e.ComboBox.Items.Insert(index + 3, new FilterItem("LAST 4 WEEKS", fInfo));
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

        #endregion

        private void bbtnFillByDateRange_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.FillByUserLocationsPermissionsAndPayrollDateRange();
            this.SetFormControlsEditingState(false);
        }

        private void bbtnAddSalesCompensationRecords_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.AddRecordsByPayrollDate();
        }

        private void bbtnDrawBalanceReport_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            //MessageBox.Show(string.Format("Payroll Date = {0}", CalendarMethods.GetMonday((DateTime)this.bedtPayrollDate.EditValue))); 
            //aaCalendarMethods.GetMonday(DateTime.Now);
            this.PrintPreviewDrawBalanceReport();
        }

        private void bbtnEmailDrawBalanceReport_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            //MessageBox.Show(string.Format("Payroll Date = {0}", CalendarMethods.GetMonday((DateTime)this.bedtPayrollDate.EditValue))); 
            //aaCalendarMethods.GetMonday(DateTime.Now);
            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to email the Draw Balance report?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            if (this.bedtPayrollDate.EditValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Payroll date is blank!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            DateTime loPayrollDay = (DateTime)this.bedtPayrollDate.EditValue;
            if (loPayrollDay.DayOfWeek != DayOfWeek.Sunday)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("The payroll date is NOT a Sunday!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {
                // Raise event
                this.OnEmailReportStart(this, new System.EventArgs());

                this.Cursor = Cursors.WaitCursor;

                using (Chilkat.MailMan loMailMan = new Chilkat.MailMan())
                {
                    // Set the SMTP server.
                    loMailMan.SmtpHost = GlobalVariablesConstants.SMTPHostAddress_SystemNotifications;    //textEditSMTPServerDLL.Text;
                    loMailMan.SmtpPort = GlobalVariablesConstants.SMTPHostPortNumber_SystemNotifications; // 587;

                    loMailMan.SmtpUsername = GlobalVariablesConstants.SMTPAccountName_SystemNotifications; //textEditSMTPAccountNameDLL.Text;
                    loMailMan.SmtpPassword = ""; //GlobalVariablesConstants.SMTPAccountPassword_SystemNotifications; //textEditSMTPAccountPasswordDLL.Text;

                    loMailMan.OAuth2AccessToken = GlobalVariablesConstants.SMTP_OAuth2AccessToken;

                    //Console.WriteLine(string.Format("mailman AccountName {0}  Password {1}", textEditSMTPAccountNameDLL.Text, textEditSMTPAccountPasswordDLL.Text));

                    loMailMan.StartTLS = true;

                    //System.Collections.ArrayList loLocPKs = new System.Collections.ArrayList();

                    using (LocationsBO loLocBO = new LocationsBO())
                    {
                        loLocBO.FillByActive();
                        if (loLocBO.Count > 0)
                        {
                            foreach (LocationsBO loLocItemBO in loLocBO.GetEnumerable())
                            {
                                //if (loLocItemBO.loc_PK == 1 || loLocItemBO.loc_PK == 4)
                                //{
                                Reports.SalesCompensationDetailsReportMethods.EmailDrawBalanceReportByPayrollDateAndLocationChilkatDLL(loMailMan,(DateTime)this.bedtPayrollDate.EditValue, loLocItemBO.loc_PK, loLocItemBO.loc_Description);
                                //}
                            }
                        }
                    }


                    // Close connnection
                    bool successCloseFromError = loMailMan.CloseSmtpConnection();

                    if (successCloseFromError != true)
                    {
                        Console.WriteLine("Connection to SMTP server not closed cleanly.");
                        // Prompt user to send notification
                        GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, loMailMan.LastErrorText), "SalesCompensationDetailsReportMethods.SendEmailChilkatDLL()");
                        DevExpress.XtraEditors.XtraMessageBox.Show("Connection to SMTP server not closed cleanly.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                this.Cursor = Cursors.Default;
                DevExpress.XtraEditors.XtraMessageBox.Show("The emails have been sent.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;

                // Raise event
                this.OnEmailReportEnd(this, new System.EventArgs());
            }                



        }

        private void bbtnEmailReportsToUser_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (this.beiEmailReportsToUser.EditValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Email address is blank.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
 
            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to send an email for Sales Compensation reports of sales people listed in the grid?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            try
            {
                // Raise event
                this.OnEmailReportStart(this, new System.EventArgs());

                this.Cursor = Cursors.WaitCursor;

                //this.SendEmailsToSalesPersons();

                this.SendReportsToUserEmailAddress(this.beiEmailReportsToUser.EditValue.ToString());

                DevExpress.XtraEditors.XtraMessageBox.Show("The email has been sent.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;

                // Raise event
                this.OnEmailReportEnd(this, new System.EventArgs());

            }                
        }

        private void SendReportsToUserEmailAddress(string userEmailAddress)
        {
            // Get sales people's location primary keys from grid
            System.Collections.ArrayList loSCPKs = DevExpressMethods.GetGridRowColumnValues(this.gridView1, SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PK.ToString());

            //Reports.SalesCompensationDetailsReportMethods.EmailSalesCompensationDetailsReportToEmailAddressByPrimaryKeyList(userEmailAddress, loSCPKs);

            //bool loIsSendEmailsToSalesPeople = true;
            //bool loIsSendEmailsToLocationRecipients = false;
            
            //Reports.SalesCompensationDetailsReportMethods.EmailSalesCompensationDetailsReportByPrimaryKeyListChilkatDLL(loSCPKs, 0, loIsSendEmailsToSalesPeople, loIsSendEmailsToLocationRecipients);


            // Find unique location primary keys
            //foreach (int loLocPK in loLocPKs)
            //{
            //    if (!loLocUniquePKs.Contains(loLocPK))
            //        loLocUniquePKs.Add(loLocPK);
            //}

        }

        private void bbtnEditGrid_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (gridView1.DataRowCount > 0)
            {
                this.SetFormControlsEditingState(true);

                // Raise event
                this.OnGridEditing();
                
            }
        }

        private void SetFormControlsEditingState(bool isEdit)
        {

            // Determine if BO has no records
            if (gridView1.DataRowCount > 0)
            {
                this.bbtnEditGrid.Enabled = !isEdit;
                this.bbtnEmail.Enabled = !isEdit;
                this.bbtnRefresh.Enabled = !isEdit;
                this.bbtnFillByDateRange.Enabled = !isEdit;
                this.bbtnPrintPreview.Enabled = !isEdit;
                this.bbtnImportSpiffs.Enabled = !isEdit;
                this.bbtnAddSalesCompensationRecords.Enabled = !isEdit;
                this.bbtnDrawBalanceReport.Enabled = !isEdit;
                this.bbtnEmailDrawBalanceReport.Enabled = !isEdit;
                this.bbtnEmailReportsToUser.Enabled = !isEdit;
           }
           else
           {
                this.bbtnEditGrid.Enabled = false;
           }

            //this.bbtnNew.Enabled = !isEdit;
            this.bbtnSaveGrid.Enabled = isEdit;
            this.bbtnUndoGrid.Enabled = isEdit;

            this.gridView1.OptionsBehavior.Editable = isEdit;
            this.gridView1.OptionsBehavior.ReadOnly = !isEdit;

            //this.colspif_IsApproved.OptionsColumn.AllowFocus = isEdit;
            //this.colspif_Note.OptionsColumn.AllowFocus = isEdit;
            //this.colspif_Amount.OptionsColumn.AllowFocus = isEdit;
        }

        private void SaveRecord()
        {

            try
            {
                this.Cursor = Cursors.WaitCursor;

                //this.gridView.CloseEditor();
                System.Collections.ArrayList loSalesCompensationList = this.GetSalesCompensationList();
                //string loRecord;

                using (SalesCompensationBO loBO = new SalesCompensationBO())
                {
                    foreach (Classes.SalesCompensationItem loSalesCompensationItem in loSalesCompensationList)
                    {
                        //_UsersTable.Rows.Add(new object[] { loGroupItem.PK, loGroupItem.Description, loGroupItem.IsDepartment, loGroupItem.IsGroup, 0 });

                        loBO.FillByPrimaryKey((int)loSalesCompensationItem.PK);

                        if (loBO.Count == 1)
                        {
                            //loRecord = string.Format("PK = {0}  PayrollHours = {1}", loSalesCompensationItem.PK, loSalesCompensationItem.PayrollHours);
                            //MessageBox.Show(loRecord);
                            loBO.Edit();

                            //loBO.sc_PayrollHours = (float)loSalesCompensationItem.PayrollHours;

                            if (loSalesCompensationItem.PayrollHours == DBNull.Value)
                            {
                                loSalesCompensationItem.PayrollHours = 0;
                            }
                            else
                            {
                                loBO.sc_PayrollHours = (float)loSalesCompensationItem.PayrollHours;
                            }
 
                            loBO.sc_ModifiedAt = DateTime.Now;
                            loBO.sc_ModifiedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;

                            //loBO.Save();

                            if (loBO.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
                            {

                                //Console.WriteLine(string.Format("PK = {0} Before Update DrawBalance = {1}  uctlSalesCompensationGrid.SaveRecord()", loBO.sc_PK, loBO.sc_PayrollDrawBalanceAdjustmentAmount));

                                // Call this method before refilling the salesCompensationsBO.
                                this.UpdatePayrollDrawBalanceAdjustmentAmount(loBO);
                            }

                        }
                    }

                }

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                this.Cursor = Cursors.Default;

                this.SetFormControlsEditingState(false);
                
                // Raise event
                this.OnGridSave();
            }

        }


        private void UpdatePayrollDrawBalanceAdjustmentAmount(SalesCompensationBO salesCompBO)
        {
            // Force the BO to update the custom fields
            if (salesCompBO.IsEmpty)
                return;

            //this.salesCompensationBO1.FillByPrimaryKey(salesCompBO.sc_PK);
            //sc_PayrollDrawBalanceAdjustmentAmount

            salesCompBO.Edit();
            salesCompBO.sc_PayrollDrawBalanceAdjustmentAmount = salesCompBO.GetPayrollDrawBalanceAdjustment(); //this.GetPayrollDrawBalanceAdjustment(salesCompBO);
            salesCompBO.Save();

            //Console.WriteLine(string.Format("PK = {0}  After Update DrawBalance = {1}  uctlSalesCompensationGrid.UpdatePayrollDrawBalanceAdjustmentAmount()", salesCompBO.sc_PK, salesCompBO.sc_PayrollDrawBalanceAdjustmentAmount));

            return;
          
        }


        private decimal GetPayrollDrawBalanceAdjustment(SalesCompensationBO salesCompBO)
        {

            //Console.WriteLine(string.Format("PK = {0}  Before DrawBalance = {1}  uctlSalesCompensationGrid.GetPayrollDrawBalanceAdjustment()", salesCompBO.sc_PK, salesCompBO.sc_PayrollDrawBalanceAdjustmentAmount));


            //Console.WriteLine(string.Format("Payroll Total: {0}", this.salesCompensationBO1.sc_CustomField_PayrollHourlyWageTotal));
            //Console.WriteLine(string.Format("Commission Total: {0}", this.salesCompensationBO1.sc_CustomField_DetailsCommissionsTotal));
            //Console.WriteLine(string.Format("Commission Christmas Club Total: {0}", this.salesCompensationBO1.sc_CustomField_DetailsCommissionsChristmasClubTotal));
            //Console.WriteLine(string.Format("Draw Balance: {0}", this.salesCompensationBO1.sc_CustomField_SalesPersonDrawBalanceAdjustmentAmountSum));

            if (salesCompBO.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount)
                return 0;

            if (salesCompBO.sc_PayrollTrainingSalaryAmount > 0)
                return 0;

            if (salesCompBO.sc_PayrollSalaryAmount > 0)
                return 0;

            if (salesCompBO.sc_PayrollSalaryToIncludeCommissionsAmount > 0)
                return 0;


            //if (this.salesCompensationBO1.sc_DrawBalanceAdjustmentAmount != 0)
            //{
            //    if ((this.salesCompensationBO1.sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum + this.salesCompensationBO1.sc_DrawBalanceAdjustmentAmount) < 1)
            //        return 0;
            //}

            SalesCompensationCalculator loCalc = new SalesCompensationCalculator();

            loCalc.Compute(salesCompBO.sc_CustomField_PayrollHourlyWageTotal,
                salesCompBO.sc_CustomField_Details_CommissionsTotal,
                salesCompBO.sc_CustomField_Details_CommissionsChristmasClubSum,
                salesCompBO.sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum);

            return Convert.ToDecimal(loCalc.PayrollDrawBalanceAdjustment);

        }

        private System.Collections.ArrayList GetSalesCompensationList()
        {

            // Close editor and save changes to grid records
            this.gridView1.CloseEditor();

            // Establish locals
            System.Data.DataRow loDR;
            //int loRecordCounter = 0;
            //object loColIsApproved;
            //string loRecord;
            System.Collections.ArrayList colValues = new System.Collections.ArrayList();

            for (int i = 0; i <= gridView1.DataRowCount - 1; i++)
            {
                // Get data row
                loDR = gridView1.GetDataRow(i);

                //loRecord = string.Format("PK = {0}", loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString()]);
                //MessageBox.Show(loRecord);

                // Get export check box value
                //loColIsApproved = loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_IsApproved.ToString()];

                // Determine if fields value is check marked
                //if ((bool)loColIsApproved == true)
                //{
                    // Increment counter
                    //loRecordCounter += 1;
                colValues.Add(new Classes.SalesCompensationItem(loDR[SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PK.ToString()],
                                                        loDR[SalesCompensationViewBO.SalesCompensationViewBOFieldNames.sc_PayrollHours.ToString()]));

                    //loRecord = string.Format("PK = {0}   Payroll Date {1}", loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString()], loDR[SpiffsViewBO.SpiffsViewBOFieldNames.spif_PayrollDate.ToString()]);
                    // MessageBox.Show(loRecord);


                //}
            }

            return colValues;

        }

        private void bbtnSaveGrid_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.SaveRecord();
        }

        private void salesCompensationViewBO1_EditingStateChanged(MicroFour.StrataFrame.Business.EditingStateChangedEventArgs e)
        {
            switch (e.EditingState)
            {
                case MicroFour.StrataFrame.Business.BusinessEditingState.Adding:
                    //MessageBox.Show("Grid.BusinessEditingState.Adding");
                    break;
                case MicroFour.StrataFrame.Business.BusinessEditingState.Editing:
                    //MessageBox.Show("Grid.BusinessEditingState.Editing");
                    break;
                default:  //Idle state
                    //MessageBox.Show("Grid.BusinessEditingState.Idle");
                    break;
            } 

        }

        private void salesCompensationViewBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            //MessageBox.Show("salesCompensationViewBO1_BeforeSave...");
        }

        private void salesCompensationViewBO1_ParentBusinessObjectChanged(MicroFour.StrataFrame.Business.ParentBusinessObjectChangedEventArgs e)
        {

        }

        private void bbtnUndoGrid_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {


            // Prompt user to send notification
            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to undo all changes in grid?", Classes.GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }
            
            this.gridControl1.DataSource = null;
            this.FillByUserLocationsPermissionsAndPayrollDateRange();
            this.SetFormControlsEditingState(false);
            // Raise event
            this.OnGridSave();
        }


    }
}
