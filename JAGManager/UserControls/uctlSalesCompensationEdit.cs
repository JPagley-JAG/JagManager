using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using JAGManager.BusinessObjects;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using JAGManager.Classes;
using JAGManager.Forms;
using JAGManager.Reports;
using System.Configuration;

namespace JAGManager.UserControls
{
    public partial class uctlSalesCompensationEdit : MicroFour.StrataFrame.UI.Windows.Forms.UserControl
    {

        #region Constructors

        public uctlSalesCompensationEdit()
        {
            InitializeComponent();
        }

        #endregion

        #region Event Args Class

        // Define the custom event args class
        public class BOEventArgs : EventArgs
        {

            // Class Properties
            private int _PK;
            public int PK
            {
                get { return _PK; }
                //set { _ProjectPK = value; }
            }

            // Class Constructor
            public BOEventArgs(int PK)
            {
                _PK = PK;
            }

        }

        #endregion

        #region Public Events

        // Define a custom event handler delegate
        public delegate void BOEventHandler(object sender, BOEventArgs e);

        // Expose the event of the custom event handler
        public event BOEventHandler BOSaved;

        // Method to raise the BOSaved event
        protected virtual void OnBOSaved(Object sender, BOEventArgs e)
        {
            if (BOSaved != null)
            { BOSaved(this, e); }
        }


        // Define a generic EventHandler delegate
        public delegate void EventHandler(Object sender, EventArgs e);

        // Exposed different event handlers
        public event EventHandler BOEditing;
        public event EventHandler BOUndo;
        public event EventHandler PrintReportStart;
        public event EventHandler PrintReportEnd;


        // Method to raise the BOEditing event
        protected virtual void OnBOEditing(Object sender, EventArgs e)
        {
            if (BOEditing != null)
            { BOEditing(this, new System.EventArgs()); }
        }

        // Method to raise the BOUndo event
        protected virtual void OnBOUndo(Object sender, EventArgs e)
        {
            if (BOUndo != null)
            { BOUndo(this, e); }
        }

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

        #endregion

        #region Public Properties

        public bool IsHideNewButton { get; set; }


        //private int _PrimaryPK;
        //public int PrimaryPK
        //{
        //    get { return _PrimaryPK; }
        //    set { _PrimaryPK = value; }
        //}

        #endregion

        #region Private Fields

        //private bool _IsDiplayingAfterSaveMessages;
        private bool _isFormLoading;
        //private bool _IsFormInitialized;
        //private bool _IsDetailDirty;
        //private bool _IsNewDetailRecord;
        //private bool _IsEditing;
        //private bool _IsNewRecord;
        private bool _IsUndoingRecord;
 
        private SalesCompensationDetailsBO _SalesCompensationDetailsBO_Original = new SalesCompensationDetailsBO();

        #endregion

        #region Methods

        private void ClearDates()
        {
            //this.dte_sc_CreatedAt.EditValue = null;
            //this.dte_sc_ModifiedAt.EditValue = null;
            this.dte_sc_PayrollDate.EditValue = null;
        }

        private void DisableDates()
        {
            this.dte_sc_PayrollDate.Enabled = false;
        }
 
        private void DisplayDates()
        {
            // Determine if the BO is empty
            if (this.salesCompensationBO1.IsEmpty)
            {
                ClearDates();
            }
            else
            {
                DateTime loNullDate = new DateTime(1800, 1, 1, 0, 0, 0);

                //// Set the Created At Date control value based on its BO field value
                //if (salesCompensationBO1.sc_CreatedAt == loNullDate)
                //    this.dte_sc_CreatedAt.EditValue = null;
                //else
                //    this.dte_sc_CreatedAt.EditValue = salesCompensationBO1.sc_CreatedAt;

                //// Set the Modified At Date control value based on its BO field value
                //if (salesCompensationBO1.sc_ModifiedAt == loNullDate)
                //    this.dte_sc_ModifiedAt.EditValue = null;
                //else
                //    this.dte_sc_ModifiedAt.EditValue = salesCompensationBO1.sc_ModifiedAt;

                // Set the Approved At Date control value base on its BO field value
                if (salesCompensationBO1.sc_PayrollDate == loNullDate)
                    this.dte_sc_PayrollDate.EditValue = null;
                else
                    this.dte_sc_PayrollDate.EditValue = salesCompensationBO1.sc_PayrollDate;

            }
        }

        private void DisplaySalesPersonDuplicateDealNumbers()
        {
            using (SalesCompensationDetailsViewBO loBO = new SalesCompensationDetailsViewBO())
            {
                foreach (SalesCompensationDetailsBO loItemBO in this.salesCompensationDetailsBO1.GetEnumerable())
                {
                    //WHERE     (scd_PK <> 13) AND (sc_sp_PK = 4) AND (scd_DealNumber = N'12345')
                    // Frosty Snowman
                    //loBO.FillBySalesPersonDuplicateDealNumber(13, 4, "12345");
                    //Console.WriteLine(string.Format("{0} {1} {2}", loItemBO.scd_PK, this.salesCompensationBO1.sc_sp_PK, loItemBO.scd_DealNumber));
                    loBO.FillBySalesPersonDuplicateDealNumber(loItemBO.scd_PK, this.salesCompensationBO1.sc_sp_PK, loItemBO.scd_DealNumber);
                    if (loBO.Count > 0)
                    {
                        string loCaption = string.Format("{0} - Duplicate Deal Numbers", this.txt_SalesPersonSearch.Text);
                        using (SalesCompensationDetailsGridViewDialog loDlg = new SalesCompensationDetailsGridViewDialog(loCaption, loBO.CurrentDataTable))
                        {
                            loDlg.ShowDialog();
                        }
                        //Queries.DisplayGridView(loBO.CurrentDataTable, "Duplicate Deal Numbers");
                        continue;
                    }
                }
            }
        }

        private void DisplaySalesPersonDuplicateStockNumbers()
        {
            using (SalesCompensationDetailsViewBO loBO = new SalesCompensationDetailsViewBO())
            {
                foreach (SalesCompensationDetailsBO loItemBO in this.salesCompensationDetailsBO1.GetEnumerable())
                {
                    //WHERE     (scd_PK <> 13) AND (sc_sp_PK = 4) AND (scd_DealNumber = N'12345')
                    // Frosty Snowman
                    //loBO.FillBySalesPersonDuplicateDealNumber(13, 4, "12345");
                    //Console.WriteLine(string.Format("{0} {1} {2}", loItemBO.scd_PK, this.salesCompensationBO1.sc_sp_PK, loItemBO.scd_DealNumber));
                    loBO.FillBySalesPersonDuplicateStockNumber(loItemBO.scd_PK, this.salesCompensationBO1.sc_sp_PK, loItemBO.scd_StockNumber);
                    if (loBO.Count > 0)
                    {
                        string loCaption = string.Format("{0} - Duplicate Stock Numbers", this.txt_SalesPersonSearch.Text);
                        using (SalesCompensationDetailsGridViewDialog loDlg = new SalesCompensationDetailsGridViewDialog(loCaption, loBO.CurrentDataTable))
                        {
                            loDlg.ShowDialog();
                        }
                        //Queries.DisplayGridView(loBO.CurrentDataTable, "Duplicate Deal Numbers");
                        continue;
                    }
                }
            }
        }


        private void DisplayUnboundData()
        {
            this.DisplayDates();
            //this.DisplayUnboundSalesCompensationFields();
            this.DisplayUnboundDeletedItemsCountHyperLink();
            this.DisplayUnboundSalesPersonData();
        }

        private void DisplayUnboundDeletedItemsCountHyperLink()
        {
            if (this.salesCompensationBO1.Count > 0)
            {
                using (DataDeletedBO loBO = new DataDeletedBO())
                {
                    loBO.FillByParentPKAndTableName(salesCompensationBO1.sc_PK, this.salesCompensationDetailsBO1.TableName);
                    this.hyperLinkEditDeletedItems.Text = String.Format("{0} Deleted Items", loBO.Count);
                    this.hyperLinkEditDeletedItems.Visible = true;
                }
            }
            else
            {
                this.hyperLinkEditDeletedItems.Visible = false;
            }
        }

