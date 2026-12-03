using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using JAGManager.BusinessObjects;
using JAGManager.Classes;
using JAGManager.Forms;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid;
using System.Globalization;

namespace JAGManager.UserControls
{
    public partial class uctlInternetSalesEdit : MicroFour.StrataFrame.UI.Windows.Forms.UserControl
    {
        #region Constructors

        public uctlInternetSalesEdit()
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
        //private bool _IsNewDetailRecord;
        //private bool _IsUndoingRecord;
        private bool _IsInvalidRowCellValue;

        private InternetSalesDetailsBO _InternetSalesDetailsBO_Original = new InternetSalesDetailsBO();
        private DatabaseTablesFieldsValuesBO _DatabaseTablesFieldsValuesBO = new DatabaseTablesFieldsValuesBO();

        private System.Collections.ArrayList _InternetDealNumbersList = new System.Collections.ArrayList();

        #endregion

        #region Methods

        private void ClearDates()
        {
            //this.dte_sc_CreatedAt.EditValue = null;
            //this.dte_sc_ModifiedAt.EditValue = null;
            this.dte_is_MonthDate.EditValue = null;
        }

        private void DeleteRecord(int recordPK)
        {
            if (this.gridViewDetails.OptionsBehavior.Editable == false)
                return;


            //// Disable the showing of the delete confirmation by setting AutoShowDeleteConfirmation to false on Parent form
            //object loPK = e.BusinessObject.CurrentRow[InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_PK.ToString()];
            //if (loPK != null)
            //{
            if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to delete record?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                //MessageBox.Show("projectsShipListsDetailsBO1_BeforeDelete...");
                this.internetSalesDetailsBO1.SaveDataToDeletedTable(recordPK, 0, this.internetSalesBO1.is_PK);
                this.internetSalesDetailsBO1.DeleteByPrimaryKey(recordPK);
                //this._IsInvalidRowCellValue = false;
            }
        }

        private void DisableDates()
        {
            this.dte_is_MonthDate.Enabled = false;
        }

        private void DisplayDates()
        {
            // Determine if the BO is empty
            if (this.internetSalesBO1.IsEmpty)
            {
                this.ClearDates();
            }
            else
            {
                DateTime loNullDate = new DateTime(1800, 1, 1, 0, 0, 0);

                // Set the Created At Date control value based on its BO field value
                //if (this.internetSalesBO1.is_CreatedAt == loNullDate)
                //    this.dte_sc_CreatedAt.EditValue = null;
                //else
                //    this.dte_sc_CreatedAt.EditValue = internetSalesBO1.is_CreatedAt;

                //// Set the Modified At Date control value based on its BO field value
                //if (this.internetSalesBO1.is_ModifiedAt == loNullDate)
                //    this.dte_sc_ModifiedAt.EditValue = null;
                //else
                //    this.dte_sc_ModifiedAt.EditValue = internetSalesBO1.is_ModifiedAt;

                // Set the Month Date control value base on its BO field value
                if (this.internetSalesBO1.is_MonthDate == loNullDate)
                    this.dte_is_MonthDate.EditValue = null;
                else
                    this.dte_is_MonthDate.EditValue = internetSalesBO1.is_MonthDate;

            }
        }

        private void DisplayToolBarButtons()
        {
            if (this.internetSalesBO1.Count > 0)
            {
                using (DataDeletedBO loBO = new DataDeletedBO())
                {
                    loBO.FillByParentPKAndTableName(internetSalesBO1.is_PK, this.internetSalesDetailsBO1.TableName);
                    if (loBO.Count > 0)
                    {
                        this.bbtnViewDeletedRows.Caption = String.Format("View {0} Deleted Items", loBO.Count);
                        this.bbtnViewDeletedRows.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    }
                    else
                    {
                        this.bbtnViewDeletedRows.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    }
                }

                using (DataAuditsBO loDABO = new DataAuditsBO())
                {
                    loDABO.FillByRecordPKAndTableName(this.internetSalesBO1.is_PK, this.internetSalesBO1.TableName);
                    if (loDABO.Count > 0)
                    {
                        this.bbtnViewAudits.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                    }
                    else
                    {
                        this.bbtnViewAudits.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                    }
                }

            }
            else
            {
                this.bbtnViewDeletedRows.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
                this.bbtnViewAudits.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            }
        }
 
        private void DisplayUnboundData()
        {
            this.DisplayDates();
            this.DisplayToolBarButtons();
        }

