using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using JAGManager.BusinessObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JAGManager.Forms
{
    public partial class zz_LocationsMaintenanceFormOld : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public zz_LocationsMaintenanceFormOld()
        {
            InitializeComponent();
        }

        #region Event Handlers

        private void LocationsMaintenanceForm_Load(object sender, EventArgs e)
        {
            if (MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.IsAdministrator)
            {
                this.lbl_loc_PK.Visible = true;
                this.lbl_SysAdminViewOnly.Visible = true;
                this.txt_loc_PK.Visible = true;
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

 
        }

        private void locationsBO1_EditingStateChanged(MicroFour.StrataFrame.Business.EditingStateChangedEventArgs e)
        {
            switch (e.EditingState)
            {
                case MicroFour.StrataFrame.Business.BusinessEditingState.Adding:
                    this.gridControl1.Enabled = false;
                    this.gridViewEmailRecipients.OptionsBehavior.Editable = true;
                    break;
                case MicroFour.StrataFrame.Business.BusinessEditingState.Editing:
                    this.gridControl1.Enabled = false;
                    this.gridViewEmailRecipients.OptionsBehavior.Editable = true;
                    break;
                default:  //Idle state
                    this.gridControl1.Enabled = true;
                    this.gridViewEmailRecipients.OptionsBehavior.Editable = false;
                    break;
            }
        }

        private void locationsBO1_AfterSave(MicroFour.StrataFrame.Data.AfterSaveUndoEventArgs e)
        {
            // Display unbound controls with data
            this.DisplayUnboundData();
        }

        private void locationsBO1_Navigated(MicroFour.StrataFrame.Business.NavigatedEventArgs e)
        {
            // Display unbound controls with data
            this.DisplayUnboundData();

            // Fill Details BO
            this.locationsSalesCompensationEmailRecipientsBO1.FillByParentPrimaryKey(this.locationsBO1.loc_PK);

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

        #endregion

        private void gridViewEmailRecipients_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            // Establish locals
            GridView loView = sender as GridView;
            GridColumn loModifiedAtCol = loView.Columns[LocationsSalesCompensationEmailRecipientsBO.LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedAt.ToString()];
            GridColumn loModifiedByUserCol = loView.Columns[LocationsSalesCompensationEmailRecipientsBO.LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedBy_us_PK.ToString()];
            //GridColumn loChristmasAmtCol = loView.Columns[SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_Commission_ChristmasClubAmount.ToString()];

            //// Get the value of the column
            //decimal loChristmasAmt = Convert.ToDecimal(loView.GetRowCellValue(e.RowHandle, loChristmasAmtCol));

            //// Validate column
            //if (loChristmasAmt < 1)
            //{
            //    e.Valid = false;
            //    e.ErrorText = "The Christmas Club amount is $0.00.";
            //    // Set errors with specific descriptions for the column
            //    loView.SetColumnError(loChristmasAmtCol, "Invalid value.");
            //}

            // Note: When binding Grid to BO, you modified fields here.
            // Update modified fields when data row is changed
            loView.SetRowCellValue(e.RowHandle, loModifiedAtCol, DateTime.Now);
            loView.SetRowCellValue(e.RowHandle, loModifiedByUserCol, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);

            //this._IsDetailDirty = true;
        }

        private void locationsBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            this.gridViewEmailRecipients.CloseEditor();
            //this.locationsSalesCompensationEmailRecipientsBO1.Save();
        }

        private void gridViewEmailRecipients_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            //// Establish locals
            //GridView loView = sender as GridView;
            //GridColumn loModifiedAtCol = loView.Columns[LocationsSalesCompensationEmailRecipientsBO.LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedAt.ToString()];
            //GridColumn loModifiedByUserCol = loView.Columns[LocationsSalesCompensationEmailRecipientsBO.LocationsSalesCompensationEmailRecipientsBOFieldNames.lscer_ModifiedBy_us_PK.ToString()];

            //// Note: When binding Grid to BO, you modified fields here.
            //// Update modified fields when data row is changed
            //loView.SetRowCellValue(e.RowHandle, loModifiedAtCol, DateTime.Now);
            //loView.SetRowCellValue(e.RowHandle, loModifiedByUserCol, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);
        }



    }
}