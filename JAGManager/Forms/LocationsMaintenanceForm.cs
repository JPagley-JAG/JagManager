using DevExpress.XtraGrid.Columns;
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
    public partial class LocationsMaintenanceForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public LocationsMaintenanceForm()
        {
            InitializeComponent();
        }

        #region Private Fields

        private int _SelectedLocationPK;
        
        #endregion

        #region Event Handlers

        private void LocationsMaintenanceForm_Load(object sender, EventArgs e)
        {
            if (MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.IsAdministrator)
            {
                grpSysAdminViewOnly.Visible = true;
            }

            // Instantiate the user details view BO class
            using (SFSUsersViewBO loBO = new SFSUsersViewBO())
            {
                // Attempt to fill the BO
                loBO.FillAll();

                // Setup the Created By combo box to display all user names
                this.loc_CreatedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.loc_CreatedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.loc_CreatedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

                // Setup the Modified By combo box to display all user names
                this.loc_ModifiedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.loc_ModifiedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.loc_ModifiedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

            }

            this.locationsBO1.FillAll();
            this.FillGrid();
        }

        private void bbtnEdit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.EditRecord();
        }

        private void bbtnNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.NewRecord();
        }

        private void bbtnSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.SaveRecord();
        }

        private void bbtnUndo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.UndoRecord();
        }

        private void gridViewEmailRecipients_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {

            //this._IsDetailDirty = true;
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {
            if (gridView1.RowCount > 0)
            {
                object loObj = DevExpressMethods.GetGridFocusedRowColumnValue(gridView1, LocationsViewBO.LocationsViewBOFieldNames.loc_PK.ToString());
                if (loObj != null)
                {
                    this.locationsBO1.NavigateToPrimaryKey((int)loObj);
                    this._SelectedLocationPK = (int)loObj;
                }
            }
        }

        private void gridViewEmailRecipients_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            // Establish locals
            GridView loView = sender as GridView;
            GridColumn loModifiedAtCol = loView.Columns[LocationsSalesCompensationEmailRecipientsBO.LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedAt.ToString()];
            GridColumn loModifiedByUserCol = loView.Columns[LocationsSalesCompensationEmailRecipientsBO.LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedBy_us_PK.ToString()];

            // Note: When binding Grid to BO, you modified fields here.
            // Update modified fields when data row is changed
            loView.SetRowCellValue(e.RowHandle, loModifiedAtCol, DateTime.Now);
            loView.SetRowCellValue(e.RowHandle, loModifiedByUserCol, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);

        }


        private void locationsBO1_EditingStateChanged(MicroFour.StrataFrame.Business.EditingStateChangedEventArgs e)
        {
            switch (e.EditingState)
            {
                case MicroFour.StrataFrame.Business.BusinessEditingState.Adding:

                    this.gridControl1.Enabled = false;

                    //this.SetUnboundControlsEnableState(true);

                    // Set form control enable state
                    SetFormControlsEditingState(true);

                    break;

                case MicroFour.StrataFrame.Business.BusinessEditingState.Editing:

                    this.gridControl1.Enabled = false;

                    // Set form control enable state
                    SetFormControlsEditingState(true);

                    break;

                default:  //Idle state

                    this.gridControl1.Enabled = true;

                    // Set form control enable state
                    SetFormControlsEditingState(false);

                    // Display unbound controls with data
                    this.DisplayUnboundData();


                    break;
            }
        }

        private void locationsBO1_AfterSave(MicroFour.StrataFrame.Data.AfterSaveUndoEventArgs e)
        {
            this.FillGrid();
        }

        private void locationsBO1_Navigated(MicroFour.StrataFrame.Business.NavigatedEventArgs e)
        {
            // Determine if this is a new record then abort
            if (this.locationsBO1.Count == 0) return;
            if (this.locationsBO1.loc_PK < 0) return;

            // Determine if the the form is loading
            //if (this._isFormLoading)
            //{
            //    // Reset variable and return.
            //    this._isFormLoading = false;
            //    return;
            //}

            // Fill Details BO
            this.locationsSalesCompensationEmailRecipientsBO1.FillByParentPrimaryKey(this.locationsBO1.loc_PK);

            // Set controls to non editing state
            //this.SetFormControlsEditingState(false);

            //this.DisplayUnboundData();
        }


        #endregion

        #region Methods
        
        private void ClearDates()
        {
            this.dte_sc_CreatedAt.EditValue = null;
            this.dte_sc_ModifiedAt.EditValue = null;
        }

        private void DisplayDates()
        {
            // Determine if the BO is empty
            if (this.locationsBO1.IsEmpty)
            {
                ClearDates();
            }
            else
            {
                DateTime loNullDate = new DateTime(1800, 1, 1, 0, 0, 0);

                // Set the Created At Date control value based on its BO field value
                if (locationsBO1.loc_CreatedAt == loNullDate)
                    this.dte_sc_CreatedAt.EditValue = null;
                else
                    this.dte_sc_CreatedAt.EditValue = locationsBO1.loc_CreatedAt;

                // Set the Modified At Date control value based on its BO field value
                if (locationsBO1.loc_ModifiedAt == loNullDate)
                    this.dte_sc_ModifiedAt.EditValue = null;
                else
                    this.dte_sc_ModifiedAt.EditValue = locationsBO1.loc_ModifiedAt;
            }
        }

        private void DisplayUnboundData()
        {
            this.DisplayDates();
        }

        private void EditRecord()
        {
            if (this.locationsBO1.Count > 0)
            {

                // Place BO in edit state
                this.locationsBO1.Edit();

                // Before editing make a copy of the current details records for later use 
                //this._xxxxDetailsBO_Original.CopyDataFrom(this.xxxDetailsBO1, MicroFour.StrataFrame.Business.BusinessCloneDataType.ClearAndFillFromCompleteTable);
            }
        }

        private void FillGrid()
        {
            this.locationsViewBO1.FillAll();
            gridControl1.DataSource = this.locationsViewBO1.CurrentDataTable;
        }

        private void NewRecord()
        {
            // Set by the BO_EditingStateChanged event handler
            //this._IsNewRecord = true;

            // Clear Details
            this.locationsSalesCompensationEmailRecipientsBO1.FillByParentPrimaryKey(0);

            // Place BO in add state
            this.locationsBO1.Add();

            // Display an unbound control with data
            DisplayUnboundData();

            // Set toolbar buttons
            // Handled in BO_EditingStateChanged Event
            //SetFormControlsEditingState(true);

        }

        private void ResetRowFocus()
        {
            // Reset the focus on the current row after updating the data source by FillGrid().
            // Note: The gridView1.OptionsSelection.MultiSelect must be equal to 'false' for this code
            //       to work right.
            DevExpress.XtraGrid.Columns.GridColumn loCol = gridView1.Columns.ColumnByFieldName(LocationsViewBO.LocationsViewBOFieldNames.loc_PK.ToString());
            gridView1.FocusedRowHandle = gridView1.LocateByValue(0, loCol, this._SelectedLocationPK);
        }

        public bool SaveRecord()
        {

            // Determine if bo has records
            if (this.locationsBO1.Count > 0)
            {
                
                this.gridView1.CloseEditor();
                
                // Forces any currently edited date control to update 
                // Forces the data bound details grid to update by moving the focus from them
                // to this control.
                this.loc_Description_Text.Focus();

                // You must save any unbound data before calling SaveAudit and ExecuteSystemNotifications
                //SaveUnboundData(false);


                // Determine if this is a new record
                // (Note: No Email Notification to send)
                //if (this.locationsBO1.loc_PK < 0)
                //{
                    //loIsNewRecord = true;

                    // Here assign the foreign key before saving or it will generate a missing foreign key database error for a new record.
                    // Also, assign the project number foreign key here so the notification system knows what the project number is.
                    //.ForeignKey = someKeyValue;
                //}

                // Determine if this is NOT a new record
                // (Note: No Email Notification to send)
                //if (xxxBO1.xx_PK > 0)
                //{
                //      Here call this method before saving the record so the system knows what the old and new fields values are.
                //      Method.ExecutiveSomething()
                //}

                // Save detail records
                this.locationsSalesCompensationEmailRecipientsBO1.Save();

                // Determine if save was successful
                if (this.locationsBO1.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
                {
                    this.locationsBO1.NavigateToPrimaryKey(this.locationsBO1.loc_PK);

                    // Display unbound controls with data
                    this.DisplayUnboundData();

                    this.ResetRowFocus();

                    return true;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        private void SetFormControlsEditingState(bool isEdit)
        {
            bbtnNew.Enabled = !isEdit;

            // Determine if BO has no records
            if (this.locationsBO1.Count == 0)
            {
                //bbtnApprove.Enabled = false;
                bbtnEdit.Enabled = false;
                this.gridViewEmailRecipients.OptionsBehavior.Editable = false;

            }
            else
            {
                //bbtnApprove.Enabled = !isEdit;
                bbtnEdit.Enabled = !isEdit;
                this.gridViewEmailRecipients.OptionsBehavior.Editable = isEdit;

            }
            bbtnSave.Enabled = isEdit;
            bbtnUndo.Enabled = isEdit;
        }

        private void UndoRecord()
        {
            //this._IsUndoingRecord = true;

            // Determine if bo has records
            if (locationsBO1.Count > 0)
            {
                this.locationsSalesCompensationEmailRecipientsBO1.Undo(MicroFour.StrataFrame.Business.BusinessUndoType.AllRows);
                this.locationsBO1.Undo(MicroFour.StrataFrame.Business.BusinessUndoType.CurrentRowOnly);

                //ClearDates();
                //SetFormControlsEditState(false);
                if (locationsSalesCompensationEmailRecipientsBO1.IsDirty) MessageBox.Show("Warning! Details is dirty.  Method: Undo Button Click()");
                if (locationsBO1.IsDirty) MessageBox.Show("Warning! Header is dirty. Method: Undo Button Click()");

                if (locationsBO1.Count == 1)
                {
                    this.locationsSalesCompensationEmailRecipientsBO1.FillByParentPrimaryKey(this.locationsBO1.loc_PK);
                }
            }
        }

        #endregion

    }
}