        private void DisplayUnboundSalesPersonData()
        {
            if (this.salesCompensationBO1.Count > 0)
            {
                if (this.salesCompensationBO1.sc_PK > 0)
                {
                    using (SalesPeopleViewBO loBO = new SalesPeopleViewBO())
                    {
                        loBO.FillByPrimaryKeyValue(this.salesCompensationBO1.sc_sp_PK);

                        if (loBO.Count == 1)
                        {
                            DateTime loNullDate = new DateTime(1800, 1, 1);
                            this.txt_SalesPersonSearch.Text = string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                            this.txt_SalesPersonLocation.Text = loBO.sp_loc_Description;
                            this.txt_SalesPersonEmployeeNumber.Text = loBO.sp_EmployeeNumber;
                            this.txt_SalesPersonEmailAddress.Text = loBO.sp_EmailAddress;
                            this.txt_SalesPersonLocationPK.Text = loBO.sp_loc_PK.ToString();
                            if (loBO.sp_InactiveDate != loNullDate)
                            {
                                if (loBO.sp_InactiveDate < DateTime.Now.AddDays(1))
                                {
                                    this.lbl_IsInactive.Visible = true;
                                }
                                else
                                {
                                    this.lbl_IsInactive.Visible = false;
                                }
                            }
                            else
                            {
                                this.lbl_IsInactive.Visible = false;
                            }
                            return;
                        }
                    }
                }
            }

            this.txt_SalesPersonSearch.EditValue = null;
            this.txt_SalesPersonLocation.EditValue = null;
            this.txt_SalesPersonEmployeeNumber.EditValue = null;
            this.txt_SalesPersonEmailAddress.EditValue = null;
            this.lbl_IsInactive.Visible = false;
        }

        private void DisplayUnboundSalesCompensationFields()
        {
            //if (this.salesCompensationBO1.IsEmpty)
            //{
            //    this.txt_PaycheckChristmasClubAdjustment.EditValue = null;
            //}
            //else
            //{
            //    this.txt_PaycheckChristmasClubAdjustment.EditValue = this.salesCompensationBO1.sc_CustomField_Details_CommissionsChristmasClubSum * -1;
            //}

        }

        private bool DoesSalesPersonPayrollRecordExists(int salesPersonPK)
        {
            if (this.salesCompensationBO1.EditingState == MicroFour.StrataFrame.Business.BusinessEditingState.Adding)
            {
                using (SalesCompensationBO loBO = new SalesCompensationBO())
                {
                    loBO.FillBySalesPersonPKAndPayrollDate(salesPersonPK, (DateTime)this.dte_sc_PayrollDate.EditValue);
                    if (loBO.Count > 0)
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show("The salesperson's record exists for this payroll date!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return true;
                    }
                }
            }
            return false;
        }

        //private void DisplayFormProjectControlsData()
        //{
        //    if (this.salesCompensationBO1.Count > 0)
        //    {
        //        if (this._ProjectsViewBO.Count > 0)
        //        {
        //            this.txtProjectNumber.Text = this._ProjectsViewBO.proj_PK.ToString();
        //            this.txtProjectCustomerName.Text = this._ProjectsViewBO.proj_cust_Company;
        //            this.txtProjectBoothNumber.Text = this._ProjectsViewBO.proj_BoothNumber;
        //            this.txtProjectVenue.Text = this._ProjectsViewBO.proj_venu_Description;
        //            this.txtProjectShowDescription.Text = this._ProjectsViewBO.proj_Description;
        //        }
        //    }
        //    else
        //    {
        //        this.txtProjectNumber.Text = string.Empty;
        //        this.txtProjectCustomerName.Text = string.Empty;
        //        this.txtProjectBoothNumber.Text = string.Empty;
        //        this.txtProjectVenue.Text = string.Empty;
        //        this.txtProjectShowDescription.Text = string.Empty;
        //    }
        //}

        private void EditRecord()
        {
            if (this.salesCompensationBO1.Count > 0)
            {

                // Place BO in edit state
                this.salesCompensationBO1.Edit();

                // Before editing make a copy of the current details records for later use 
                this._SalesCompensationDetailsBO_Original.CopyDataFrom(this.salesCompensationDetailsBO1, MicroFour.StrataFrame.Business.BusinessCloneDataType.ClearAndFillFromCompleteTable);
            }
        }

        private void EnableDates()
        {
            this.dte_sc_PayrollDate.Enabled = true;
        }

        public void FillByPrimaryKeyValue(int primaryKeyValue)
        {
            // Attempt to fill the BO
            this.salesCompensationBO1.FillByPrimaryKey(primaryKeyValue);

            // Determine if the BO has records
            if (this.salesCompensationBO1.Count > 0)
            {
                // Set label text
                //this.txtShipListPK.Text = this.projectsShipListsBO1.prsl_PK.ToString();
                //this.DisplayFormProjectControlsData();
            }
        }

        private decimal GetPayrollDrawBalanceAdjustment()
        {

            //Console.WriteLine(string.Format("Payroll Total: {0}", this.salesCompensationBO1.sc_CustomField_PayrollHourlyWageTotal));
            //Console.WriteLine(string.Format("Commission Total: {0}", this.salesCompensationBO1.sc_CustomField_DetailsCommissionsTotal));
            //Console.WriteLine(string.Format("Commission Christmas Club Total: {0}", this.salesCompensationBO1.sc_CustomField_DetailsCommissionsChristmasClubTotal));
            //Console.WriteLine(string.Format("Draw Balance: {0}", this.salesCompensationBO1.sc_CustomField_SalesPersonDrawBalanceAdjustmentAmountSum));

            if (this.salesCompensationBO1.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount)
                return 0;

            if (this.salesCompensationBO1.sc_PayrollTrainingSalaryAmount > 0)
                return 0;

            if (this.salesCompensationBO1.sc_PayrollSalaryAmount > 0)
                return 0;

            if (this.salesCompensationBO1.sc_PayrollSalaryToIncludeCommissionsAmount > 0)
                return 0;

            
            //if (this.salesCompensationBO1.sc_DrawBalanceAdjustmentAmount != 0)
            //{
            //    if ((this.salesCompensationBO1.sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum + this.salesCompensationBO1.sc_DrawBalanceAdjustmentAmount) < 1)
            //        return 0;
            //}

            SalesCompensationCalculator loCalc = new SalesCompensationCalculator();

            loCalc.Compute(this.salesCompensationBO1.sc_CustomField_PayrollHourlyWageTotal,
                this.salesCompensationBO1.sc_CustomField_Details_CommissionsTotal,
                this.salesCompensationBO1.sc_CustomField_Details_CommissionsChristmasClubSum,
                this.salesCompensationBO1.sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum);

            return Convert.ToDecimal(loCalc.PayrollDrawBalanceAdjustment);

        }

        public void Init()
        {
            _isFormLoading = false;

            // Refill these global BOs to reflect any changes made to the notification records.
            //Methods.LoadGlobalBOs();

            this.InitGridControl();

            //if (MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.IsAdministrator)
            //{
                //this.txt_sc_PK.Visible = true;
                //this.sc_sp_PK_Text.Visible = true;
                //this.lbl_txt_sc_PK.Visible = true;
                //this.btnSetMondayDate.Visible = true;
                //this.Test_Start_dateEdit.Visible = true;
                //this.Test_End_dateEdit.Visible = true;
                //this.Test_labelControl.Visible = true;
                //this.Test_timeEdit.Visible = true;
            //}

            // Instantiate the user details view BO class
            //using (SFSUsersViewBO loBO = new SFSUsersViewBO())
            //{
            //    // Attempt to fill the BO
            //    loBO.FillAll();

            //    // Setup the Created By combo box to display all user names
            //    this.sc_CreatedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
            //    this.sc_CreatedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
            //    this.sc_CreatedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

            //    // Setup the Modified By combo box to display all user names
            //    this.sc_ModifiedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
            //    this.sc_ModifiedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
            //    this.sc_ModifiedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

            //}

            //this.SetFormControlsReadOnlyState();
            this.SetFormControlsEditingState(false);

        }