        private bool DoesRecordExistsLocationPKAndMonthDate(int locationPK, DateTime monthDate)
        {            
            using (InternetSalesBO loBO = new InternetSalesBO())
            {
                DateTime loFirstDayOfMonth = new DateTime(monthDate.Year, monthDate.Month, 1);

                loBO.FillByLocationPKAndMonthDate(locationPK, loFirstDayOfMonth);
                if (loBO.Count > 0)
                {
                    using (LocationsBO loLocBO = new LocationsBO())
                    {
                        loLocBO.FillByPrimaryKey(locationPK);
                        string loMsg = string.Format("Internet Sales entry exists for '{0}' for the month of {1:y}", loLocBO.loc_Description, loFirstDayOfMonth);
                        DevExpress.XtraEditors.XtraMessageBox.Show(loMsg, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return true;
                    }
                }
            }
            return false;
        }

        private void EditRecord()
        {
            if (this.internetSalesBO1.Count > 0)
            {

                if (this.IsEditingNotPermitted())
                    return;

                // Place BO in edit state
                this.internetSalesBO1.Edit();

                // Before editing make a copy of the current details records for later use 
                this._InternetSalesDetailsBO_Original.CopyDataFrom(this.internetSalesDetailsBO1, MicroFour.StrataFrame.Business.BusinessCloneDataType.ClearAndFillFromCompleteTable);
            }
        }

        private bool IsEditingNotPermitted()
        {
            // Determine if user has RBS permissions to edit
            if (GlobalMethods.ValidatePermission("Internet MTD Report Locked Month Dates Edit", false))
                return false;

            using (InternetSalesLockedMonthDatesBO loBO = new InternetSalesLockedMonthDatesBO())
            {
                loBO.FillAll();
                foreach (InternetSalesLockedMonthDatesBO loBOItem in loBO.GetEnumerable())
                {
                    if (loBOItem.islmd_MonthDate == (DateTime)this.dte_is_MonthDate.EditValue)
                    {
                        if (loBOItem.islmd_IsLocked)
                        {
                            string loMsg = string.Format("Editing is not permitted. This month has been locked by the system administrator.");
                            DevExpress.XtraEditors.XtraMessageBox.Show(loMsg, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        }
                        return loBOItem.islmd_IsLocked;
                    }
                }

            }
            return false;
        }

        private void EnableDates()
        {
            //this.dte_is_MonthDate.Enabled = true;
        }

        public void FillByPrimaryKeyValueAndSetCalculationDateRange(int primaryKeyValue, DateTime startDateValue, DateTime endDateValue)
        {
            // Attempt to fill the BO
            //this.internetSalesBO1.FillByPrimaryKey(primaryKeyValue);
            this.bedtStartDate.EditValue = startDateValue;
            this.bedtEndDate.EditValue = endDateValue;
            this.internetSalesBO1.FillByPrimaryKeyAndSetCalculationDateRange(primaryKeyValue, startDateValue, endDateValue);
        }

        private int GetLocation()
        {
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                if (loLocBO.Count == 1)
                {
                    return loLocBO.loc_PK;
                }
                else if (loLocBO.Count > 1)
                {
                    using (LocationSelectionDialog loDlg = new LocationSelectionDialog())
                    {
                        loDlg.ShowDialog();
                        if (loDlg.DialogResult == DialogResult.OK)
                        {
                            return loDlg.LocationPK;
                        }
                        else
                        {
                            return 0;
                        }
                    }
                }
                else
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("User has not been given permissions to any locations.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return 0;
                }
            }
        }

        public void Init()
        {
            _isFormLoading = false;

            // Refill these global BOs to reflect any changes made to the notification records.
            //Methods.LoadGlobalBOs();

            this.InitGridControl();

            // Determine if user has RBS permissions to edit header information
            if (GlobalMethods.ValidatePermission("Internet MTD Report Header Edit", false))
            {
                this.pnlHeader.Enabled = true;
            }
            else
            {
                this.pnlHeader.Enabled = false;
            }


            // Instantiate the Locations BO class
            using (LocationsBO loLocationBO = new LocationsBO())
            {
                // Attempt to fill the BO with records
                loLocationBO.FillByUserPermissions();

                // Setup the Carrier combo box to display the venues
                this.is_loc_PK_ComboBox.DisplayMember = LocationsBO.LocationsBOFieldNames.loc_Description.ToString();
                this.is_loc_PK_ComboBox.ValueMember = LocationsBO.LocationsBOFieldNames.loc_PK.ToString();
                this.is_loc_PK_ComboBox.DataSource = loLocationBO.CurrentDataTable;
            }

            using (DatabaseTablesFieldsValuesBO loBO = new DatabaseTablesFieldsValuesBO())
            {
                loBO.FillByFieldName(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_NewUsedVehicle_dtfv_PK.ToString());
                if (loBO.Count > 0)
                {
                    this.repositoryItemLookUpEditNewUsed.DataSource = loBO.CurrentDataTable;
                    this.repositoryItemLookUpEditNewUsed.DropDownRows = loBO.Count;
                }
            }

            using (DatabaseTablesFieldsValuesBO loBO = new DatabaseTablesFieldsValuesBO())
            {
                loBO.FillByFieldName(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ADPSalesStatus_dtfv_PK.ToString());
                if (loBO.Count > 0)
                {
                    this.repositoryItemLookUpEditADPSalesStatuses.DataSource = loBO.CurrentDataTable;
                    this.repositoryItemLookUpEditADPSalesStatuses.DropDownRows = loBO.Count;
                }
            }

            using (DatabaseTablesFieldsValuesBO loBO = new DatabaseTablesFieldsValuesBO())
            {
                //if (GlobalMethods.ValidatePermission("Internet MTD Report Details Select Approved Edit", false))
                //{
                loBO.FillByFieldName(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString());
                if (loBO.Count > 0)
                {
                    this.repositoryItemLookUpEditApprovalStatuses.DataSource = loBO.CurrentDataTable;
                    this.repositoryItemLookUpEditApprovalStatuses.DropDownRows = loBO.Count;
                }
                //}
                //else
                //{
                //    loBO.FillByFieldNameAndByBooleanFieldValue(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString(),
                //                     DatabaseTablesFieldsValuesBO.DatabaseTablesFieldsValuesBOFieldNames.dtfv_IsRBSPermission.ToString(), 
                //                     false);
                //    if (loBO.Count > 0)
                //    {
                //        this.repositoryItemLookUpEditApprovalStatuses.DataSource = loBO.CurrentDataTable;
                //        this.repositoryItemLookUpEditApprovalStatuses.DropDownRows = loBO.Count;
                //    }
                //}  
            }

            using (DatabaseTablesFieldsValuesBO loBO = new DatabaseTablesFieldsValuesBO())
            {
                loBO.FillByFieldName(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_SourceType_dtfv_PK.ToString());
                if (loBO.Count > 0)
                {
                    this.repositoryItemLookUpEditSourceTypes.DataSource = loBO.CurrentDataTable;
                    this.repositoryItemLookUpEditSourceTypes.DropDownRows = loBO.Count;
                }
            }

            using (SFSUsersViewBO loUserBO = new SFSUsersViewBO())
            {
                loUserBO.FillAll();
                if (loUserBO.Count > 0)
                {
                    this.repositoryItemLookUpEditUsers.DataSource = loUserBO.CurrentDataTable;
                    //this.repositoryItemLookUpEditNewUsed.DropDownRows = loBO.Count;
                }
            }

            this._DatabaseTablesFieldsValuesBO.FillByFieldName(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString());

            //this.SetFormControlsReadOnlyState();
            this.SetFormControlsEditingState(false);

        }

        private void DisableGridAutoSelect()
        {
            // Configure grid control not to auto select the first row
            this.gridViewDetails.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridViewDetails.OptionsSelection.EnableAppearanceFocusedRow = false;
            this.gridViewDetails.OptionsSelection.EnableAppearanceHideSelection = true;
            this.gridViewDetails.OptionsSelection.MultiSelect = true;
        }

        private void EnableGridAutoSelect()
        {
            this.gridViewDetails.OptionsSelection.EnableAppearanceFocusedCell = true;
            this.gridViewDetails.OptionsSelection.EnableAppearanceFocusedRow = true;
            this.gridViewDetails.OptionsSelection.EnableAppearanceHideSelection = false;
            this.gridViewDetails.OptionsSelection.MultiSelect = false;
        }

        private void InitGridControl()
        {
            // Increase the column to accomodate the row number
            this.gridViewDetails.IndicatorWidth = 35;

            this.gridViewDetails.OptionsView.ShowAutoFilterRow = true;

            //this.DisableGridAutoSelect();

            // Initialize the View's properties
            this.gridViewDetails.OptionsCustomization.AllowColumnMoving = false;
            this.gridViewDetails.OptionsCustomization.AllowColumnResizing = true;
            this.gridViewDetails.OptionsCustomization.AllowRowSizing = true;
            this.gridViewDetails.OptionsCustomization.AllowSort = false;

            this.bbtnShowGridAuditColumns.Caption = "Show Grid Audit Columns";
            this.colisd_CreatedAt.Visible = false;
            this.colisd_CreatedBy_us_PK.Visible = false;
            this.colisd_AuditCount_CustomField.Visible = false;
            this.colisd_PK.Visible = false;
            this.colisd_ModifiedAt.Visible = false;
            this.colisd_ModifiedBy_us_PK.Visible = false;
            this.colisd_RowVersion.Visible = false;

            //this.gridViewDetails.OptionsView.RowAutoHeight = true;
            this.gridViewDetails.OptionsView.ShowGroupPanel = false;

            // Determine if user has RBS permissions to edit column
            //if (GlobalMethods.ValidatePermission("Internet MTD Report Details Approval Column Edit", false))
            //{
                this.colisd_ApprovalStatus_dtfv_PK.OptionsColumn.ReadOnly = false;
            //}
            //else
            //{
            //    this.colisd_ApprovalStatus_dtfv_PK.OptionsColumn.ReadOnly = true;
            //}

            // Determine if user has RBS permissions to delete a record
            if (GlobalMethods.ValidatePermission("Internet MTD Report Details Delete", false))
            {
                this.colisd_DeleteIcon.Visible = true;
                //this.gridViewDetails.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;
            }
            else
            {
                this.colisd_DeleteIcon.Visible = false;
                //this.gridViewDetails.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            }

       }

        public bool IsBODirty()
        {
            return this.internetSalesBO1.IsDirty;
        }

        private bool IsApprovalStatusSelectionPermitted(int statusPK)
        {
            foreach (DatabaseTablesFieldsValuesBO loBOItem in this._DatabaseTablesFieldsValuesBO.GetEnumerable())
            {
                Console.WriteLine("{0}  {1}  {2}", statusPK, loBOItem.dtfv_PK, loBOItem.dtfv_IsRBSPermission);
                if (statusPK.Equals(loBOItem.dtfv_PK))
                {
                    if (loBOItem.dtfv_IsRBSPermission == true)
                    {
                        // Determine if user has RBS permissions to edit column
                        if (GlobalMethods.ValidatePermission("Internet MTD Report Details Select Approved Edit", false))
                        {
                            return true;
                        }
                        else
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show(string.Format("You don't have permissions to select {0}.", loBOItem.dtfv_Description), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        private void NewRecord()
        {
            // Set by the BO_EditingStateChanged event handler
            //this._IsNewRecord = true;

            int loLocationPK = this.GetLocation();
            if(loLocationPK == 0)
                return;

            DateTime loDateValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            //if (this.dte_Test.EditValue == null)
            //    loDateValue = DateTime.Now;
            //else
            //    loDateValue = (DateTime)this.dte_Test.EditValue;

            if (this.DoesRecordExistsLocationPKAndMonthDate(loLocationPK, DateTime.Now))
                 return;

            // Place BO in adding state
            this.internetSalesBO1.Add();

            this.internetSalesBO1.is_loc_PK = loLocationPK;
            this.internetSalesBO1.is_MonthDate = loDateValue;
            this.dte_is_MonthDate.EditValue =  loDateValue;

            int loLastDayOfMonth = DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month);
            this.bedtStartDate.EditValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            this.bedtEndDate.EditValue = new DateTime(DateTime.Now.Year, DateTime.Now.Month, loLastDayOfMonth);


        }

        private void SaveDates(bool isUndo)
        {

            DateTime loNullDate = new DateTime(1800, 1, 1);

            if (isUndo)
            {
                // Show date
                if (this.internetSalesBO1.is_MonthDate == loNullDate)
                {
                    this.dte_is_MonthDate.EditValue = null;
                }
                else
                {
                    this.dte_is_MonthDate.EditValue = this.internetSalesBO1.is_MonthDate;
                }

            }
            else
            {
                this.internetSalesBO1.is_MonthDate = (this.dte_is_MonthDate.EditValue == null ? loNullDate : (DateTime)this.dte_is_MonthDate.EditValue);
            }
        }

        public bool SaveRecord()
        {

            this.gridViewDetails.CloseEditor();

            // Determine if bo has records
            if (this.internetSalesBO1.Count > 0)
            {
                
                // Forces any currently edited date controls to update 
                // Forces the data bound details grid to update by moving the focus from them
                // to this control.
                this.txtFocus.Focus();

                // You must save any unbound data before calling SaveAudit and ExecuteSystemNotifications
                SaveUnboundData(false);

                // Validate data before saving to database

                if (ValidateUnboundRequiredFields())
                {

                }

                // Determine if this is a new record
                // (Note: No Email Notification to send)
                if (this.internetSalesBO1.is_PK < 0)
                {
                    //loIsNewRecord = true;

                    // Here assign the foreign key before saving or it will generate a missing foreign key database error for a new record.
                    // Also, assign the project number foreign key here so the notification system knows what the project number is.
                    //.ForeignKey = someKeyValue;
                }

                // Determine if this is NOT a new record

                // Check condition of detail records right before calling Details.Save()
                if (this._IsInvalidRowCellValue)
                {
                    DevExpress.XtraEditors.XtraMessageBox.Show("Unable to save. There is an invalid value in a grid cell. Press [Esc] button to clear the error.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                // Save detail records
                this.internetSalesDetailsBO1.Save();

                //this._IsDiplayingAfterSaveMessages = true;

                // Determine if save was successful
                if (this.internetSalesBO1.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
                {

                    // Refill BO
                    this.internetSalesBO1.FillByPrimaryKey(this.internetSalesBO1.is_PK);

                    return true;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        private void SaveUnboundData(bool isUndo)
        {

            this.SaveDates(isUndo);
            if (isUndo)
            {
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
            this.gridViewDetails.OptionsBehavior.Editable = false;

        }

        private void SetFormControlsEditingState(bool isEdit)
        {
            this.bbtnNew.Enabled = !isEdit;

            // Determine if BO has no records
            if (this.internetSalesBO1.Count == 0)
            {
                //bbtnApprove.Enabled = false;
                this.bbtnEdit.Enabled = false;
                this.gridViewDetails.OptionsBehavior.Editable = false;
                this.bbtnPrintPreview.Enabled = false;
                this.bbtnViewAudits.Enabled = false;
                this.bbtnEmail.Enabled = false;
            }
            else
            {
                //bbtnApprove.Enabled = !isEdit;
                this.bbtnEdit.Enabled = !isEdit;
                this.gridViewDetails.OptionsBehavior.Editable = isEdit;
                this.bbtnPrintPreview.Enabled = !isEdit;
                this.bbtnViewAudits.Enabled = !isEdit;
                this.bbtnEmail.Enabled = !isEdit;
            }
            this.bbtnSave.Enabled = isEdit;
            this.bbtnUndo.Enabled = isEdit;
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

        private void UndoRecord()
        {
            //this._IsUndoingRecord = true;
            this._IsInvalidRowCellValue = false;

            // Determine if bo has records
            if (this.internetSalesBO1.Count > 0)
            {
                this.internetSalesDetailsBO1.Undo(MicroFour.StrataFrame.Business.BusinessUndoType.AllRows);
                this.internetSalesBO1.Undo(MicroFour.StrataFrame.Business.BusinessUndoType.CurrentRowOnly);

                //ClearDates();
                //SetFormControlsEditState(false);
                if (this.internetSalesDetailsBO1.IsDirty) MessageBox.Show("Warning! Details is dirty.  Method: Undo Button Click()");
                if (this.internetSalesBO1.IsDirty) MessageBox.Show("Warning! Header is dirty. Method: Undo Button Click()");

                if (internetSalesBO1.Count == 1)
                {
                    this.internetSalesDetailsBO1.FillByParentPrimaryKey(this.internetSalesBO1.is_PK);
                }
            }

            this.gridViewDetails.ClearColumnErrors();

        }

        public bool ValidateUnboundRequiredFields()
        {
            return true;
        }

        #endregion

        #region BO Event Handlers

        private void internetSalesBO1_AfterSave(MicroFour.StrataFrame.Data.AfterSaveUndoEventArgs e)
        {
            // Raise event
            BOEventArgs loArgs = new BOEventArgs(this.internetSalesBO1.is_PK);
            this.OnBOSaved(this, loArgs);
        }

        private void internetSalesBO1_AfterUndo(MicroFour.StrataFrame.Data.AfterSaveUndoEventArgs e)
        {
            //this._IsUndoingRecord = false;
        }

        private void internetSalesBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            if (this._IsInvalidRowCellValue)
            {
                //MessageBox.Show("Unable to save. This is an invalid value in one of the grid cells.");
                //DevExpress.XtraEditors.XtraMessageBox.Show("Unable to save. There is an invalid value in a grid cell.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
                return;
            }
            
            // Determine if this is an existing record.
            if (this.internetSalesBO1.is_PK > 0)
            {
                internetSalesBO1.SaveAudit(internetSalesBO1.is_PK);
            }
        }

        private void internetSalesBO1_BeforeUndo(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            SaveUnboundData(true);

            this.OnBOUndo(this, new System.EventArgs());
            //dxErrorProvider.ClearErrors();
        }

        private void internetSalesBO1_EditingStateChanged(MicroFour.StrataFrame.Business.EditingStateChangedEventArgs e)
        {
            switch (e.EditingState)
            {
                case MicroFour.StrataFrame.Business.BusinessEditingState.Adding:

                    this.gridViewDetails.OptionsView.NewItemRowPosition = NewItemRowPosition.Bottom;
                    //this.gridViewDetails.OptionsView.ShowAutoFilterRow = false;
                    this.gridViewDetails.OptionsBehavior.ReadOnly = false;

                    // Set the enable state of unbound data controls
                    this.SetUnboundDataControlsEnableState(true);

                    // Set form control enable state
                    this.SetFormControlsEditingState(true);

                    // Clear Details
                    this.internetSalesDetailsBO1.FillByParentPrimaryKey(0);

                    // Display an unbound control with data
                    this.DisplayUnboundData();

                    //this.SetPayrollDate();

                    //this.btnSalesPeopleSearch.Enabled = true;

                    this.OnBOEditing(this, new System.EventArgs());

                    this.EnableGridAutoSelect();

                    break;

                case MicroFour.StrataFrame.Business.BusinessEditingState.Editing:

                    this.gridViewDetails.OptionsView.NewItemRowPosition = NewItemRowPosition.Bottom;
                    //this.gridViewDetails.OptionsView.ShowAutoFilterRow = false;
                    this.gridViewDetails.OptionsBehavior.ReadOnly = false;

                    this.SetUnboundDataControlsEnableState(true);

                    // Set form control enable state
                    this.SetFormControlsEditingState(true);

                    this.OnBOEditing(this, new System.EventArgs());

                    //this.btnSalesPeopleSearch.Enabled = true;

                    //this.IsDirty = true;
                    //this._IsEditing = true;
                    //this._IsNewRecord = false;

                    this.EnableGridAutoSelect();


                    break;

                default:  //Idle state

                    this.gridViewDetails.OptionsView.NewItemRowPosition = NewItemRowPosition.None;
                    //this.gridViewDetails.OptionsView.ShowAutoFilterRow = false;
                    this.gridViewDetails.OptionsBehavior.ReadOnly = true;

                    this.SetUnboundDataControlsEnableState(false);

                    // Set form control enable state
                    this.SetFormControlsEditingState(false);

                    //this.btnSalesPeopleSearch.Enabled = false;

                    this.DisplayToolBarButtons();

                    // Display an unbound control with data
                    this.DisplayUnboundData();

                    this.DisableGridAutoSelect();


                    break;
            }
        }

        private void internetSalesBO1_Navigated(MicroFour.StrataFrame.Business.NavigatedEventArgs e)
        {
            // Determine if this is a new record then abort
            if (this.internetSalesBO1.Count == 0) return;
            if (this.internetSalesBO1.is_PK < 0) return;

            // Determine if the the form is loading
            if (this._isFormLoading)
            {
                // Reset variable and return.
                this._isFormLoading = false;
                return;
            }

            // Fill Details BO
            this.internetSalesDetailsBO1.FillByParentPrimaryKey(this.internetSalesBO1.is_PK);
        }

        private void internetSalesDetailsBO1_BeforeDelete(MicroFour.StrataFrame.Business.BeforeDeleteEventArgs e)
        {
            //// Disable the showing of the delete confirmation by setting AutoShowDeleteConfirmation to false on Parent form
            //object loPK = e.BusinessObject.CurrentRow[InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_PK.ToString()];
            //if (loPK != null)
            //{
            //    if (DevExpress.XtraEditors.XtraMessageBox.Show("Do you wish to delete record?", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            //    {
            //        //MessageBox.Show("projectsShipListsDetailsBO1_BeforeDelete...");
            //        this.internetSalesDetailsBO1.SaveDataToDeletedTable((int)loPK, 0, this.internetSalesBO1.is_PK);
            //        this._IsInvalidRowCellValue = false;
            //        //this._IsDetailDirty = true;
            //    }
            //    else
            //    {
            //        // Tells the BO not to delete the record.
            //        e.Cancel = true;
            //    }
            //}
            //else
            //{
            //    // Tells the BO not to delete the record.
            //    e.Cancel = true;
            //}
        }

        private void internetSalesDetailsBO1_AfterSave(MicroFour.StrataFrame.Data.AfterSaveUndoEventArgs e)
        {
            // Raise event
            BOEventArgs loArgs = new BOEventArgs(this.internetSalesBO1.is_PK);
            this.OnBOSaved(this, loArgs);

        }

        private void internetSalesDetailsBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            // Determine if the changes were made to the details. If so then clear the approval fields and save audit.
            if (this.internetSalesDetailsBO1.IsDirtyByBOComparison(this._InternetSalesDetailsBO_Original, this.internetSalesDetailsBO1))
            {
                // Save changes to Auditing table
                this.internetSalesDetailsBO1.SaveAuditByBOComparison(this._InternetSalesDetailsBO_Original, this.internetSalesDetailsBO1);
            }
        }
        
        #endregion

        #region Event Handlers

        private void bbtnEdit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.EditRecord();
        }

        private void bbtnFillHeaderByDateRange_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (this.internetSalesBO1.IsEmpty)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("You must select a record from the grid before applying the date filter.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.internetSalesBO1.FillByPrimaryKeyAndSetCalculationDateRange(this.internetSalesBO1.is_PK, (DateTime)this.bedtStartDate.EditValue, (DateTime)this.bedtEndDate.EditValue);
        }

        private void bbtnPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.gridControlDetails.ShowPrintPreview();
        }

        private void bbtnNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.NewRecord();
        }

        private void bbtnSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.SaveRecord();
        }

        private void bbtnShowGridAutoFilterRow_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (this.gridViewDetails.OptionsView.ShowAutoFilterRow)
            {
                this.gridViewDetails.OptionsView.ShowAutoFilterRow = false;
                this.bbtnShowGridAutoFilterRow.Caption = "Show Grid Columns Filter Row";
                this.gridViewDetails.ActiveFilter.Clear();
            }
            else
            {
                this.gridViewDetails.OptionsView.ShowAutoFilterRow = true;
                this.bbtnShowGridAutoFilterRow.Caption = "Hide Grid Columns Filter Row";
            }
        }

        private void bbtnShowGridAuditColumns_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (this.colisd_CreatedAt.Visible)
            {
                this.bbtnShowGridAuditColumns.Caption = "Show Grid Audit Columns";
                this.colisd_PK.Visible = false;
                this.colisd_RowVersion.Visible = false;
                this.colisd_CreatedAt.Visible = false;
                this.colisd_CreatedBy_us_PK.Visible = false;
                this.colisd_AuditCount_CustomField.Visible = false;
                this.colisd_ModifiedAt.Visible = false;
                this.colisd_ModifiedBy_us_PK.Visible = false;
            }
            else
            {
                this.bbtnShowGridAuditColumns.Caption = "Hide Grid Audit Columns";
                this.colisd_AuditCount_CustomField.VisibleIndex = 24;
                this.colisd_ModifiedBy_us_PK.VisibleIndex = 25;
                this.colisd_ModifiedAt.VisibleIndex = 26;
                this.colisd_CreatedBy_us_PK.VisibleIndex = 27;
                this.colisd_CreatedAt.VisibleIndex = 28;
                this.colisd_RowVersion.VisibleIndex = 29;
                this.colisd_PK.VisibleIndex = 30;
            }
        }

        private void bbtnUndo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.UndoRecord();
        }

        private void bbtnViewAudits_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if the BO has records
            if (this.internetSalesBO1.Count > 0)
            {
                // Instantiate and show the form
                using (DataAuditsHistoryForm loDlg = new DataAuditsHistoryForm(this.internetSalesBO1.is_PK, this.internetSalesBO1.TableName))
                {
                    loDlg.ShowDialog();
                }
            }
        }

        private void bbtnViewDeletedRows_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if the BO has records
            if (this.internetSalesBO1.Count > 0)
            {
                // Instantiate and show the form
                using (DataDeletedHistoryForm loDlg = new DataDeletedHistoryForm(this.internetSalesBO1.is_PK, this.internetSalesDetailsBO1.TableName))
                {
                    loDlg.ShowDialog();
                }
            }
        }

        private void gridViewDetails_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            // Establish locals
            GridView loView = sender as GridView;

            if (e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ADPSalesStatus_dtfv_PK.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_BackEndAmount.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_CustomerFirstName.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_CustomerLastName.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_Date.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_DealNumber.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_FrontEndAmount.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_NewUsedVehicle_dtfv_PK.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_Notes.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_RollsAmount.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_SalesPerson.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_SourceType_dtfv_PK.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_Source.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_VehicleMake.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_VehicleModel.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_VehicleStockNumber.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_VehicleTrade.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_VehicleYear.ToString())
            {
                GridColumn loModifiedAtCol = loView.Columns[InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ModifiedAt.ToString()];
                GridColumn loModifiedByUserCol = loView.Columns[InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ModifiedBy_us_PK.ToString()];

                // Update modified fields when data row is changed
                loView.SetRowCellValue(e.RowHandle, loModifiedAtCol, DateTime.Now);
                loView.SetRowCellValue(e.RowHandle, loModifiedByUserCol, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);
            }
        }

        private void gridViewDetails_CustomDrawCell(object sender, DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs e)
        {
            if (e.Column.FieldName.Equals("isd_DeleteIcon") == false)
                return;

            if (e.RowHandle == GridControl.AutoFilterRowHandle || e.RowHandle == GridControl.NewItemRowHandle)
                return;

            e.Graphics.DrawImageUnscaled(Properties.Resources.delete2, e.Bounds);

            e.Handled = true;
        }

        private void gridViewDetails_CustomDrawFooterCell(object sender, FooterCellCustomDrawEventArgs e)
        {

            if (e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_FrontEndAmount.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_BackEndAmount.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_RollsAmount.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_GrossCommissionAmount.ToString() ||
                e.Column.FieldName == "isd_GrossTotal_CustomField" ||
                e.Column.FieldName == "isd_FrontBackEndTotal_CustomField" ||
                e.Column.FieldName == "isd_NetCommissionTotal_CustomField")
            {
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                decimal loColSummary = GlobalMethods.ParseMoneyString(e.Column.SummaryText);
                {
                    if (e.Column.SummaryText.Contains("("))
                    {
                        loColSummary *= -1;
                    }
                    if (loColSummary < 0)
                    {
                        e.Appearance.ForeColor = Color.IndianRed;
                    }
                }
            }
        }

        private void gridViewDetails_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            int loRowCount;
            GridView view = (GridView)sender;
            //Check whether the indicator cell belongs to a data row
            if (e.Info.IsRowIndicator && e.RowHandle >= 0)
            {
                loRowCount = e.RowHandle + 1;
                e.Info.DisplayText = loRowCount.ToString(); //"Row " + e.RowHandle.ToString();
            }
        }

        private void gridViewDetails_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            GridView loView = sender as GridView;
            
            // Determine what column was clicked
            if (e.Column.FieldName == "isd_AuditCount_CustomField")
            {
                // Get selected record key from grid and show changes
                object loPK = loView.GetRowCellValue(loView.FocusedRowHandle, InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_PK.ToString());
                if (loPK != null)
                {
                    // Instantiate and show the form
                    using (DataAuditsHistoryForm dlg = new DataAuditsHistoryForm((int)loPK, this.internetSalesDetailsBO1.TableName))
                    {
                        dlg.ShowDialog();
                    }
                }
            }

            // Determine what column was clicked
            if (e.Column.FieldName == "isd_DeleteIcon")
            {
                object loPK = loView.GetRowCellValue(loView.FocusedRowHandle, InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_PK.ToString());
                if (loPK != null)
                {
                    this.DeleteRecord((int)loPK);
                }
            }
        }

