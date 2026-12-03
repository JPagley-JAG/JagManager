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
    public partial class InternertSalesLockedMonthDatesMaintenanceForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public InternertSalesLockedMonthDatesMaintenanceForm()
        {
            InitializeComponent();
        }

        #region Event Handlers

        private void InternertSalesLockedMonthDatesMaintenanceForm_Load(object sender, EventArgs e)
        {
            this.internetSalesLockedMonthDatesBO1.FillAll();

            if (MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.IsAdministrator)
            {
                this.islmd_PK_Text.Visible = true;
                this.lbl_lpd_PK.Visible = true;
                this.lbl_SysAdminViewOnly.Visible = true;
            }

            // Instantiate the user details view BO class
            using (SFSUsersViewBO loBO = new SFSUsersViewBO())
            {
                // Attempt to fill the BO
                loBO.FillAll();

                // Setup the Created By combo box to display all user names
                this.islmd_CreatedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.islmd_CreatedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.islmd_CreatedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

                // Setup the Modified By combo box to display all user names
                this.islmd_ModifiedBy_us_PK_ComboBox.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.islmd_ModifiedBy_us_PK_ComboBox.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.islmd_ModifiedBy_us_PK_ComboBox.DataSource = loBO.CurrentDataTable;

            }
        }

        #endregion

        #region Methods

        private void ClearDates()
        {
            this.dte_islmd_MonthDate.EditValue = null;
            this.dte_islmd_CreatedAt.EditValue = null;
            this.dte_islmd_ModifiedAt.EditValue = null;
        }

        private void DisableDates()
        {
            this.dte_islmd_MonthDate.Enabled = false;

        }

        private void DisplayDates()
        {
            // Determine if the BO is empty
            if (this.internetSalesLockedMonthDatesBO1.IsEmpty)
            {
                ClearDates();
            }
            else
            {
                DateTime loNullDate = new DateTime(1800, 1, 1, 0, 0, 0);

                // Set the Created At Date control value based on its BO field value
                if (this.internetSalesLockedMonthDatesBO1.islmd_CreatedAt == loNullDate)
                    this.dte_islmd_CreatedAt.EditValue = null;
                else
                    this.dte_islmd_CreatedAt.EditValue = this.internetSalesLockedMonthDatesBO1.islmd_CreatedAt;

                // Set the Modified At Date control value based on its BO field value
                if (this.internetSalesLockedMonthDatesBO1.islmd_ModifiedAt == loNullDate)
                    this.dte_islmd_ModifiedAt.EditValue = null;
                else
                    this.dte_islmd_ModifiedAt.EditValue = this.internetSalesLockedMonthDatesBO1.islmd_ModifiedAt;

                // Set the Month Date control value base on its BO field value
                if (this.internetSalesLockedMonthDatesBO1.islmd_MonthDate == loNullDate)
                    this.dte_islmd_MonthDate.EditValue = null;
                else
                    this.dte_islmd_MonthDate.EditValue = this.internetSalesLockedMonthDatesBO1.islmd_MonthDate;

            }
        }

        private void DisplayUnboundData()
        {
            this.DisplayDates();
        }

        private void EnableDates()
        {
            this.dte_islmd_MonthDate.Enabled = true;
        }

        public bool IsDateOnMonday(DateTime dateValue)
        {
            DayOfWeek loDayOfWeek = dateValue.DayOfWeek;
            return (dateValue.DayOfWeek == DayOfWeek.Monday);
        }

        private void SaveDates(bool isUndo)
        {

            DateTime loNullDate = new DateTime(1800, 1, 1);

            if (isUndo)
            {
                // Show date
                if (this.internetSalesLockedMonthDatesBO1.islmd_MonthDate == loNullDate)
                {
                    this.dte_islmd_MonthDate.EditValue = null;
                }
                else
                {
                    dte_islmd_MonthDate.EditValue = this.internetSalesLockedMonthDatesBO1.islmd_MonthDate;
                }
            }
            else
            {
                this.internetSalesLockedMonthDatesBO1.islmd_MonthDate = (dte_islmd_MonthDate.EditValue == null ? loNullDate : (DateTime)dte_islmd_MonthDate.EditValue);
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

        #endregion

        private void internetSalesLockedMonthDatesBO1_Navigated(MicroFour.StrataFrame.Business.NavigatedEventArgs e)
        {
            this.DisplayUnboundData();
        }

        private void internetSalesLockedMonthDatesBO1_EditingStateChanged(MicroFour.StrataFrame.Business.EditingStateChangedEventArgs e)
        {
            switch (e.EditingState)
            {
                case MicroFour.StrataFrame.Business.BusinessEditingState.Adding:

                    this.SetUnboundControlsEnableState(true);
                    this.gridControl1.Enabled = false;
                    // Display an unbound control with data
                    DisplayUnboundData();


                    break;

                case MicroFour.StrataFrame.Business.BusinessEditingState.Editing:

                    this.SetUnboundControlsEnableState(true);
                    this.gridControl1.Enabled = false;

                    break;

                default:  //Idle state

                    this.SetUnboundControlsEnableState(false);
                    this.gridControl1.Enabled = true;
                    // Display unbound controls with data
                    this.DisplayUnboundData();

                    break;
            }
        }

        private void internetSalesLockedMonthDatesBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            this.islmd_IsLocked_CheckEdit.Focus();

            DateTime loDate = (DateTime)this.dte_islmd_MonthDate.EditValue;

            if (loDate.Day != 1)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("The date is not the 1st day of the month!", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                e.Cancel = true;
            }
            else
            {
                this.SaveUnboundData(false);
            }
        }

 
    }
}