        private void InitGridControl()
        {
            // Configure grid control not to auto select the first row
            this.gridViewDetails.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewDetails.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridViewDetails.OptionsSelection.EnableAppearanceHideSelection = true;
            this.gridViewDetails.OptionsSelection.MultiSelect = true;

            // Initialize the View's properties
            this.gridViewDetails.OptionsCustomization.AllowColumnMoving = false;
            this.gridViewDetails.OptionsCustomization.AllowColumnResizing = true;
            this.gridViewDetails.OptionsCustomization.AllowRowSizing = true;
            this.gridViewDetails.OptionsCustomization.AllowSort = false;

            //this.gridViewDetails.OptionsView.RowAutoHeight = true;
            this.gridViewDetails.OptionsView.ShowGroupPanel = false;
        }

        //private bool IsApprovalPermittedForUser()
        //{
        //    // Determine if form's BO has a record
        //    if (this.projectsShipListsBO1.Count > 0)
        //    {
        //        // Retrieve project workflow department account managers
        //        using (ProjectsWorkflowDepartmentsViewBO loProjectAccountManagersBO = new ProjectsWorkflowDepartmentsViewBO())
        //        {
        //            loProjectAccountManagersBO.FillByProjectPKAndIsAccountManager(projectsShipListsBO1.prsl_proj_PK);
        //            if (loProjectAccountManagersBO.Count > 0)
        //            {
        //                foreach (ProjectsWorkflowDepartmentsViewBO loAMItem in loProjectAccountManagersBO.GetEnumerable())
        //                {
        //                    // Determine if current user is the account manager
        //                    if (SecurityBasics.CurrentUser.UserPK.Equals(loAMItem.prwd_us_PK))
        //                        return true;
        //                }
        //            }
        //        }
        //        // Retrieve project workflow department sales person
        //        using (ProjectsWorkflowDepartmentsViewBO loProjectSales = new ProjectsWorkflowDepartmentsViewBO())
        //        {
        //            loProjectSales.FillByProjectPKAndIsSales(projectsShipListsBO1.prsl_proj_PK);
        //            if (loProjectSales.Count > 0)
        //            {
        //                foreach (ProjectsWorkflowDepartmentsViewBO loSaleItem in loProjectSales.GetEnumerable())
        //                {
        //                    // Determine if the current user is the sales person
        //                    if (SecurityBasics.CurrentUser.UserPK.Equals(loSaleItem.prwd_us_PK))
        //                        return true;
        //                }
        //            }
        //        }
        //    }
        //    return false;
        //}

        public bool IsBODirty()
        {
            return this.salesCompensationBO1.IsDirty;
        }

        private void NewRecord()
        {
            // Set by the BO_EditingStateChanged event handler
            //this._IsNewRecord = true;

            // Place BO in add state
            this.salesCompensationBO1.Add();

        }

        private void SalesPeopleSearch()
        {
            using (SalesPeopleSearchDialog loDlg = new SalesPeopleSearchDialog())
            {
                if (loDlg.ShowDialog() == DialogResult.OK)
                {
                    this.salesCompensationBO1.sc_sp_PK = loDlg.SalesPersonPK;
                }
            }
        }

        private void SaveDates(bool isUndo)
        {

            DateTime loNullDate = new DateTime(1800, 1, 1);

            if (isUndo)
            {
                // Show date
                if (this.salesCompensationBO1.sc_PayrollDate == loNullDate)
                {
                    this.dte_sc_PayrollDate.EditValue = null;
                }
                else
                {
                    dte_sc_PayrollDate.EditValue = this.salesCompensationBO1.sc_PayrollDate;
                }

            }
            else
            {
                this.salesCompensationBO1.sc_PayrollDate = (dte_sc_PayrollDate.EditValue == null ? loNullDate : (DateTime)dte_sc_PayrollDate.EditValue);
            }
        }