        private void gridViewDetails_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            GridView loView = sender as GridView;

            if (e.RowHandle == GridControl.AutoFilterRowHandle) 
                return;
 
            decimal loColValDecimal;

            if (loView.RowCount == 0) return;

            if (e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_BackEndAmount.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_FrontEndAmount.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_RollsAmount.ToString() ||
                e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_GrossCommissionAmount.ToString() ||
                e.Column.FieldName == "isd_GrossTotal_CustomField" ||
                e.Column.FieldName == "isd_FrontBackEndTotal_CustomField" ||
                e.Column.FieldName == "isd_NetCommissionTotal_CustomField")
            {
                //loColValObj = loView.GetRowCellValue(e.RowHandle, e.Column.FieldName);
                if (e.CellValue != null)
                {
                    loColValDecimal = Convert.ToDecimal(e.CellValue);
                    if (loColValDecimal < 0)
                        e.Appearance.ForeColor = Color.Red;
                }
            }

            if (e.Column.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_Date.ToString())
            {
                if (e.CellValue != null)
                {
                    DateTime loSalesDate = (DateTime)e.CellValue;

                    if (this.internetSalesBO1.is_MonthDate == null)
                    {
                        Console.Write("MonthDate is null. Method: gridViewDetails_RowCellStyle()");
                        return;
                    }

                    if ((loSalesDate.Month != this.internetSalesBO1.is_MonthDate.Month) || (loSalesDate.Year != this.internetSalesBO1.is_MonthDate.Year))
                    {
                        e.Appearance.BackColor = Color.IndianRed;
                    }
                }
            }

