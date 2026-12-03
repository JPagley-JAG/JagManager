using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using MicroFour.StrataFrame.Security;
using JAGManager.Classes;
using JAGManager.BusinessObjects;

namespace JAGManager.Forms
{
    public partial class MainMDIForm : DevExpress.XtraEditors.XtraForm
    {
        public MainMDIForm()
        {
            InitializeComponent();
        }

        private void mnuTools_RoleBaseSecurityEditor_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (SecurityBasics.CurrentUser.IsAdministrator)
            {
                this.Cursor = Cursors.WaitCursor;
                MicroFour.StrataFrame.Security.SecurityDialog frm = new MicroFour.StrataFrame.Security.SecurityDialog(true, true);
                frm.ShowDialog();
                this.Cursor = Cursors.Default;
            }
            else
            {
                // VariablesConstants.MSG_MESSAGE_BOX_TITLE
                DevExpress.XtraEditors.XtraMessageBox.Show("Access denied. You must be an administrator to access the security system.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void MainMDIForm_Load(object sender, EventArgs e)
        {
            string loIPAddress = GlobalMethods.GetPublicIPAddress();
            this.Text = String.Format("{0} ( {1} )", GlobalVariablesConstants.ApplicationTitleWithUserName, loIPAddress);


            this.UnlockChilkatEmailLicense();

        }

        private void mnuFile_Exit_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Application.Exit();
        }

        private void toolBarSalesCompensation_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if user has RBS permissions to edit time event
            if (!GlobalMethods.ValidatePermission("Sales Compensation Edit", true))
                return;

            this.Cursor = Cursors.WaitCursor;
            SalesCompensationEntryForm frm = new SalesCompensationEntryForm();
            //frm.ShowDialog();
            this.OpenMDIForm(frm, true);
            this.Cursor = Cursors.Default;
        }

        private void OpenMDIForm(System.Windows.Forms.Form frm, bool isMaximized)
        {
            frm.MdiParent = this;
            frm.StartPosition = FormStartPosition.CenterParent;
            if (isMaximized)
            {
                frm.WindowState = FormWindowState.Maximized;
            }
            frm.Show();
        }

        private void mnuHelp_About_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (AboutBox loDlg = new AboutBox())
            {
                loDlg.ShowDialog();
            }
        }

        private void mnuHelp_SalesCompensationCalculator_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            SalesCompensationCalculatorForm frm = new SalesCompensationCalculatorForm();
            frm.ShowDialog();
            this.OpenMDIForm(frm, false);