        public bool SaveRecord()
        {
 
            // Determine if bo has records
            if (this.salesCompensationBO1.Count > 0)
            {
                //Console.WriteLine("Before Save... Draw Adjustment = {0}", this.salesCompensationBO1.sc_DrawBalanceAdjustmentAmount);
                //Console.WriteLine("Before Save... Hourly Wage = {0}", this.salesCompensationBO1.sc_PayrollWagePerHour);

                // Forces any currently edited date control to update 
                // Forces the data bound details grid to update by moving the focus from them
                // to this control.
                this.sc_PayrollHours_TextEdit.Focus();

                // You must save any unbound data before calling SaveAudit and ExecuteSystemNotifications
                SaveUnboundData(false);

                // Validate data before saving to database
                if (this.DoesSalesPersonPayrollRecordExists(this.salesCompensationBO1.sc_sp_PK))
                {
                    return false;
                }

                // Testing purposes
                //DateTime loPayrollDate = (DateTime)this.Test_End_dateEdit.EditValue; // (DateTime)dte_sc_PayrollDate.EditValue;

                DateTime loPayrollDate = (DateTime)dte_sc_PayrollDate.EditValue;

                if (loPayrollDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("Can't save record.  The Payroll Date {0} is not a valid.  It does not fall on a Sunday", loPayrollDate.ToShortDateString()), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }

                if (!isUserAllowToEditRecord(loPayrollDate))

                //if (!isCurrentPayrollDate())
                {
                    if (MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.IsAdministrator)
                    {
                        if (DevExpress.XtraEditors.XtraMessageBox.Show("The payroll date is not the valid current Sunday payroll date. Do you wish to override?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        {
                            return false;
                        }
                     }
                    else
                    {
                        //DevExpress.XtraEditors.XtraMessageBox.Show("The payroll date is not the valid current Sunday payroll date.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        //DevExpress.XtraEditors.XtraMessageBox.Show("The current time is NOT after Wednesday 12 PM for current payroll date. So you are not permitted to edit the record at this time.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("You are not permitted to edit the record for Payroll Date {0}.", loPayrollDate.ToShortDateString()), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;

                    }
                }

                //if (!isUserAllowToEditRecord() && !MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.IsAdministrator)
                //{
                //    DevExpress.XtraEditors.XtraMessageBox.Show("The current time is NOT after Wednesday 12 PM. So you are not permitted to edit the record at this time.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                //    return false;
                //}

                // Determine if this is a new record
                // (Note: No Email Notification to send)
                if (this.salesCompensationBO1.sc_PK < 0)
                {
                    //loIsNewRecord = true;

                    // Here assign the foreign key before saving or it will generate a missing foreign key database error for a new record.
                    // Also, assign the project number foreign key here so the notification system knows what the project number is.
                    //.ForeignKey = someKeyValue;
                }

                // Determine if this is NOT a new record

                // Save detail records
                this.salesCompensationDetailsBO1.Save();

                //this._IsDiplayingAfterSaveMessages = true;

                // Determine if save was successful
                if (this.salesCompensationBO1.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
                {

                    this.DisplaySalesPersonDuplicateDealNumbers();
                    this.DisplaySalesPersonDuplicateStockNumbers();
                    
                    // Call this method before refilling the salesCompensationsBO.
                    this.UpdatePayrollDrawBalanceAdjustmentAmount();

                    this.UpdateSalesPersonMaintenanceRecord();

                    // Refill BO to reload all calculated customized fields
                    this.salesCompensationBO1.FillByPrimaryKey(this.salesCompensationBO1.sc_PK);
                    
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        private void UpdateSalesPersonMaintenanceRecord()
        {
            using (SalesPeopleBO loBO = new SalesPeopleBO())
            {
                loBO.FillByPrimaryKey(this.salesCompensationBO1.sc_sp_PK);
                if (loBO.Count == 1)
                {
                    loBO.Edit();
                    loBO.sp_SalesCompensationNote = this.salesCompensationBO1.sc_Note;
                    loBO.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = this.salesCompensationBO1.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                    loBO.Save();
                }
            }
 
        }

        private void SaveUnboundData(bool isUndo)
        {

            SaveDates(isUndo);
            //SaveWorkflowGridRecords(projectPK, isUndo);
            if (isUndo)
            {
                this.txt_SalesPersonSearch.EditValue = null;
                this.txt_SalesPersonLocation.EditValue = null;
                this.txt_SalesPersonEmployeeNumber.EditValue = null;
            }
        }

        private void SetFormControlsReadOnlyState()
        {
            bbtnNew.Enabled = false;
            bbtnEdit.Enabled = false;
            bbtnSave.Enabled = false;
            bbtnUndo.Enabled = false;
            bbtnPrintPreview.Enabled = false;
            bbtnViewAudits.Enabled = false;
            bbtnEmail.Enabled = false;
            this.bbtnImportSpiffs.Enabled = false;
            this.gridViewDetails.OptionsBehavior.Editable = false;
            this.txt_SalesPersonSearch.Enabled = false;

        }

        private void SetFormControlsEditingState(bool isEdit)
        {
            this.bbtnNew.Enabled = !isEdit;

            // Determine if BO has no records
            if (this.salesCompensationBO1.Count == 0)
            {
                //bbtnApprove.Enabled = false;
                this.bbtnEdit.Enabled = false;
                this.gridViewDetails.OptionsBehavior.Editable = false;
                this.bbtnPrintPreview.Enabled = false;
                this.bbtnViewAudits.Enabled = false;
                this.bbtnEmail.Enabled = false;
                this.bbtnViewDetails.Enabled = false;
            }
            else
            {
                //bbtnApprove.Enabled = !isEdit;
                this.bbtnEdit.Enabled = !isEdit;
                this.gridViewDetails.OptionsBehavior.Editable = isEdit;
                this.bbtnPrintPreview.Enabled = !isEdit;
                this.bbtnViewAudits.Enabled = !isEdit;
                this.bbtnEmail.Enabled = !isEdit;
                this.bbtnViewDetails.Enabled = !isEdit;
            }
            this.bbtnSave.Enabled = isEdit;
            this.bbtnUndo.Enabled = isEdit;
            this.bbtnImportSpiffs.Enabled = isEdit;
            this.txt_SalesPersonSearch.Enabled = isEdit;
        }

        private void SetPayrollDate()
        {
            // Payroll Department needed Monday, Tuesday and Wednesday to complete payroll for past payroll Sunday Date.
            this.dte_sc_PayrollDate.EditValue = CalendarMethods.GetSundayDateWithinMonToWedSpan(DateTime.Now);
        }

        private void SetSalesPersonDefaultSettings()
        {

        }

        private void SetUnboundDataControlsEnableState(bool isEnabled)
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

        private void UpdatePayrollDrawBalanceAdjustmentAmount()
        {
            // Force the BO to update the custom fields
            if (this.salesCompensationBO1.IsEmpty)
                return;

            this.salesCompensationBO1.FillByPrimaryKey(this.salesCompensationBO1.sc_PK);

            this.salesCompensationBO1.Edit();
            this.salesCompensationBO1.sc_PayrollDrawBalanceAdjustmentAmount = this.GetPayrollDrawBalanceAdjustment();
            this.salesCompensationBO1.Save();
        }
 
        private void UndoRecord()
        {
            this._IsUndoingRecord = true;

            // Determine if bo has records
            if (salesCompensationBO1.Count > 0)
            {
                this.salesCompensationDetailsBO1.Undo(MicroFour.StrataFrame.Business.BusinessUndoType.AllRows);
                this.salesCompensationBO1.Undo(MicroFour.StrataFrame.Business.BusinessUndoType.CurrentRowOnly);

                //ClearDates();
                //SetFormControlsEditState(false);
                if (salesCompensationDetailsBO1.IsDirty) MessageBox.Show("Warning! Details is dirty.  Method: Undo Button Click()");
                if (salesCompensationBO1.IsDirty) MessageBox.Show("Warning! Header is dirty. Method: Undo Button Click()");

                if (salesCompensationBO1.Count == 1)
                {
                    this.salesCompensationDetailsBO1.FillByParentPrimaryKey(this.salesCompensationBO1.sc_PK);
                }
            }
        }

        private bool isCurrentPayrollDate()
        {
            return (CalendarMethods.IsDateTheCurrentSundayWithinMonToWedSpan((DateTime)this.dte_sc_PayrollDate.EditValue));
        }

        private bool isUserAllowToEditRecord(DateTime PayrollDate)
        {

            //DateTime loTestStartDate = (DateTime)this.Test_Start_dateEdit.EditValue;
            //DateTime loTestStartTime = (DateTime)this.Test_timeEdit.EditValue;
            //string loTestDateTimeString = loTestStartDate.ToShortDateString() + " " + loTestStartTime.ToString("HH:mm:ss");
            //DateTime loNowDateTime = DateTime.Parse(loTestDateTimeString);
            
            DateTime loNowDateTime = DateTime.Now;

            TimeSpan loDifference;
            double loMinutesDifference;
 
            loDifference = loNowDateTime - PayrollDate;

            loMinutesDifference = loDifference.TotalMinutes;

            //if (!CalendarMethods.IsDateTheCurrentSundayWithinMonToTuesSpan(loPayrollDate))      
            if (CalendarMethods.IsDateTheCurrentSundayWithinMonToWedSpan(PayrollDate))
            {
                //DevExpress.XtraEditors.XtraMessageBox.Show("The payroll date is not the valid current Sunday payroll date.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                // Determine if the user can start editing the recording based the criteria below.

                // Get the difference in minutes
                

                //MessageBox.Show("Difference in minutes: " + loMinutesDifference);

                // 5040 minutes is the difference between current Payroll Date (past Sunday) and previous Wed 12 noon
                // 
                if (loMinutesDifference > -5040 && loMinutesDifference < 5040)
                {
                    return true;
                }              
                          
                return false;
            }
            else
            {
                // Determine if the user can start editing the recording based the criteria below.
                
                // Get the difference in minutes
                //loDifference = PayrollDate - DateTime.Now;
                //TimeSpan difference = loPayrollDate - loTestDateTime;

                //loMinutesDifference = loDifference.TotalMinutes;
                if (PayrollDate > loNowDateTime)
                {

                    //MessageBox.Show("Difference in minutes: " + loMinutesDifference);

                    // 5040 minutes is the difference between Payroll Date and Previous Wednesday 12 PM
                    if (loMinutesDifference > -5040)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        #endregion

        #region BO Event Handlers

        private void salesCompensationBO1_AfterSave(MicroFour.StrataFrame.Data.AfterSaveUndoEventArgs e)
        {
            int loPK = this.salesCompensationBO1.sc_PK;
            //bool loFound = false;

            // Raise event
            BOEventArgs loArgs = new BOEventArgs(loPK);
            this.OnBOSaved(this, loArgs);

            //this.DisplaySalesPersonDuplicateDealNumbers();
            //this.DisplaySalesPersonDuplicateStockNumbers();
        }

        private void salesCompensationBO1_AfterUndo(MicroFour.StrataFrame.Data.AfterSaveUndoEventArgs e)
        {
            this._IsUndoingRecord = false;
        }

        private void salesCompensationBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            this.gridViewDetails.CloseEditor();

            // Determine if this is an existing record.
            if (this.salesCompensationBO1.sc_PK > 0)
            {
                salesCompensationBO1.SaveAudit(salesCompensationBO1.sc_PK);
            }
        }

        private void salesCompensationBO1_BeforeUndo(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            SaveUnboundData(true);

            this.OnBOUndo(this, new System.EventArgs());
            //dxErrorProvider.ClearErrors();
        }

        private void salesCompensationBO1_EditingStateChanged(MicroFour.StrataFrame.Business.EditingStateChangedEventArgs e)
        {
            switch (e.EditingState)
            {
                case MicroFour.StrataFrame.Business.BusinessEditingState.Adding:

                    //MessageBox.Show("Edit.BusinessEditingState.Adding");

                    // Set the enable state of unbound data controls
                    this.SetUnboundDataControlsEnableState(true);
                    
                    // Set form control enable state
                    this.SetFormControlsEditingState(true);

                    // Clear Details
                    this.salesCompensationDetailsBO1.FillByParentPrimaryKey(0);
                    
                    // Display an unbound control with data
                    this.DisplayUnboundData();

                    this.SetPayrollDate();

                    this.SetSalesPersonDefaultSettings();
                                                                              
                    this.btnSalesPeopleSearch.Enabled = true;

                    this.OnBOEditing(this, new System.EventArgs());

                    break;

                case MicroFour.StrataFrame.Business.BusinessEditingState.Editing:
                    //MessageBox.Show("Edit.BusinessEditingState.Editing");
                    
                    this.SetUnboundDataControlsEnableState(true);

                    // Set form control enable state
                    this.SetFormControlsEditingState(true);

                    this.OnBOEditing(this, new System.EventArgs());

                    this.btnSalesPeopleSearch.Enabled = true;

                    this.txt_Focus.Focus();

                    //this.IsDirty = true;
                    //this._IsEditing = true;
                    //this._IsNewRecord = false;
  
                    break;

                default:  //Idle state

                    //MessageBox.Show("Edit.BusinessEditingState.Idle");

                    this.SetUnboundDataControlsEnableState(false);

                    // Set form control enable state
                    this.SetFormControlsEditingState(false);

                    this.btnSalesPeopleSearch.Enabled = false;

                    this.DisplayUnboundDeletedItemsCountHyperLink();

                    // Display an unbound control with data
                    this.DisplayUnboundData();

                    break;
            }
        }

        private void salesCompensationBO1_Navigated(MicroFour.StrataFrame.Business.NavigatedEventArgs e)
        {
            // Determine if this is a new record then abort
            if (this.salesCompensationBO1.Count == 0) return;
            if (this.salesCompensationBO1.sc_PK < 0) return;

            // Determine if the the form is loading
            if (this._isFormLoading)
            {
                // Reset variable and return.
                this._isFormLoading = false;
                return;
            }

            // Fill Details BO
            this.salesCompensationDetailsBO1.FillByParentPrimaryKey(this.salesCompensationBO1.sc_PK);
        }

        private void salesCompensationDetailsBO1_AfterSave(MicroFour.StrataFrame.Data.AfterSaveUndoEventArgs e)
        {
            using (SalesCompensationDetailsViewBO loBO = new SalesCompensationDetailsViewBO())
            {
                bool loIsDisplayChristmasClubWarning = Convert.ToBoolean(ConfigurationManager.AppSettings["SalesCompensation_Grid_DisplayChristmasClubValueMissingWarning"].ToString()); //String.Format("{0}\\Attachments", Environment.CurrentDirectory);
                if (loIsDisplayChristmasClubWarning)
                {
                    loBO.FillBySalesCompensationPrimaryKeyValueAndChristmasClubIsZero(this.salesCompensationBO1.sc_PK);
                    if (loBO.Count > 0)
                        DevExpress.XtraEditors.XtraMessageBox.Show("Warning! One or more of the line items have the Christmas Club equaled $0.00", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                bool loIsDisplayNewUsedValueWarning = Convert.ToBoolean(ConfigurationManager.AppSettings["SalesCompensation_Grid_DisplayNewUsedCommissionValueGreaterThan500Warning"].ToString()); //String.Format("{0}\\Attachments", Environment.CurrentDirectory);
                if (loIsDisplayNewUsedValueWarning)
                {
                    loBO.FillBySalesCompensationPrimaryKeyValueAndUsedNewAmountGreaterThan500(this.salesCompensationBO1.sc_PK);
                    if (loBO.Count > 0)
                        DevExpress.XtraEditors.XtraMessageBox.Show("Warning! One or more of the line items have the New Or Used Vehicle Commission equaled to $500.00 or more", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private void salesCompensationDetailsBO1_BeforeDelete(MicroFour.StrataFrame.Business.BeforeDeleteEventArgs e)
        {
            // Disable the showing of the delete confirmation by setting AutoShowDeleteConfirmation to false on Parent form
            object loPK = e.BusinessObject.CurrentRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_PK.ToString()];
            if (loPK != null)
            {
                if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to delete record?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    //MessageBox.Show("projectsShipListsDetailsBO1_BeforeDelete...");
                    salesCompensationDetailsBO1.SaveDataToDeletedTable((int)loPK, 0, this.salesCompensationBO1.sc_PK);
                    //this._IsDetailDirty = true;
                }
                else
                {
                    // Tells the BO not to delete the record.
                    e.Cancel = true;
                }
            }
            else
            {
                // Tells the BO not to delete the record.
                e.Cancel = true;
            }
        }

        private void salesCompensationDetailsBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            // Determine if the changes were made to the details. If so then clear the approval fields and save audit.
            if (this.salesCompensationDetailsBO1.IsDirtyByBOComparison(this._SalesCompensationDetailsBO_Original, this.salesCompensationDetailsBO1))
            {
                // Save changes to Auditing table
                this.salesCompensationDetailsBO1.SaveAuditByBOComparison(this._SalesCompensationDetailsBO_Original, this.salesCompensationDetailsBO1);
            }
        }

        #endregion

        #region Event Handlers

        private void bbtnEdit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.EditRecord();
        }

        private void bbtnNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.NewRecord();
        }

        private void bbtnEmail_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if a shipping order record is displayed
            if (this.salesCompensationBO1.Count == 0)
            {
                MessageBox.Show("No record is displayed.");
                return;
            }

            bool loIncludeLocationEmailRecipients = false;

            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to email the report to the sales person?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to copy in the location's email recipients (Wash Out List)?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    loIncludeLocationEmailRecipients = true;
                }

                this.Cursor = Cursors.WaitCursor;

                // Raise event
                this.OnPrintReportStart(this, new System.EventArgs());

                //Email loEmail = new Email(Email.AccountSource.SystemNotifications);
                Reports.SalesCompensationDetailsReportMethods.EmailSalesCompensationDetailsReportByPrimaryKey_Old(this.salesCompensationBO1.sc_PK, loIncludeLocationEmailRecipients);

                // Raise event
                this.OnPrintReportEnd(this, new System.EventArgs());

                this.Cursor = Cursors.Default;
            }
        }

        private void bbtnPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if the BO has records
            if (this.salesCompensationBO1.Count > 0)
            {
                this.Cursor = Cursors.WaitCursor;

                SalesCompensationDetailsReport loReport = Reports.SalesCompensationDetailsReportMethods.GetSalesCompensationDetailsReportByPrimaryKey(this.salesCompensationBO1.sc_PK, this.salesCompensationBO1.sc_PayrollDate);

                // Assign the report to the report viewer
                DevExpress.XtraReports.UI.ReportPrintTool rptPrintTool = new DevExpress.XtraReports.UI.ReportPrintTool(loReport);

                // Display or view the report
                rptPrintTool.ShowPreviewDialog();

                this.Cursor = Cursors.Default;

            }
        }

        private void btnSalesPeopleSearch_Click(object sender, EventArgs e)
        {
            this.SalesPeopleSearch();
        }

        private void bbtnSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.SaveRecord();
            //if (this.SaveRecord())
            //    this.salesCompensationBO1.FillByPrimaryKey(this.salesCompensationBO1.sc_PK);
        }

        private void btnSetMondayDate_Click(object sender, EventArgs e)
        {
            //// (Note: No data to validate on this form)
            //if (!ValidateUnboundRequiredFields())
            //{
            //    DevExpress.XtraEditors.XtraMessageBox.Show("The payroll date is not the valid Monday date!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}

            //this.DisplaySalesPersonDuplicateDealNumbers();
            //this.DisplaySalesPersonDuplicateStockNumbers();

           // DateTime dateVal = new DateTime(2024, 07, 07);

            //(CalendarMethods.IsDateTheCurrentSundayWithinMonToWedSpan((DateTime)this.dte_sc_PayrollDate.EditValue));


            DateTime loTestStartDate = (DateTime)this.Test_Start_dateEdit.EditValue;
            DateTime loTestStartTime = (DateTime)this.Test_timeEdit.EditValue;
            DateTime loTestEndDate = (DateTime)this.Test_End_dateEdit.EditValue;
            string loTestDateTimeString = loTestStartDate.ToShortDateString() + " " + loTestStartTime.ToString("HH:mm:ss");
            DateTime loStartDateTime = DateTime.Parse(loTestDateTimeString);

            //MessageBox.Show("Date Time = " + loTestDateTime);

            //(CalendarMethods.IsDateTheCurrentSundayWithinMonToWedSpan((DateTime)this.dte_sc_PayrollDate.EditValue));

            //if (!CalendarMethods.IsDateTheCurrentSundayWithinMonToWedSpan(loTestDateTime))
            //if (!CalendarMethods.IsDateTheCurrentSundayWithinMonToWedSpan(loTestPayrollDate))
            //{
            //    DevExpress.XtraEditors.XtraMessageBox.Show("The payroll date is not the valid current Sunday payroll date.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);

            //}
            //else
            //{
                TimeSpan difference = loTestEndDate - loStartDateTime;
                TimeSpan loNowDifference = loTestEndDate - DateTime.Now;

                // Get the difference in minutes
                double minutesDifference = difference.TotalMinutes;
                double loMinutesNowDifference = loNowDifference.TotalMinutes;

                MessageBox.Show(String.Format("loTest_End_Date - lo_Start_DateTime in minutes = {0}  loTest_End_Date - DateTime.Now  in minutes = {1}", minutesDifference, loMinutesNowDifference));

                //MessageBox.Show("Good Payroll Date");
            //}
      
        }

   
        private void bbtnUndo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.UndoRecord();
        }

        private void bbtnViewAudits_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if the BO has records
            if (this.salesCompensationBO1.Count > 0)
            {
                // Instantiate and show the form
                using (DataAuditsHistoryForm loDlg = new DataAuditsHistoryForm(this.salesCompensationBO1.sc_PK, this.salesCompensationBO1.TableName))
                {
                    loDlg.ShowDialog();
                }
            }
        }

        private void gridViewDetails_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            try
            {
                //_IsNewDetailRecord = true;
                // Important Note: When binding Grid to BO, you initialize fields here.
                GridView loView = sender as GridView;
                GridColumn loModifiedAtCol = loView.Columns[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_ModifiedAt.ToString()];
                GridColumn loModifiedByUserCol = loView.Columns[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_ModifiedBy_us_PK.ToString()];
                loView.SetRowCellValue(e.RowHandle, loModifiedAtCol, DateTime.Now);
                loView.SetRowCellValue(e.RowHandle, loModifiedByUserCol, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);

            }
            catch (Exception ex)
            {
                throw new ApplicationException(String.Format("{0} (uctlSalesCompensationEdit.gridViewDetails_InitNewRow() Event)", ex.Message));
            }
        }


