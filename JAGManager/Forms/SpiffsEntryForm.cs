using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using JAGManager.BusinessObjects;
using JAGManager.Classes;
using System.Collections;
using System.Threading.Tasks;


namespace JAGManager.Forms
{
    public partial class SpiffsEntryForm : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {

        #region Constructors

        public SpiffsEntryForm()
            : this(false, 0, 0)
        {
        }

        public SpiffsEntryForm(bool isDisplaySystemInfo)
            : this(isDisplaySystemInfo, 0, 0)
        {
        }

        public SpiffsEntryForm( bool isDisplaySystemInfo, int userPK)
            : this(isDisplaySystemInfo, userPK, 0)
        {
        }

        public SpiffsEntryForm(bool isDisplaySystemInfo, int userPK, int spiffPK)
        {
            InitializeComponent();
 
            this._UserPK = userPK;

            this.FillComboBoxes();

            if (spiffPK > 0)
                this.spiffsBO1.FillByPrimaryKey(spiffPK);

            this.DisplaySystemInfo(isDisplaySystemInfo);

        }

        #endregion

        #region Private Fields

        private bool _IsUndoingRecord;
        private int _UserPK;
        //private bool _IsSalesPerson;

        //private bool _IsDisplaySystemInfo;
        //private int _SpiffPK;
        
        #endregion

        #region Event Handlers

        private void SpiffsEntryForm_Load(object sender, EventArgs e)
        {

            this.IsImportedByPayroll();
            this.UnlockChilkatEmailLicense();

            if (this._UserPK != 0)
            {
                this.groupAccountingUseOnly.Visible = GlobalMethods.ValidatePermission("Bonus Check Accounting Only Edit", false);
            }
                
        }

        private void UnlockChilkatEmailLicense()
        {
            Chilkat.Global glob = new Chilkat.Global();
            //bool success = glob.UnlockBundle("JENKNC.CB1102022_PYR9rGzh9Qnc");
            bool success = glob.UnlockBundle("JENKNS.CB1102027_MEQCIGkBs9GrNG88ZVctAnFhRtHXp86/AV0HdkrnhJYxylq1AiBOrmnf6iSnIv1ePdhUCQ+4FxS8QqrPN++jTjNCgt2V2A==");

            if (success != true)
            {
                Console.WriteLine(glob.LastErrorText);
                GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, glob.LastErrorText), "MainForm.UnlockChilkatEmailLicense()");
                DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("Email Failure from MainForm.UnlockChilkatEmailLicense(): {0}{0}Error:{0}{1}", System.Environment.NewLine, glob.LastErrorText), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int status = glob.UnlockStatus;
            if (status == 2)
            {
                Console.WriteLine("Unlocked using purchased unlock code.");
            }
            else
            {
                Console.WriteLine("Unlocked in trial mode.");
                GlobalMethods.HandledException("Chilkat Email DLL Unlocked in TRIAL mode.", "MainForm.UnlockChilkatEmailLicense()");
            }
        }


        private void SpiffsEntryForm_FormClosing(object sender, FormClosingEventArgs e)
        {

            if (spiffsBO1.EditingState != MicroFour.StrataFrame.Business.BusinessEditingState.Idle)
            {
                //this.spiffsBO1.Undo(MicroFour.StrataFrame.Business.BusinessUndoType.CurrentRowOnly);
                MessageBox.Show("You must save or undo before closing.");
                e.Cancel = true;
                return;
            }
        }

        private void txt_EmployeeNumber_Leave(object sender, EventArgs e)
        {
            this.SearchByEmployeeNumber();
        }