            //using (SalesPeopleSearchDialog loDlg = new SalesPeopleSearchDialog())
            //{
            //    if (loDlg.ShowDialog() == DialogResult.OK)
            //    {
            //        MessageBox.Show(string.Format("{0}",loDlg.SalesPersonPK));
            //    }
            //}
        }

        private void mnuTools_Maintenance_SalesPeople_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if user has RBS permissions to edit time event
            if (!GlobalMethods.ValidatePermission("Sales People Edit", true))
                return;

            this.Cursor = Cursors.WaitCursor;
            using (SalesPeopleMaintenanceForm frm = new SalesPeopleMaintenanceForm())
            {
                frm.ShowDialog();
            }
            this.Cursor = Cursors.Default;
        }

        private void mnuTools_Maintenance_Locations_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if user has RBS permissions to edit time event
            if (!GlobalMethods.ValidatePermission("Locations Edit", true))
                return;

            using (LocationsMaintenanceForm frm = new LocationsMaintenanceForm())
            {
                frm.ShowDialog();
            }
        }

        private void mnuHelp_EmailSettings_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            if (SecurityBasics.CurrentUser.IsAdministrator)
            {
                this.Cursor = Cursors.WaitCursor;
                using (EmailSettingsDialog frm = new EmailSettingsDialog())
                {
                    frm.ShowDialog();
                } this.Cursor = Cursors.Default;
            }
            else
            {
                // VariablesConstants.MSG_MESSAGE_BOX_TITLE
                DevExpress.XtraEditors.XtraMessageBox.Show("Access denied. You must be an administrator to access the security system.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
 
        }

        private void mnuTools_Maintenance_InternetMTDReportLockedMonths_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {            
            // Determine if user has RBS permissions to edit time event
            if (!GlobalMethods.ValidatePermission("Internet MTD Report Locked Month Dates Edit", true))
                return;

            this.Cursor = Cursors.WaitCursor;
            using (InternertSalesLockedMonthDatesMaintenanceForm frm = new InternertSalesLockedMonthDatesMaintenanceForm())
            {
                frm.ShowDialog();
            }
            this.Cursor = Cursors.Default;
        }

        private void toolBarBonusCheckAproval_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.OpenSpiffAppovalForm();
        }

        private void mnuBonusChecks_Approval_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.OpenSpiffAppovalForm();
        }

        private void OpenSpiffAppovalForm()
        {
            // Determine if user has RBS permissions to edit time event
            if(!GlobalMethods.ValidatePermission("Bonus Check View All", false))
            {
                if (!GlobalMethods.ValidatePermission("Bonus Check Approval Edit", false))
                {
                    if (!GlobalMethods.ValidatePermission("Bonus Check Verification Edit", true))
                    {
                        return;
                    }
                }
                    
            }

            this.Cursor = Cursors.WaitCursor;
            SpiffsApprovalForm loFrm = new SpiffsApprovalForm();
            this.OpenMDIForm(loFrm, true);
            this.Cursor = Cursors.Default;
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


        private void OpenSpiffAppovalHistoryForm()
        {
            // Determine if user has RBS permissions to edit time event
            // Determine if user has RBS permissions to edit time event
            if (!GlobalMethods.ValidatePermission("Bonus Check View All", false))
            {
                if (!GlobalMethods.ValidatePermission("Bonus Check Approval Edit", false))
                {
                    if (!GlobalMethods.ValidatePermission("Bonus Check Verification Edit", true))
                    {
                        return;
                    }
                }
            }           
            this.Cursor = Cursors.WaitCursor;
            SpiffsApprovalHistoryForm loFrm = new SpiffsApprovalHistoryForm();
            this.OpenMDIForm(loFrm, true);
            this.Cursor = Cursors.Default;
        }

        private void mnuBonusChecks_ApprovalHistory_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.OpenSpiffAppovalHistoryForm();
        }

        private void mnuBonusChecks_Add_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (SpiffsEntryForm loForm = new SpiffsEntryForm(false, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK))
            {
                loForm.ShowDialog();
            }
            //MessageBox.Show("Feature to be added.");
        }

        private void mnuHelp_Test_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            using (SpiffsEntryForm loForm = new SpiffsEntryForm(true, MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK, 28))
            {
                loForm.ShowDialog();
            }
        }

        private void toolBarInternetSales_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

            this.OpenInternetSalesEntryForm();
        }


        private void OpenInternetSalesEntryForm()
        {
            // Determine if user has RBS permissions to edit time event
            if (!GlobalMethods.ValidatePermission("Internet MTD Report Edit", true))
            {
                return;
            }
            this.Cursor = Cursors.WaitCursor;
            InternetSalesEntryForm loFrm = new InternetSalesEntryForm(new DateTime(2016, 1,1), new DateTime(2050, 1,1));
            this.OpenMDIForm(loFrm, true);
            this.Cursor = Cursors.Default;
        }

        private void mnuTools_SalesCompensationExport_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Determine if user has RBS permissions to edit time event
            //if (!GlobalMethods.ValidatePermission("Internet MTD Report Edit", true))
            //{
                this.Cursor = Cursors.WaitCursor;
                SalesCompensationExportForm loFrm = new SalesCompensationExportForm(); //(new DateTime(2016, 1, 1), new DateTime(2050, 1, 1));
                this.OpenMDIForm(loFrm, true);
                this.Cursor = Cursors.Default;
            //}

        }
    }
}