        private void gridViewDetails_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            // Establish locals
            //GridView loView = sender as GridView;
            //GridColumn loModifiedAtCol = loView.Columns[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_ModifiedAt.ToString()];
            //GridColumn loModifiedByUserCol = loView.Columns[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_ModifiedBy_us_PK.ToString()];
            // DevExpress.XtraGrid.Columns.GridColumn loChristmasAmtCol = loView.Columns[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_ChristmasClubAmount.ToString()]; 

            // Get the value of the column
            //decimal loChristmasAmt = Convert.ToDecimal(loView.GetRowCellValue(e.RowHandle, loChristmasAmtCol));
            
            // Validate column
            //if (loChristmasAmt < 1)
            //{
            //    //e.Valid = false;
            //    //e.ErrorText = "The Christmas Club amount is $0.00.";
            //    // Set errors with specific descriptions for the column
            //    loView.SetColumnError(loChristmasAmtCol, "Invalid value.");
            //}

            // Note: When binding Grid to BO, you modified fields here.
            // Update modified fields when data row is changed
            //loView.SetRowCellValue(e.RowHandle, loModifiedAtCol, DateTime.Now);
            //loView.SetRowCellValue(e.RowHandle, loModifiedByUserCol, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);

            //this._IsDetailDirty = true;
        }
 