            //if (GlobalMethods.ValidatePermission("Internet MTD Report Details Select Approved Edit", false))
            //{
            //    loBO.FillByFieldName(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString());
            //    if (loBO.Count > 0)
            //    {
            //        this.repositoryItemLookUpEditApprovalStatuses.DataSource = loBO.CurrentDataTable;
            //        this.repositoryItemLookUpEditApprovalStatuses.DropDownRows = loBO.Count;
            //    }
            //}
        }

        private void gridViewDetails_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            // This Event validates the whole row
            
            GridView loView = sender as GridView;

            // Determine if this is a new row and the Sale Date is invalid
            if (e.RowHandle == GridControl.NewItemRowHandle)
            {
                DateTime loNullDate = new DateTime(1800, 1, 1);
                GridColumn loSaleDateCol = loView.Columns[InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_Date.ToString()];

                object loValue = loView.GetRowCellValue(e.RowHandle, loSaleDateCol);
                if (loValue == null)
                {
                    this._IsInvalidRowCellValue = true;
                    e.ErrorText = "The date is blank.";
                    loView.SetColumnError(loView.FocusedColumn, "The date is blank. Press [Esc] button to clear the error.");
                    e.Valid = false;
                }
                else if ((DateTime)loValue == loNullDate)
                {
                    this._IsInvalidRowCellValue = true;
                    e.ErrorText = "The date is for the wrong month.";
                    loView.SetColumnError(loView.FocusedColumn, "The date is for the wrong month. Press [Esc] button to clear the error.");
                    e.Valid = false;
                }
                else
                {
                    this._IsInvalidRowCellValue = false;
                }

            }
 
        }

        private void gridViewDetails_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            GridView loView = sender as GridView;

            // Determine if user is in the AutoFilterRow
            if (loView.FocusedRowHandle == GridControl.AutoFilterRowHandle)
                return;

            if (loView.FocusedColumn.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString())
            {
                if (e.Value != null)
                {
                    int loStatusPK = (int)e.Value;
                    if (this.IsApprovalStatusSelectionPermitted(loStatusPK))
                        e.Value = true;
                    else
                    {
                         loView.SetRowCellValue(loView.FocusedRowHandle, loView.FocusedColumn, 0);
                         e.Valid = false;
                         return;
                    }
                }
            }


            if (loView.FocusedColumn.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_DealNumber.ToString())
            {
                using (InternetSalesDetailsViewBO loDetailsBO = new InternetSalesDetailsViewBO())
                {

                    // Get the currently edited value 
                    if (e.Value == null)
                    {
                        this._IsInvalidRowCellValue = false;
                        loView.ClearColumnErrors();
                        e.Valid = false;
                        return;
                    }

                    // Get the currently edited value 
                    if (e.Value != null)
                    {
                        if (this._InternetDealNumbersList.Contains(e.Value.ToString()))
                        {
                            this._IsInvalidRowCellValue = true;
                            // Set errors with specific descriptions for the column
                            string loErrMsg = string.Format("This deal number '{0}' has been previously used.", e.Value.ToString());
                            e.ErrorText = loErrMsg;
                            loView.SetColumnError(loView.FocusedColumn, loErrMsg);
                            e.Valid = false;
                            return;
                        }
                        
                        loDetailsBO.FillByDealNumberAndIsIncludedInSalesTotals(e.Value.ToString());
                        if (loDetailsBO.Count > 0)
                        {
                            this._IsInvalidRowCellValue = true;
                            // Set errors with specific descriptions for the column
                            string loErrMsg = string.Format("This deal number '{0}' was already approved on {1} for {2}.", loDetailsBO.isd_DealNumber, loDetailsBO.isd_Date.ToShortDateString(), loDetailsBO.isd_is_loc_Description);
                            e.ErrorText = loErrMsg;
                            loView.SetColumnError(loView.FocusedColumn, loErrMsg);
                            e.Valid = false;
                        }
                        else
                        {
                            this._InternetDealNumbersList.Add(e.Value.ToString());
                            this._IsInvalidRowCellValue = false;
                            loView.ClearColumnErrors();
                        }
                    }
                }
            }

            if (loView.FocusedColumn.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_Date.ToString())
            {
                //Get the currently edited value 
                if (e.Value == null)
                {
                    this._IsInvalidRowCellValue = true;
                    loView.ClearColumnErrors();
                    e.Valid = false;
                    return;
                }

                DateTime loSalesDate = (DateTime)e.Value;
                if ((loSalesDate.Month != this.internetSalesBO1.is_MonthDate.Month) || (loSalesDate.Year != this.internetSalesBO1.is_MonthDate.Year))
                {
                    this._IsInvalidRowCellValue = true;
                    // Set errors with specific descriptions for the column
                    e.ErrorText = "The date is for the wrong month.";
                    loView.SetColumnError(loView.FocusedColumn, "The date is for the wrong month.");
                    e.Valid = false;
                }
                else
                {
                    this._IsInvalidRowCellValue = false;
                    loView.ClearColumnErrors();
                }
            }

            // Check for null (blank) value in cell and display an error in cell
            if (loView.FocusedColumn.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_BackEndAmount.ToString() ||
                loView.FocusedColumn.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_FrontEndAmount.ToString() ||
                loView.FocusedColumn.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_RollsAmount.ToString() ||
                loView.FocusedColumn.FieldName == InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_GrossCommissionAmount.ToString() ||
                loView.FocusedColumn.FieldName == "isd_GrossTotal_CustomField" ||
                loView.FocusedColumn.FieldName == "isd_FrontBackEndTotal_CustomField" ||
                loView.FocusedColumn.FieldName == "isd_NetCommissionTotal_CustomField")
            {
                if (e.Value == null)
                {
                    e.Valid = false;
                }
            }
        }

        private void gridViewDetails_KeyDown(object sender, KeyEventArgs e)
        {
            // Reset the flag to false when user press ESC button to undo entries
            if (e.KeyCode == Keys.Escape)
            {
                this._IsInvalidRowCellValue = false;
            }
        }

        private void gridViewDetails_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            //if (e.PrevFocusedRowHandle == GridControl.NewItemRowHandle)
            //{
            //    GridColumn loSaleDateCol = gridViewDetails.Columns[InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_Date.ToString()];

            //    object loValue = gridViewDetails.GetRowCellValue(e.PrevFocusedRowHandle, loSaleDateCol);
            //    if (loValue != null)
            //        MessageBox.Show(string.Format("Previous Row was new row Date {0}",  loValue));
            //    else
            //        MessageBox.Show(string.Format("Previous Row was new row Date is null"));

            //}
        }

        private void gridViewDetails_InvalidRowException(object sender, DevExpress.XtraGrid.Views.Base.InvalidRowExceptionEventArgs e)
        {
            //Do not perform any default action.
            //The default action is showing the dialog box asking, "Do want to correct the value?" message.
            e.ExceptionMode = DevExpress.XtraEditors.Controls.ExceptionMode.NoAction;

            //Show the message with the error text specified 
            //MessageBox.Show(e.ErrorText);
        }

        // This event fires when e.Value is set to false in the ValidatingEditor event            
        private void gridViewDetails_InvalidValueException(object sender, DevExpress.XtraEditors.Controls.InvalidValueExceptionEventArgs e)
        {
            ////Do not perform any default action
            e.ExceptionMode = DevExpress.XtraEditors.Controls.ExceptionMode.NoAction;
            //////Show the message with the error text specified 
            //MessageBox.Show(e.ErrorText);

            //this._IsInvalidRowCellValue = false;
        }

        private void gridViewDetails_RowStyle(object sender, RowStyleEventArgs e)
        {
            if (e.RowHandle >= 0)
            {
                GridView View = sender as GridView;
                string status = View.GetRowCellDisplayText(e.RowHandle, View.Columns[InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ApprovalStatus_dtfv_PK.ToString()]);
                foreach (DatabaseTablesFieldsValuesBO loBOItem in this._DatabaseTablesFieldsValuesBO.GetEnumerable())
                {
                    Console.WriteLine("{0}  {1}  {2}", status, loBOItem.dtfv_Description, loBOItem.dtfv_IsWarning);
                    if (status.Equals(loBOItem.dtfv_Description) && loBOItem.dtfv_IsIncludedInSalesTotals == false)
                    {
                        e.Appearance.BackColor = Color.MistyRose;
                    }
                    else if (status.Equals(loBOItem.dtfv_Description) && loBOItem.dtfv_IsWarning == true)
                    {
                        e.Appearance.BackColor = Color.LightGoldenrodYellow;
                    }
                }
            }
        }

        private void repositoryItemLookUpEditADPSalesStatuses_KeyDown(object sender, KeyEventArgs e)
        {
            // Set the Properties.TextEditStyle = DisableTextEditor
            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                if (this.gridViewDetails.RowCount > 0)
                {
                    this.gridViewDetails.SetFocusedRowCellValue(this.gridViewDetails.FocusedColumn, 0);
                }
            }
        }

        private void repositoryItemLookUpEditApprovalStatuses_KeyDown(object sender, KeyEventArgs e)
        {
            // Set the Properties.TextEditStyle = DisableTextEditor
            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                if (this.gridViewDetails.RowCount > 0)
                {
                    this.gridViewDetails.SetFocusedRowCellValue(this.gridViewDetails.FocusedColumn, 0);
                }
            }
        }

        private void repositoryItemLookUpEditSources_KeyDown(object sender, KeyEventArgs e)
        {
            // Set the Properties.TextEditStyle = DisableTextEditor
            if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back)
            {
                if (this.gridViewDetails.RowCount > 0)
                {
                    this.gridViewDetails.SetFocusedRowCellValue(this.gridViewDetails.FocusedColumn, 0);
                }
            }
        }

        #endregion

        //private void gridControlDetails_EditorKeyDown(object sender, KeyEventArgs e)
        //{
        //    // Set the Properties.TextEditStyle = DisableTextEditor
        //    if (e.KeyCode == Keys.Escape)
        //    {
        //        this._IsInvalidRowCellValue = false;
        //    }
        //}


 




    }
}