        private void bbtnUndo_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.UndoRecord();
            this.lblMsg.Text = string.Empty;
        }

        private void bbtnNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.NewRecord();
        }

        private void bbtnSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.SaveRecord();
        }

        private void btnSearchByEmployeeNumber_Click(object sender, EventArgs e)
        {            
            this.SearchByEmployeeNumber();
        }


        private void txt_EmployeeNumber_TextChanged(object sender, EventArgs e)
        {
            //this.lblMsg.Text = "TextChanged...";
        }

        private void spiffsBO1_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            if (!this.bbtnSave.Enabled)
            {
                e.Cancel = true;
                return;
            }

            this.spiffsBO1.spif_ModifiedAt = DateTime.Now;
        }

        private void spiffsBO1_EditingStateChanged(MicroFour.StrataFrame.Business.EditingStateChangedEventArgs e)
        {
            switch (e.EditingState)
            {
                case MicroFour.StrataFrame.Business.BusinessEditingState.Adding:

                    this.SetUnboundControlsEnableState(true);

                    // Set form controls enable state
                    this.SetFormControlsEditingState(true);

                    this.txt_EmployeeNumber.Enabled = true;
                    this.bbtnSave.Enabled = false;
                    this.lbl_InvalidEmployeeNumberMsg.Visible = false;

                    this.DisplayUnboundData();

                    break;

                case MicroFour.StrataFrame.Business.BusinessEditingState.Editing:

                    this.SetUnboundControlsEnableState(true);

                    // Set form controls enable state
                    this.SetFormControlsEditingState(true);

                    this.lbl_InvalidEmployeeNumberMsg.Visible = false;
                    this.txt_EmployeeNumber.Enabled = false;

                    break;

                default:  //Idle state

                    this.SetUnboundControlsEnableState(false);

                    // Set form control enable state
                    this.SetFormControlsEditingState(false);

                    this._IsUndoingRecord = false;
                    this.txt_EmployeeNumber.Enabled = false;

                    this.DisplayUnboundData();

                    break;
            }

        }

        private void bbtnEdit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.EditRecord();
        }

        #endregion

        #region Methods

        private void ClearDates()
        {
            this.dte_spif_CreatedAt.EditValue = null;
            this.dte_spif_ModifiedAt.EditValue = null;
            this.dte_spif_PayrollDateViewOnly.EditValue = null;
            this.dte_spif_SaleDate.EditValue = null;
            this.dte_spif_PayrollDate.EditValue = null;
            this.dte_spif_ExpenseMonthDate.EditValue = null;
            this.dte_spif_ApprovedAt.EditValue = null;
            this.dte_spif_VerifiedAt.EditValue = null;
        }

        private void DisableDates()
        {
            //this.dte_sc_PayrollDate.Enabled = false;
            this.dte_spif_CreatedAt.Enabled = false;
            this.dte_spif_ModifiedAt.Enabled = false;
            this.dte_spif_PayrollDateViewOnly.Enabled = false;
            this.dte_spif_SaleDate.Enabled = false;
            this.dte_spif_ApprovedAt.Enabled = false;
            this.dte_spif_VerifiedAt.Enabled = false;
            this.dte_spif_PayrollDate.Enabled = false;
            this.dte_spif_ExpenseMonthDate.Enabled = false;

        }

        private void DisplayUnboundSalesPersonData()
        {
            if (this.spiffsBO1.Count > 0)
            {
                if (this.spiffsBO1.spif_PK > 0)
                {
                    using (SalesPeopleViewBO loBO = new SalesPeopleViewBO())
                    {
                        loBO.FillByPrimaryKeyValue(this.spiffsBO1.spif_sp_PK);

                        if (loBO.Count == 1)
                        {
                            this.txt_SalesPersonName.Text = loBO.sp_DisplayName; // string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                            this.txt_SalesPersonLocation.Text = loBO.sp_loc_Description;
                            this.txt_EmployeeNumber.Text = loBO.sp_EmployeeNumber;
                            this.txt_SalesPersonEmailAddress.Text = loBO.sp_EmailAddress;
                            return;
                        }
                    }
                }
            }

            this.txt_SalesPersonName.EditValue = null;
            this.txt_SalesPersonLocation.EditValue = null;
            this.txt_EmployeeNumber.EditValue = null;
            this.txt_SalesPersonEmailAddress.EditValue = null;
            this.txt_SalesPersonDepartment.EditValue = null;
        }

        private void DisplayUnboundData()
        {
            this.DisplayDates();
            //this.DisplayUnboundSalesCompensationFields();
            //this.DisplayUnboundDeletedItemsCountHyperLink();
            this.DisplayUnboundSalesPersonData();

            this.lbl_InvalidEmployeeNumberMsg.Visible = false;
        }

        private void DisplayDates()
        {

            // Determine if the BO is empty
            if (this.spiffsBO1.IsEmpty)
            {
                ClearDates();
            }
            else
            {
                DateTime loNullDate = new DateTime(1800, 1, 1, 0, 0, 0);

                // Set the Created At Date control value based on its BO field value
                if (spiffsBO1.spif_CreatedAt == loNullDate)
                    this.dte_spif_CreatedAt.EditValue = null;
                else
                    this.dte_spif_CreatedAt.EditValue = spiffsBO1.spif_CreatedAt;

                // Set the Modified At Date control value based on its BO field value
                if (spiffsBO1.spif_ModifiedAt == loNullDate)
                    this.dte_spif_ModifiedAt.EditValue = null;
                else
                    this.dte_spif_ModifiedAt.EditValue = spiffsBO1.spif_ModifiedAt;

                // Set the Sale Date control value base on its BO field value
                if (spiffsBO1.spif_SaleDate == loNullDate)
                    this.dte_spif_SaleDate.EditValue = null;
                else
                    this.dte_spif_SaleDate.EditValue = spiffsBO1.spif_SaleDate;

                // Set the Payroll Date control value base on its BO field value
                if (spiffsBO1.spif_PayrollDate == loNullDate)
                    this.dte_spif_PayrollDateViewOnly.EditValue = null;
                else
                    this.dte_spif_PayrollDateViewOnly.EditValue = spiffsBO1.spif_PayrollDate;

                // Set the Approved At Date control value base on its BO field value
                if (spiffsBO1.spif_ApprovedAt == loNullDate)
                    this.dte_spif_ApprovedAt.EditValue = null;
                else
                    this.dte_spif_ApprovedAt.EditValue = spiffsBO1.spif_ApprovedAt;

                // Set the Verified At Date control value base on its BO field value
                if (spiffsBO1.spif_VerifiedAt == loNullDate)
                    this.dte_spif_VerifiedAt.EditValue = null;
                else
                    this.dte_spif_VerifiedAt.EditValue = spiffsBO1.spif_VerifiedAt;


                // Set the Payroll Date control value base on its BO field value
                if (spiffsBO1.spif_PayrollDate == loNullDate)
                    this.dte_spif_PayrollDate.EditValue = null;
                else
                    this.dte_spif_PayrollDate.EditValue = spiffsBO1.spif_PayrollDate;

                // Set the Expense Month Date control value base on its BO field value
                if (spiffsBO1.spif_ExpenseMonthDate == loNullDate)
                    this.dte_spif_ExpenseMonthDate.EditValue = null;
                else
                    this.dte_spif_ExpenseMonthDate.EditValue = spiffsBO1.spif_ExpenseMonthDate;



            }
        }

        private void DisplaySystemInfo(bool isDisplaySystemInfo)
        {
            if (isDisplaySystemInfo)
            {
                this.grpSystemInfo.Visible = true;
                this.Size = new Size(685, 410);
                //this.Text = String.Format("{0} {1}", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, this.Text);
            }
            else
            {
                string loCurrentVersion = System.Windows.Forms.Application.ProductVersion;
                string loIPAddress = GlobalMethods.GetPublicIPAddress();
                this.Text = String.Format("{0} - Version {1}  ( {2} )", this.Text, loCurrentVersion, loIPAddress);
            }
        }

        private void EditRecord()
        {
            if (this.spiffsBO1.Count > 0)
            {
                // Place BO in edit state
                this.spiffsBO1.Edit();
            }
        }

        private void EnableDates()
        {
            this.dte_spif_SaleDate.Enabled = true;
            if (GlobalMethods.ValidatePermission("Bonus Check Accounting Only Edit", false))
            {
                this.dte_spif_PayrollDate.Enabled = true;
                this.dte_spif_ExpenseMonthDate.Enabled = true;
            }
        }

        private void FillComboBoxes()
        {
            // Instantiate the user details view BO class
            using (SFSUsersViewBO loBO = new SFSUsersViewBO())
            {
                // Attempt to fill the BO
                loBO.FillAll();

                // Setup the Created By combo box to display all user names
                this.cbo_spif_VerifiedBy_us_PK.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.cbo_spif_VerifiedBy_us_PK.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.cbo_spif_VerifiedBy_us_PK.DataSource = loBO.CurrentDataTable;

                // Setup the Created By combo box to display all user names
                this.cbo_spif_ApprovedBy_us_PK.DisplayMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_DisplayName.ToString();
                this.cbo_spif_ApprovedBy_us_PK.ValueMember = SFSUsersViewBO.SFSUsersViewBOFieldNames.us_pk.ToString();
                this.cbo_spif_ApprovedBy_us_PK.DataSource = loBO.CurrentDataTable;

            }
        }

        private void IsImportedByPayroll()
        {
            if (this.spiffsBO1.Count == 0) return;

            using (SalesCompensationDetailsBO loBODetail = new SalesCompensationDetailsBO())
            {
                // Determine if spiff has been imported
                loBODetail.FillBySpiffPK(this.spiffsBO1.spif_PK);
                if (loBODetail.Count > 0)
                {
                    this.barTools.Visible = false;
                    this.lbl_ReadOnly.Visible = true;
                    //MessageBox.Show("Spiff Already Imported.");
                }
            }
        }
        
        private bool IsEmployeeNumberValid()
        {
            using (SalesPeopleViewBO loBO = new SalesPeopleViewBO())
            {
                if (this._UserPK == 0)
                    loBO.FillByEmployeeNumber(this.txt_EmployeeNumber.Text);
                else
                    loBO.FillByEmployeeNumberAndUserLocationsPermissions(this.txt_EmployeeNumber.Text);

                if (loBO.Count == 1)
                {
                    DateTime loNullDate = new DateTime(1800, 1, 1);

                    if (loBO.sp_InactiveDate != loNullDate)
                    {
                        if (loBO.sp_InactiveDate > DateTime.Now)
                        {
                            this.ClearInvalidSettings();
                            return true;
                        }
                        
                        this.lbl_IsInactiveEmployeeNumberMsg.Visible = true;
                        this.lbl_InvalidEmployeeNumberMsg.Visible = false;
                        this.txt_SalesPersonName.Text = "Employee # Not Active";
                        this.txt_SalesPersonEmailAddress.Text = string.Empty;
                        this.txt_SalesPersonLocation.Text = string.Empty;
                        this.bbtnSave.Enabled = false;
                        return false;
                    }
                    else
                    {
                        this.ClearInvalidSettings();
                        return true;
                    }
                }
                else
                {
                    //DevExpress.XtraEditors.XtraMessageBox.Show("The employee number was not found.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    //this._IsEmployeeNumberNotValid = true;
                    this.lbl_InvalidEmployeeNumberMsg.Visible = true;
                    this.lbl_IsInactiveEmployeeNumberMsg.Visible = false;
                    this.txt_SalesPersonName.Text = "Invalid Employee #";
                    this.txt_SalesPersonEmailAddress.Text = string.Empty;
                    this.txt_SalesPersonLocation.Text = string.Empty;
                    this.bbtnSave.Enabled = false;
                    return false;
                }
            }
        }

        private void ClearInvalidSettings()
        {
            this.lbl_InvalidEmployeeNumberMsg.Visible = false;
            this.lbl_IsInactiveEmployeeNumberMsg.Visible = false;
            this.bbtnSave.Enabled = true;
        }

        private void NewRecord()
        {
            // Place BO in add state
            this.spiffsBO1.Add();
        }

        private void SaveDates(bool isUndo)
        {
            DateTime loNullDate = new DateTime(1800, 1, 1);

            if (isUndo)
            {
                // Sale Date Date
                if (this.spiffsBO1.spif_SaleDate == loNullDate)
                    this.dte_spif_SaleDate.EditValue = null;
                else
                    this.dte_spif_SaleDate.EditValue = this.spiffsBO1.spif_SaleDate;

                // Payroll Date
                if (this.spiffsBO1.spif_PayrollDate == loNullDate)
                    this.dte_spif_PayrollDate.EditValue = null;
                else
                    this.dte_spif_PayrollDate.EditValue = this.spiffsBO1.spif_PayrollDate;

                // Expense Month Date
                if (this.spiffsBO1.spif_ExpenseMonthDate == loNullDate)
                    this.dte_spif_ExpenseMonthDate.EditValue = null;
                else
                    this.dte_spif_ExpenseMonthDate.EditValue = this.spiffsBO1.spif_ExpenseMonthDate;
            }
            else
            {
                this.spiffsBO1.spif_SaleDate = (this.dte_spif_SaleDate.EditValue == null ? loNullDate : (DateTime)this.dte_spif_SaleDate.EditValue);
                this.spiffsBO1.spif_PayrollDate = (this.dte_spif_PayrollDate.EditValue == null ? loNullDate : (DateTime)this.dte_spif_PayrollDate.EditValue);
                this.spiffsBO1.spif_ExpenseMonthDate = (this.dte_spif_ExpenseMonthDate.EditValue == null ? loNullDate : (DateTime)this.dte_spif_ExpenseMonthDate.EditValue);
            }
        }

        public bool SaveRecord()
        {
            bool loIsAccountingOnlyBonusEntry = false;

            // Determine if bo has records
            if (this.spiffsBO1.Count > 0)
            {

                if (!IsEmployeeNumberValid())
                {
                    return false;
                }

                // Forces any currently edited date control to update 
                // Forces the data bound details grid to update by moving the focus from them
                // to this control.
                this.spif_StockNumber_MemoEdit.Focus();

                // You must save any unbound data before calling SaveAudit and ExecuteSystemNotifications
                this.SaveUnboundData(false);

                // Validate data before saving to database

                if (!ValidateRequiredFields())
                {
                    return false;
                }

                if (this.IsAccountingUseOnlyFieldsHaveValues())
                {

                    loIsAccountingOnlyBonusEntry = true;
                    this.spiffsBO1.spif_IsApproved = true;
                    this.spiffsBO1.spif_ApprovedAt = DateTime.Now;
                    this.spiffsBO1.spif_ApprovedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
                }

                // Determine if this NOT an accounting bonus entry
                if (!loIsAccountingOnlyBonusEntry)
                {
                    // Determine if this entry is NOT for a sales person
                    if (!this.IsUserASalesperson())
                    {
                        DevExpress.XtraEditors.XtraMessageBox.Show("Unable to submit the bonus request.  Employee is not in the Sales Department.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                // Determine if save was successful
                if (this.spiffsBO1.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
                {

                    if (!GlobalMethods.IsEmailValid(txt_SalesPersonEmailAddress.Text))
                    {
                        //MessageBox.Show(string.Format("Bad Email address {0}", txt_SalesPersonEmailAddress.Text));
                        return true;
                    }
                    
                    int loPrimaryKey = this.spiffsBO1.spif_PK;
                    using (SpiffsViewBO loBO = new SpiffsViewBO())
                    {

                        if (this.IsAccountingUseOnlyFieldsHaveValues())
                        {
                            return true;
                        }

                        loBO.FillByPrimaryKeyValue(loPrimaryKey);
                        if (loBO.Count == 1)
                        {
                            string loSubject = this.GetEmailSubject(loBO.spif_sp_DisplayName);
                            StringBuilder loSB = new StringBuilder();
                            loSB.Append("Bonus Check Information: \r\n");
                            loSB.Append("\r\n");
                            loSB.Append(string.Format("Employee #: {0}\r\n", loBO.spif_sp_EmployeeNumber));
                            loSB.Append(string.Format("Location: {0}\r\n", loBO.spif_sp_loc_Description));
                            loSB.Append(string.Format("Sale Date: {0}\r\n", loBO.spif_SaleDate.ToShortDateString()));
                            loSB.Append(string.Format("Stock Numbers: {0}\r\n", loBO.spif_StockNumber));
                            loSB.Append(string.Format("Cash Received $: {0:c}\r\n", loBO.spif_CashAmount));
                            loSB.Append(string.Format("Spiff Check $: {0:c}\r\n", loBO.spif_Amount));
                            loSB.Append(string.Format("End of Month: {0}\r\n", loBO.spif_IsEndOfMonthYesNo));
                            loSB.Append(string.Format("Customer Name: {0}\r\n", loBO.spif_CustomerName));
                            loSB.Append(string.Format("Note: {0}\r\n", loBO.spif_Note));
                            loSB.Append(string.Format("BCID: {0}\r\n", loBO.spif_PK));
                            string loBody = this.GetEmailBodyText(loSB.ToString());
                            //MessageBox.Show(loBody);
                            //this.ExecuteEmailThread(loBO.spif_sp_EmailAddress, null, loSubject, loBody);
                            SendEmailChilkatDLL(loBO.spif_sp_EmailAddress, null, loSubject, loBody);
                            DevExpress.XtraEditors.XtraMessageBox.Show(string.Format("Email confirmation sent to {0}", loBO.spif_sp_EmailAddress), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            DevExpress.XtraEditors.XtraMessageBox.Show("Unexpected error: Unable to send an email confirmation.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    return true;                  
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        private bool IsAccountingUseOnlyFieldsHaveValues()
        {
            if ((this.dte_spif_PayrollDate.EditValue != null) && (this.dte_spif_ExpenseMonthDate.EditValue != null))
                return true;
            return false;
        }

        private bool IsUserASalesperson()
        {
            return (this.txt_SalesPersonDepartment.Text == MicroFour.StrataFrame.Tools.Common.GetEnumDisplayValue(GlobalEnums.SalesPersonDepartment.Sales));
        }

        private void SaveUnboundData(bool isUndo)
        {
            SaveDates(isUndo);
        }

        private void SearchByEmployeeNumber()
        {
            if (this._IsUndoingRecord) return;

            this.lblMsg.Text = "Leave";

            if (!IsEmployeeNumberValid())
            {
                return;
            }
            else
            {
                //if (!this.DoesSalesPersonPayrollRecordExists(loBO.sp_PK))
                //{
                using (SalesPeopleViewBO loBO = new SalesPeopleViewBO())
                {
                    loBO.FillByEmployeeNumber(this.txt_EmployeeNumber.Text);

                    //this.spiffsBO1.Add();
                    this.spiffsBO1.spif_sp_PK = loBO.sp_PK;
                    this.txt_SalesPersonName.Text = string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                    this.txt_SalesPersonLocation.Text = loBO.sp_loc_Description;
                    this.txt_EmployeeNumber.Text = loBO.sp_EmployeeNumber;
                    this.txt_SalesPersonEmailAddress.Text = loBO.sp_EmailAddress;
                    GlobalEnums.SalesPersonDepartment loDeptEnum = loBO.GetDepartmentEnum();
                    this.txt_SalesPersonDepartment.Text = MicroFour.StrataFrame.Tools.Common.GetEnumDisplayValue(loDeptEnum);
                    if (this._UserPK == 0)
                    {
                        this.spiffsBO1.spif_CreatedByName = string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                        this.spiffsBO1.spif_ModifiedByName = string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                    }
                    else
                    {
                        using (SFSUsersViewBO loUserBO = new SFSUsersViewBO())
                        {
                            loUserBO.FillByUserPK(this._UserPK);
                            if (loUserBO.Count > 0)
                            {
                                this.spiffsBO1.spif_CreatedByName = loUserBO.us_DisplayName; // string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                                this.spiffsBO1.spif_ModifiedByName = loUserBO.us_DisplayName; // string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
                            }
                            else
                            {
                                MessageBox.Show("Unexpected error: Unable to find user name. Method: txt_EmployeeNumber_Leave.SFSUsersViewBO.FillByUserPK()");
                                throw new InvalidExpressionException("Unexpected error: Unable to find user name. Method: txt_EmployeeNumber_Leave.SFSUsersViewBO.FillByUserPK()");
                            }
                        }
                    }

                    this.bbtnSave.Enabled = true;
                }
            }
        }

        private void ExecuteEmailThread_Old(string emailAddress, ArrayList ccEmailAddress, string subject, string body)
        {
            // Send the email on a separate thread so the program does not have to wait for the email to be sent.
            System.Threading.Thread loThread = new System.Threading.Thread(() => SendEmail_Old(emailAddress, ccEmailAddress, subject, body));
            loThread.Start();
        }

        private string GetEmailBodyText(string bodyDetailDescription) //string employeeNumber, string location, DateTime payrollDate)
        {
            // Establish local variables
            StringBuilder loBody = new StringBuilder();
            loBody.Append(bodyDetailDescription);
            loBody.Append("\r\n");
            loBody.Append("\r\n");
            loBody.Append(String.Format("*** Please DO NOT reply to this email.  If you have any questions, please contact your system administator. ***"));

            return GlobalMethods.TextToHtml(loBody.ToString(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
        }

        private string GetEmailSubject(string username)
        {
            // Determine if the record is new
            return String.Format("Bonus Check Submitted For {0}", username);
        }

        private void SendEmail_Old(string emailAddress, ArrayList ccEmailAddressList, string subject, string body)
        {
            try
            {
                // Instantiate the email class with the attachment information
                Classes.Email loEmail = new Email();

                // Assigned additional class properties
                loEmail.AccountSourceType = Email.AccountSource.BonusCheck;
                loEmail.ToAddress = emailAddress;
                loEmail.CCAddressList = ccEmailAddressList;
                loEmail.Subject = subject;
                loEmail.Body = body;
                loEmail.isHTML = true;

                // Send email 
                loEmail.Send();

                //Console.WriteLine("============ SalesCompensationDetailsReportMethods.SendEmailWithAttachment() ==============================");
                //Console.WriteLine(string.Format("Sent - Email Addr {0} | CC Count {1} | Subject {2} | Attachment {3}", emailAddress, ccEmailAddressList.Count, subject, attachmentFileName));
                //if (ccEmailAddressList.Count > 0)
                //{
                //    foreach (var loCCEmail in ccEmailAddressList)
                //    {
                //        Console.WriteLine(string.Format("     CCEmail {0}", loCCEmail));
                //    }
                //}
            }
            catch (Exception ex)
            {
                //Log error somehow
                //MessageBox.Show(String.Format("System Notification Email Failure:{0}{0}Error:{0}{1}", System.Environment.NewLine, ex.Message));
            }
        }

        private void SendEmailChilkatDLL(string emailAddress, ArrayList ccEmailAddressList, string subject, string body)
        {
            using (Chilkat.MailMan loMailMan = new Chilkat.MailMan())
            {
                // Set the SMTP server.
                loMailMan.SmtpHost = GlobalVariablesConstants.SMTPHostAddress_BonusCheck;    //textEditSMTPServerDLL.Text;
                loMailMan.SmtpPort = GlobalVariablesConstants.SMTPHostPortNumber_BonusCheck; // 587;

                loMailMan.SmtpUsername = GlobalVariablesConstants.SMTPAccountName_BonusCheck; //textEditSMTPAccountNameDLL.Text;
                loMailMan.SmtpPassword = ""; //GlobalVariablesConstants.SMTPAccountPassword_BonusCheck; //textEditSMTPAccountPasswordDLL.Text;

                loMailMan.OAuth2AccessToken = GlobalVariablesConstants.SMTP_OAuth2AccessToken;

                //Console.WriteLine(string.Format("mailman AccountName {0}  Password {1}", textEditSMTPAccountNameDLL.Text, textEditSMTPAccountPasswordDLL.Text));

                loMailMan.StartTLS = true;

                //System.Collections.ArrayList loLocPKs = new System.Collections.ArrayList();

                SendEmailWithAttachmentChilkatDLL(loMailMan, emailAddress, null, subject, body, string.Empty);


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
            //DevExpress.XtraEditors.XtraMessageBox.Show("The emails have been sent.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);

        }


        private static void SendEmailWithAttachmentChilkatDLL(Chilkat.MailMan mailMan, string emailAddress, ArrayList ccEmailAddressList, string subject, string body, string attachmentFileName)
        {
            bool successSend;

            Chilkat.Email loChilkatEmail = new Chilkat.Email();

            loChilkatEmail.Subject = subject;
            loChilkatEmail.Body = string.Format("{0}\n\n Sent to {1}", body, emailAddress);

            // this value must be sames as the SMTP Account Name
            loChilkatEmail.From = GlobalVariablesConstants.SMTPAccountName_BonusCheck;
            successSend = loChilkatEmail.AddTo(emailAddress, emailAddress);

            //if (ccEmailAddressList.Count > 0)
            //{
            //    StringBuilder loCC = new StringBuilder();
            //    foreach (string ccEmail in ccEmailAddressList)
            //    {
            //        loCC.Append(ccEmail);
            //        loCC.Append(",");
            //    }

            //    Console.WriteLine(loCC.ToString());
            //    loChilkatEmail.AddMultipleCC(loCC.ToString());
            //}

            // Determine if you need to add an attachment
            if (!string.IsNullOrEmpty(attachmentFileName))
            {
                string contentType = loChilkatEmail.AddFileAttachment(attachmentFileName);
                if (loChilkatEmail.LastMethodSuccess != true)
                {

                    GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, loChilkatEmail.LastErrorText), "SalesCompensationDetailsReportMethods.SendEmailChilkatDLL()");
                    DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("System Notification Email Failure from SalesCompensationDetailsReportMethods.SendEmailChilkatDLL(): {0}{0}Error:{0}{1}", System.Environment.NewLine, loChilkatEmail.LastErrorText), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //Console.WriteLine(loChilkatEmail.LastErrorText);

                    //// Close connnection
                    //bool successCloseFromError = mailMan.CloseSmtpConnection();

                    //if (successCloseFromError != true)
                    //{
                    //    Console.WriteLine("Connection to SMTP server not closed cleanly.");
                    //    // Prompt user to send notification
                    //    GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, mailMan.LastErrorText), "SalesCompensationDetailsReportMethods.SendEmailChilkatDLL()");
                    //    DevExpress.XtraEditors.XtraMessageBox.Show("Connection to SMTP server not closed cleanly.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    //}
                    return;
                }

                //loChilkatEmail.Body = string.Format("Please see attachment.\n\n\n Sent to {0}", emailAddressRecipient);

            }

            successSend = mailMan.SendEmail(loChilkatEmail);
            if (successSend != true)
            {
                Console.WriteLine(mailMan.LastErrorText);
                GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, mailMan.LastErrorText), "SalesCompensationDetailsReportMethods.SendEmailChilkatDLL()");
                DevExpress.XtraEditors.XtraMessageBox.Show(mailMan.LastErrorText, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }


        private void SetFormControlsEditingState(bool isEdit)
        {
            bbtnNew.Enabled = !isEdit;

            // Determine if BO has no records
            if (this.spiffsBO1.Count == 0)
            {
                bbtnSave.Enabled = false;

                //bbtnApprove.Enabled = false;
                bbtnEdit.Enabled = false;
                //this.gridViewDetails.OptionsBehavior.Editable = false;
                bbtnPrintPreview.Enabled = false;
                bbtnViewAudits.Enabled = false;
                bbtnEmail.Enabled = false;

                this.spif_Amount_TextEdit.EditValue = null;
                this.spif_CashAmount_TextEdit.EditValue = null;

            }
            else
            {
                bbtnEdit.Enabled = !isEdit;
                bbtnPrintPreview.Enabled = !isEdit;
                bbtnViewAudits.Enabled = !isEdit;
                bbtnEmail.Enabled = !isEdit;
            }

            if (this.spiffsBO1.Count > 0)
            {
                bbtnSave.Enabled = isEdit;
            }

            bbtnUndo.Enabled = isEdit;
        }

        private void SetUnboundControlsEnableState(bool isEnabled)
        {
            if (isEnabled)
            {
                EnableDates();
                this.txt_EmployeeNumber.Enabled = true; // = string.Format("{0}, {1}", loBO.sp_LastName, loBO.sp_FirstName);
            }
            else
            {
                this.txt_EmployeeNumber.Enabled = false;
                DisableDates();
            }
        }

        private void UndoRecord()
        {
            this._IsUndoingRecord = true;

            // Determine if bo has records
            if (spiffsBO1.Count > 0)
            {
                this.spiffsBO1.Undo(MicroFour.StrataFrame.Business.BusinessUndoType.CurrentRowOnly);
            }

            this.dxErrorProvider1.ClearErrors();

        }

        private bool ValidateRequiredFields()
        {
            
            //else if (Convert.ToDecimal(this.spif_CashAmount_TextEdit) > Convert.ToDecimal(this.spif_Amount_TextEdit))



            double loCashReceived = (double)this.spiffsBO1.spif_CashAmount;
            double loSpiffCheckAmount = (double)this.spiffsBO1.spif_Amount;


            // Determine if the RBS permission is FALSE.
            if (!GlobalMethods.ValidatePermission("Bonus Check Accounting Only Edit", false))
            {
                if (this.dte_spif_SaleDate.EditValue == null)
                {
                    dxErrorProvider1.SetError(this.dte_spif_SaleDate, "This field is required.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                    return false;
                }
                else if (String.IsNullOrEmpty(this.spiffsBO1.spif_StockNumber))
                {
                    dxErrorProvider1.SetError(this.spif_StockNumber_MemoEdit, "This field is required.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                    return false;
                }
                else if (!ValidateSaleDate())
                {
                    dxErrorProvider1.SetError(this.dte_spif_SaleDate, "The date is invalid.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                    return false;
                }

                     //else if (loCashReceived > loSpiffAmount)
                //{
                //    dxErrorProvider1.SetError(this.spif_CashAmount_TextEdit, "Cash Received is greater than the Spiff check.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                //    return false;
                //}
                //else if (loCashReceived == loSpiffAmount)
                //{
                //    dxErrorProvider1.SetError(this.spif_CashAmount_TextEdit, "Cash Received is equal to the Spiff check.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                //    return false;
                //}

                else
                {
                    dxErrorProvider1.ClearErrors();
                    return true;
                }
            }
            else if (GlobalMethods.ValidatePermission("Bonus Check Accounting Only Edit", false))
            {

                if (this.dte_spif_PayrollDate.EditValue != null || this.dte_spif_ExpenseMonthDate.EditValue != null)
                {
                    if (this.dte_spif_PayrollDate.EditValue == null)
                    {
                        dxErrorProvider1.SetError(this.dte_spif_PayrollDate, "This field is required.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if (this.dte_spif_ExpenseMonthDate.EditValue == null)
                    {
                        dxErrorProvider1.SetError(this.dte_spif_ExpenseMonthDate, "This field is required.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if (!this.spif_IsEndOfMonth_CheckEdit.Checked && !this.spif_IsEndOfMonthRegularPay_CheckEdit.Checked)
                    {
                        dxErrorProvider1.SetError(this.spif_IsEndOfMonth_CheckEdit, "This field is required.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if (this.spif_IsEndOfMonth_CheckEdit.Checked && (spiffsBO1.spif_EndOfMonthAmount == 0))
                    {
                        dxErrorProvider1.SetError(this.spif_EndOfMonthAmount_TextEdit, "This field must be greater than 0.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if (this.spif_IsEndOfMonthRegularPay_CheckEdit.Checked && (spiffsBO1.spif_EndOfMonthRegularPayAmount == 0))
                    {
                        dxErrorProvider1.SetError(this.spif_EndOfMonthRegularPayAmount_TextEdit, "This field must be greater than 0.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;

                    }
                    else if (this.dte_spif_SaleDate.EditValue == null)
                    {
                        dxErrorProvider1.SetError(this.dte_spif_SaleDate, "This field is required.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if (!ValidateSaleDate())
                    {
                        dxErrorProvider1.SetError(this.dte_spif_SaleDate, "The date is invalid.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if ((spiffsBO1.spif_EndOfMonthRegularPayAmount + spiffsBO1.spif_EndOfMonthAmount) != (spiffsBO1.spif_CashAmount + spiffsBO1.spif_Amount))
                    {
                        decimal loEndOfMonthAmount = spiffsBO1.spif_EndOfMonthRegularPayAmount + spiffsBO1.spif_EndOfMonthAmount;
                        decimal loAmount = spiffsBO1.spif_CashAmount + spiffsBO1.spif_Amount;
                        string loMsg = string.Format("The Spiff Amounts ({0:c}) does not equal the End of Month Amounts ({1:c}).", loAmount, loEndOfMonthAmount);
                        DevExpress.XtraEditors.XtraMessageBox.Show(loMsg, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                        //if (DevExpress.XtraEditors.XtraMessageBox.Show(loMsg, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == System.Windows.Forms.DialogResult.No)
                        //{
                        //    return false;
                        //}
                        //else
                        //{
                        //    dxErrorProvider1.ClearErrors();
                        //    return true;
                        //}
                    }
                    else
                    {
                        dxErrorProvider1.ClearErrors();
                        return true;
                    }
                }
                else
                {
                    if (this.dte_spif_SaleDate.EditValue == null)
                    {
                        dxErrorProvider1.SetError(this.dte_spif_SaleDate, "This field is required.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if (String.IsNullOrEmpty(this.spiffsBO1.spif_StockNumber))
                    {
                        dxErrorProvider1.SetError(this.spif_StockNumber_MemoEdit, "This field is required.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if (!ValidateSaleDate())
                    {
                        dxErrorProvider1.SetError(this.dte_spif_SaleDate, "The date is invalid.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if (loCashReceived == 0 && loSpiffCheckAmount == 0)
                    {
                        string loMsg = string.Format("The Spiff Check = {0:c} and the Cash Received = {1:c}.", loSpiffCheckAmount, loCashReceived);
                        DevExpress.XtraEditors.XtraMessageBox.Show(loMsg, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        //dxErrorProvider1.SetError(this.spif_Amount_TextEdit, "The Spiff Check amount is not 15% more than the Cash Received amount.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                        return false;
                    }
                    else if (this.spiffsBO1.spif_CashAmount > 0)
                    {

                        //decimal loCashReceived = this.spiffsBO1.spif_CashAmount;
                        //decimal loSpiffAmount = this.spiffsBO1.spif_Amount;
                        //decimal loEndOfMonthAmount = spiffsBO1.spif_EndOfMonthRegularPayAmount + spiffsBO1.spif_EndOfMonthAmount;
                        //decimal loAmount = spiffsBO1.spif_CashAmount + spiffsBO1.spif_Amount;
                        string loSpiffCheckPercentCashMultiplierString = System.Configuration.ConfigurationManager.AppSettings["SpiffCheckPercentCashMultiplier"].ToString();
                        double loPercentage = Convert.ToDouble(loSpiffCheckPercentCashMultiplierString);
                        double loCashReceived15 = loCashReceived * loPercentage;
                        if (loSpiffCheckAmount < loCashReceived15)
                        {
                            string loMsg = string.Format("The Spiff Check {0:c} must be {1:0}% more than the Cash Received {2:c}.", loSpiffCheckAmount, ((loPercentage * 100) - 100), loCashReceived);
                            DevExpress.XtraEditors.XtraMessageBox.Show(loMsg, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dxErrorProvider1.SetError(this.spif_Amount_TextEdit, "The Spiff Check amount is not 15% more than the Cash Received amount.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                            return false;
                        }
                        else
                        {
                            dxErrorProvider1.ClearErrors();
                            return true;
                        }

                    }
                    //else if (loCashReceived > loSpiffAmount)
                    //{
                    //    dxErrorProvider1.SetError(this.spif_CashAmount_TextEdit, "Cash Received is greater than the Spiff check.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                    //    return false;
                    //}
                    //else if (loCashReceived == loSpiffAmount)
                    //{
                    //    dxErrorProvider1.SetError(this.spif_CashAmount_TextEdit, "Cash Received is equal to the Spiff check.", DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical);
                    //    return false;
                    //}

                    else
                    {
                        dxErrorProvider1.ClearErrors();
                        return true;
                    }
                }
            }

            else
            {
                dxErrorProvider1.ClearErrors();
                return true;
            }
        }




        private bool ValidateSaleDate()
        {
            DateTime loSaleDate = (DateTime)this.dte_spif_SaleDate.EditValue;

            DateTime loMinDate = DateTime.Now;
            DateTime loMaxDate = DateTime.Now;

            if (GlobalMethods.ValidatePermission("Bonus Check Accounting Only Edit", false))
            {
                loMinDate = DateTime.Now.AddDays(-30);
                loMaxDate = DateTime.Now.AddDays(1);
            }
            else
            {
                loMinDate = DateTime.Now.AddDays(-7);
                loMaxDate = DateTime.Now.AddDays(1);
            }


            if (loSaleDate < loMinDate) return false;
            if (loSaleDate > loMaxDate) return false;

            return true;
        }

        #endregion

        private void btnShowIPAddress_Click(object sender, EventArgs e)
        {
        }

        
    }
}