        private void gridViewDetails_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            // Determine what column was clicked
            if (e.Column.FieldName == "scd_CustomField_AuditCount") //scd_AuditCount_CustomField
            {
                // Get selected record key from grid and show changes
                object loPK = this.gridViewDetails.GetRowCellValue(this.gridViewDetails.FocusedRowHandle, SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_PK.ToString());
                if (loPK != null)
                {
                    // Instantiate and show the form
                    using (DataAuditsHistoryForm dlg = new DataAuditsHistoryForm((int)loPK, this.salesCompensationDetailsBO1.TableName))
                    {
                        dlg.ShowDialog();
                    }
                }
            }

            string loSpiffPKFieldName = "scd_CustomField_spif_PK_String";

            if (e.Column.FieldName == loSpiffPKFieldName) //SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_spif_PK.ToString())
            {
                // Get selected record key from grid and show changes
                object loSpiffPKObj = this.gridViewDetails.GetRowCellValue(this.gridViewDetails.FocusedRowHandle, loSpiffPKFieldName); //SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_spif_PK.ToString());
                if (loSpiffPKObj != null)
                {
                    // Instantiate and show the form
                    int loSpiffPK = Convert.ToInt32(loSpiffPKObj);
                    using (SpiffsEntryForm dlg = new SpiffsEntryForm(true, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK, loSpiffPK))
                    {
                        dlg.ShowDialog();
                    }
                }
            }
        }

        private void hyperLinkEditDeletedItems_OpenLink(object sender, DevExpress.XtraEditors.Controls.OpenLinkEventArgs e)
        {
            // Determine if the BO has records
            if (this.salesCompensationBO1.Count > 0)
            {
                // Instantiate and show the form
                using (DataDeletedHistoryForm loDlg = new DataDeletedHistoryForm(this.salesCompensationBO1.sc_PK, this.salesCompensationDetailsBO1.TableName))
                {
                    loDlg.ShowDialog();
                }
            }
        }

        private void txt_SalesPersonSearch_Leave(object sender, EventArgs e)
        {
            if (this._IsUndoingRecord) return;
            if (String.IsNullOrEmpty(this.txt_SalesPersonSearch.Text)) return;

            using (SalesPeopleViewBO loBO = new SalesPeopleViewBO())
            {
                loBO.FillByLastNameAndActiveAndUserLocationsPermissionsAndOrderByLastName(this.txt_SalesPersonSearch.Text);
                if (loBO.Count == 1)
                {
                    if (!this.DoesSalesPersonPayrollRecordExists(loBO.sp_PK))
                    {
                        this.salesCompensationBO1.sc_sp_PK = loBO.sp_PK;
                        this.txt_SalesPersonSearch.Text = string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                        this.txt_SalesPersonLocation.Text = loBO.sp_loc_Description;
                        this.txt_SalesPersonEmployeeNumber.Text = loBO.sp_EmployeeNumber;
                        this.txt_SalesPersonEmailAddress.Text = loBO.sp_EmailAddress;
                        this.salesCompensationBO1.sc_PayrollWagePerHour = loBO.sp_loc_MinimumHourlyWage;
                        this.salesCompensationBO1.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = loBO.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                        this.salesCompensationBO1.sc_PayrollSalaryAmount = loBO.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount;
                        this.salesCompensationBO1.sc_PayrollSalaryToIncludeCommissionsAmount = loBO.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount;
                        this.salesCompensationBO1.sc_Note = loBO.sp_SalesCompensationNote;
                    }
                }
                else if (loBO.Count == 0)
                {
                    using (SalesPeopleSearchDialog loDlg = new SalesPeopleSearchDialog())
                    {
                        if (loDlg.ShowDialog() == DialogResult.OK)
                        {
                            if (!this.DoesSalesPersonPayrollRecordExists(loDlg.SalesPersonPK))
                            {
                                loBO.FillByPrimaryKeyValue(loDlg.SalesPersonPK);
                                if (loBO.Count > 0)
                                {
                                    this.salesCompensationBO1.sc_sp_PK = loBO.sp_PK;
                                    this.txt_SalesPersonSearch.Text = string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                                    this.txt_SalesPersonLocation.Text = loBO.sp_loc_Description;
                                    this.txt_SalesPersonEmployeeNumber.Text = loBO.sp_EmployeeNumber;
                                    this.txt_SalesPersonEmailAddress.Text = loBO.sp_EmailAddress;
                                    this.salesCompensationBO1.sc_PayrollWagePerHour = loBO.sp_loc_MinimumHourlyWage;
                                    this.salesCompensationBO1.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = loBO.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                                    this.salesCompensationBO1.sc_PayrollSalaryAmount = loBO.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount;
                                    this.salesCompensationBO1.sc_PayrollSalaryToIncludeCommissionsAmount = loBO.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount;
                                    this.salesCompensationBO1.sc_Note = loBO.sp_SalesCompensationNote;
                                }
                            }
                        }
                    }

                }
                else if (loBO.Count > 1)
                {
                    using (SalesPeopleSearchDialog loDlg = new SalesPeopleSearchDialog(this.txt_SalesPersonSearch.Text))
                    {
                        if (loDlg.ShowDialog() == DialogResult.OK)
                        {
                            if (!this.DoesSalesPersonPayrollRecordExists(loDlg.SalesPersonPK))
                            {
                                //this.salesCompensationBO1.sc_sp_PK = loDlg.SalesPersonPK;
                                //this.txt_SalesPersonSearch.Text = string.Format("{0}, {1}", loDlg.LastName, loDlg.FirstName);
                                //this.txt_SalesPersonLocation.Text = loDlg.Location;
                                //this.txt_SalesPersonEmployeeNumber.Text = loDlg.EmployeeNumber;
                                //this.txt_SalesPersonEmailAddress.Text = loDlg.EmailAddress;
                                //this.salesCompensationBO1.sc_PayrollWagePerHour = loDlg.LocationMinimumHourlyWage;

                                loBO.FillByPrimaryKeyValue(loDlg.SalesPersonPK);
                                if (loBO.Count > 0)
                                {
                                    this.salesCompensationBO1.sc_sp_PK = loBO.sp_PK;
                                    this.txt_SalesPersonSearch.Text = string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                                    this.txt_SalesPersonLocation.Text = loBO.sp_loc_Description;
                                    this.txt_SalesPersonEmployeeNumber.Text = loBO.sp_EmployeeNumber;
                                    this.txt_SalesPersonEmailAddress.Text = loBO.sp_EmailAddress;
                                    this.salesCompensationBO1.sc_PayrollWagePerHour = loBO.sp_loc_MinimumHourlyWage;
                                    this.salesCompensationBO1.sc_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount = loBO.sp_SalesCompensationDefaultSetting_IsDoNotApplyPayrollDrawBalanceAdjustmentAmount;
                                    this.salesCompensationBO1.sc_PayrollSalaryAmount = loBO.sp_SalesCompensationDefaultSetting_PayrollSalaryAmount;
                                    this.salesCompensationBO1.sc_PayrollSalaryToIncludeCommissionsAmount = loBO.sp_SalesCompensationDefaultSetting_PayrollSalaryToIncludeCommissionsAmount;
                                    this.salesCompensationBO1.sc_Note = loBO.sp_SalesCompensationNote;
                                }
                            }
                        }
                    }
                }
            }
        }

        #endregion


        private void bbtnImportSpiffs_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.ImportSpiffs();
        }

        public void ImportSpiffs()
        {

            if (this.salesCompensationBO1.IsEmpty) return;

            if (this.dte_sc_PayrollDate.EditValue == null)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Unable to import spiffs because the payroll date is blank.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            bool loIsSpiffImported = false;

            using (SpiffsBO loSpiffBO = new SpiffsBO())
            {
                // Fill the Spiffs BO by sales person PK and payroll date
                loSpiffBO.FillByIsApprovedAndSalesPersonPKAndPayrollDate(this.salesCompensationBO1.sc_sp_PK, (DateTime)this.dte_sc_PayrollDate.EditValue);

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
                                //MessageBox.Show("Spiff Already Imported.");
                                continue;
                            }
                            else
                            {
                                loIsSpiffImported = true;
                                this.ImportSpiffs_Add(loSpiffBOItem.spif_PK, this.salesCompensationBO1.sc_PK);
                            }
                        }

                    }
                }

                if (!loIsSpiffImported)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("There are no spiffs to import for sales person.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Refill main BO to trigger refresh everything on the form
                    //if (this.salesCompensationBO1.EditingState == MicroFour.StrataFrame.Business.BusinessEditingState.Adding)
                    {
                        this.gridViewDetails.RefreshData();
                        this.bbtnImportSpiffs.Enabled = false;
                    }
                    //else
                    //{
                    //    this.salesCompensationBO1.FillByPrimaryKey(this.salesCompensationBO1.sc_PK);
                    //}
                    DevExpress.XtraEditors.XtraMessageBox.Show("The spiffs have been imported.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ImportSpiffs_Add(int spif_PK, int sc_PK)
        {
            //using (SalesCompensationDetailsBO loDetailBO = new SalesCompensationDetailsBO())
            //{
                using (SpiffsBO loSpiffBO = new SpiffsBO())
                {
                    loSpiffBO.FillByPrimaryKey(spif_PK);
                    if (loSpiffBO.Count > 0)
                    {

                        DataTable dt = this.salesCompensationDetailsBO1.CurrentDataTable;

                        DataRow loNewRow = dt.NewRow();

                        if (loSpiffBO.spif_IsEndOfMonth)
                        {
                            //loDetailBO.scd_MonthEndSpiffAmount
                            loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_MonthEndSpiffAmount.ToString()] = loSpiffBO.spif_Amount;
                            loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_SpiffAmount.ToString()] = 0 ;
                        }
                        else
                        {
                            loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_MonthEndSpiffAmount.ToString()] = 0;
                            loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_SpiffAmount.ToString()] = loSpiffBO.spif_Amount;
                        }
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_ARAmount.ToString()] = loSpiffBO.spif_CashAmount;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_AccountingPostedAt.ToString()] = DBNull.Value;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_ChristmasClubAmount.ToString()] = 0;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_NewVehicleAmount.ToString()] = 0;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_SalesAmount.ToString()] = 0;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_SalesGrossAmount.ToString()] = 0;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_UsedVehicleAmount.ToString()] = 0;

                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_CustomerName.ToString()] = loSpiffBO.spif_CustomerName;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Note.ToString()] = loSpiffBO.spif_Note;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_SaleDate.ToString()] = loSpiffBO.spif_SaleDate;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_sc_PK.ToString()] = sc_PK;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_spif_PK.ToString()] = spif_PK;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_StockNumber.ToString()] = loSpiffBO.spif_StockNumber;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_ModifiedAt.ToString()] = DateTime.Now;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_ModifiedBy_us_PK.ToString()] = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_CreatedAt.ToString()] = DateTime.Now;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_CreatedBy_us_PK.ToString()] = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
                        loNewRow[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_RowVersion.ToString()] = 0;

                        dt.Rows.Add(loNewRow);
                    }
                }
            //}
        }

        private void gridViewDetails_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            GridView view = sender as GridView;

            if (view.RowCount == 0) return;

            string loSpiffPKFieldName = "scd_CustomField_spif_PK_String";

            if (e.Column.FieldName == loSpiffPKFieldName)
            {
                //e.Appearance.ForeColor = Color.Red;
                this.repositoryItemHyperLinkEditSpiffPK.LinkColor = Color.Blue;
                //e.Appearance.BackColor = Color.Yellow;
                

                //object loValueObj = view.GetRowCellValue(e.RowHandle, loSpiffPKFieldName);
                //if (loValueObj != null)
                //{
                //    if (String.IsNullOrEmpty(loValueObj.ToString()))
                //    {
                //        //e.Appearance.ForeColor = Color.Red;
                //        //view.SetRowCellValue(e.RowHandle, SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_spif_PK.ToString(), string.Empty);
                //    }
                //    else
                //    {
                //        e.Appearance.ForeColor = Color.Green;
                //    }

                //}
            }
        }

        private void bbtnViewDetails_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (SalesCompensationDetailViewForm loDlg = new SalesCompensationDetailViewForm(this.salesCompensationBO1.sc_PK))
            {
                loDlg.ShowDialog();
            }
        }

        private void txt_SalesPersonSearch_EditValueChanged(object sender, EventArgs e)
        {

        }



        //private void EmailReport()
        //{
        //    // Determine if a shipping order record is displayed
        //    if (this.salesCompensationBO1.Count == 0)
        //    {
        //        MessageBox.Show("No record is displayed.");
        //        return;
        //    }

        //    try
        //    {
        //        int loPrimaryKeyValue = this.salesCompensationBO1.sc_PK;

        //        // Raise event
        //        this.OnPrintReportStart(this, new System.EventArgs());

        //        // Fill the email list
        //        System.Collections.ArrayList loEmailRecipientList = this.GetEmailRecipientList();

        //        // Determine if the email list is empty
        //        if (loEmailRecipientList.Count == 0) return;

        //        // Establish locals
        //        //bool loIsNewRecord = (this.projectsShippingOrdersBO1.pso_RowVersion == 0);

        //        // Set the report file name
        //        //DateTime loPayrollDate = (DateTime)this.dte_sc_PayrollDate.EditValue;
        //        string loPayrollDateString = "12-27-2015"; // string.Format("[0}-{1}-{2}", loPayrollDate.Month, loPayrollDate.Day, loPayrollDate.Year);
        //        var loFileName = String.Format("SalesCompensation_{0}_{1}.PDF", this.txt_SalesPersonSearch.Text, loPayrollDateString);

        //        // Combine the report file name with the folder location
        //        // private string  _EmailAttachmentFolder = String.Format("{0}\\Attachments",Environment.CurrentDirectory);
        //        var loFullReportFileName = System.IO.Path.Combine(this._EmailAttachmentFolder, loFileName);

        //        string loRecipientEmailAddress;
        //        string loRecipientDisplayName;
        //        string loBody;
        //        string loSubject = this.GetEmailSubject();

        //        //this._AttachmentList.Add(loFullReportFileName);

        //        // Get the report to email 
        //        SalesCompensationReport loReport = Classes.Queries.GetSalesCompensationReport(this.salesCompensationBO1.sc_PK, this.salesCompensationBO1.sc_PayrollDate);

        //        //DevExpress.XtraReports.UI.ReportPrintTool rptPrintTool = new DevExpress.XtraReports.UI.ReportPrintTool(loReport);
        //        //rptPrintTool.ShowPreviewDialog();

        //        // Export the report as a PDF file
        //        loReport.ExportToPdf(loFullReportFileName);

        //        //DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("Saved {0}", fullFileName));

        //        // Iterate through BO users to send email notifications
        //        foreach (String loRecipient in loEmailRecipientList)
        //        {
        //            loRecipientEmailAddress = loRecipient;// VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserEmailAddressByUserPK(Convert.ToInt32(loRecipient));
        //            loRecipientDisplayName = this.txt_SalesPersonSearch.Text; // VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserDisplayNameByUserPK(Convert.ToInt32(loRecipient));
        //            loBody = GetEmailBodyText(loRecipientDisplayName, string.Empty);
        //            this.ExecuteEmailWithAttachmentThread(loRecipientEmailAddress, loSubject, loBody, loFullReportFileName);
        //        }

        //    }
        //    catch (Exception)
        //    {

        //        throw;
        //    }
        //    finally
        //    {
        //        // Raise event
        //        this.OnPrintReportEnd(this, new System.EventArgs());

        //        MessageBox.Show("Email sent.");

        //    }
        //}

        //private void ExecuteEmailWithAttachmentThread(string emailAddress, string subject, string body, string attachmentFileName)
        //{
        //    // Send the email on a separate thread so the program does not have to wait for the email to be sent.
        //    System.Threading.Thread loThread = new System.Threading.Thread(() => SendEmailWithAttachment(emailAddress, subject, body, attachmentFileName));
        //    loThread.Start();
        //}

        //private string GetEmailBodyText(string userName, string bodyDetailDescription)
        //{
        //    // Establish local variables
        //    StringBuilder loBody = new StringBuilder();
        //    loBody.AppendLine(bodyDetailDescription);
        //    loBody.AppendLine(String.Empty);
        //    loBody.AppendLine(String.Format("Employee Number:  {0}", this.txt_SalesPersonEmployeeNumber.Text));
        //    loBody.AppendLine(String.Format("Employee Location: {0}", this.txt_SalesPersonLocation.Text));
        //    loBody.AppendLine(String.Format("Payroll Week Ending:  {0}", this.dte_sc_PayrollDate.Text));
        //    //  if (isNewRecord)
        //        //    loBody.AppendLine(String.Format("Created By:  {0}", VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserDisplayNameByUserPK(this.projectsShippingOrdersBO1.pso_CreatedBy_us_PK)));
        //        //else
        //        //    loBody.AppendLine(String.Format("Modified By:  {0}", VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserDisplayNameByUserPK(this.projectsShippingOrdersBO1.pso_ModifiedBy_us_PK)));
        //    loBody.AppendLine(String.Empty);
        //    loBody.AppendLine("-----------------------------------------------------------");
        //    loBody.AppendLine(String.Empty);


        //    // Append user and workflow department info to the body string
        //    loBody.AppendLine(String.Format("This message is intended for user '{0}'", this.txt_SalesPersonSearch.Text));

        //    return loBody.ToString();
        //}

        //private string GetEmailSubject()
        //{
        //    // Determine if the record is new
        //    //if (this.salesCompensationBO1.sc_RowVersion == 0)
        //        return String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1} is attached.", this.txt_SalesPersonSearch.Text, this.dte_sc_PayrollDate.Text);
        //    //else
        //    //    return String.Format("Sales Compensation Report for {0} (Update {1}) for Payroll Week Ending {2} is attached.", this.txt_SalesPersonSearch.Text, this.salesCompensationBO1.sc_RowVersion.ToString(), this.dte_sc_PayrollDate.Text);
        //}

        //private System.Collections.ArrayList GetEmailRecipientList()
        //{
        //    System.Collections.ArrayList loList = new System.Collections.ArrayList();

        //    if (!string.IsNullOrEmpty(this.txt_SalesPersonEmailAddress.Text))
        //    {
        //        loList.Add(this.txt_SalesPersonEmailAddress.Text);
        //    }

        //    //if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to email a copy of the report to the sales person's General Manager?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        //    //{
        //    //    using (LocationsBO loBO = new LocationsBO())
        //    //    {
        //    //        int loPK = Convert.ToInt32(this.txt_SalesPersonLocationPK.Text);
        //    //        loBO.FillByPrimaryKey(loPK);
        //    //        if (loBO.Count == 1)
        //    //            loList.Add(loBO.loc_GeneralManagerEmailAddress);
        //    //    }
        //    //}
        //    return loList;
        //}

        //private void SendEmailWithAttachment(string emailAddress, string subject, string body, string attachmentFileName)
        //{
        //    try
        //    {
        //        // Instantiate the email class with the attachment information
        //        Classes.Email loEmail = new Email(attachmentFileName);

        //        // Assigned additional class properties
        //        loEmail.AccountSourceType = Email.AccountSource.SystemNotifications;
        //        loEmail.ToAddress = emailAddress;
        //        loEmail.Subject = subject;
        //        loEmail.Body = body;

        //        // Send email 
        //        loEmail.Send();
        //    }
        //    catch (Exception ex)
        //    {
        //        //Log error somehow
        //        //MessageBox.Show(String.Format("System Notification Email Failure:{0}{0}Error:{0}{1}", System.Environment.NewLine, ex.Message));
        //    }
        //}

    }
}
