using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JAGManager.BusinessObjects;
using JAGManager.Classes;
using System.Windows.Forms;
using System.Collections;

namespace JAGManager.Reports
{
    class SalesCompensationDetailsReportMethods
    {
        public static SalesCompensationDetailsReport GetSalesCompensationDetailsReportByPrimaryKey(int parentPrimaryKeyValue, DateTime payrollDate)
        {
            // Establish locals
            SalesCompensationDetailsReport loReport = new SalesCompensationDetailsReport();

            using (SalesCompensationDetailsReportViewBO loBO = new SalesCompensationDetailsReportViewBO())
            {
                loBO.FillBySalesCompensationPrimaryKeyValue(parentPrimaryKeyValue);

                // Set the report name
                loReport.Name = "Sales Compensation Report";

                // Fill the Unbound data table with the records from the BO
                loBO.FillUnboundDataTable();

                // Set the report record source
                loReport.DataSource = loBO.UnboundDataTable; // loBO.CurrentDataTable;
            }

            return loReport;
        }

        //public static SalesCompensationDetailsAllReport GetSalesCompensationDetailsReportByPrimaryKeyList(ArrayList salesCompensationPKs)
        //    //, DateTime payrollDate)
        //{
        //    // Establish locals
        //    SalesCompensationDetailsAllReport loReport = new SalesCompensationDetailsAllReport();

        //    using (SalesCompensationDetailsReportViewBO loBO = new SalesCompensationDetailsReportViewBO())
        //    {
        //        loBO.FillByPrimaryKeyValuesList(salesCompensationPKs);

        //         //using (SalesCompensationBO loBOCompensation = new SalesCompensationBO())
        //        //{
        //        //    loBOCompensation.FillByPrimaryKey(parentPrimaryKeyValue);
        //        //    if (loBOCompensation.Count > 0)
        //        //    {
        //        //        loReport.lbl_Paycheck_BasePay.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_PaycheckBasePay);
        //        //        loReport.lbl_Paycheck_BasePayDescription.Text = loBOCompensation.sc_CustomField_PaycheckBasePayDescription;
        //        //        loReport.lbl_Paycheck_DrawLessAdjustment.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_PaycheckPayrollDrawLessAdjustment);
        //        //        //object loChristmasClub = loBOCompensation.sc_CustomField_DetailsCommissionsChristmasClubTotal;
        //        //        loReport.lbl_Paycheck_ChristmasClub.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_DetailsCommissionsChristmasClubTotal * -1);
        //        //        loReport.lbl_Paycheck_GrossPay.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_PaycheckGrossPay);

        //        //        loReport.lbl_Other_ARTotal.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_DetailsARTotal);
        //        //        loReport.lbl_Other_SpiffTotal.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_DetailsSpiffTotal);
        //        //        loReport.lbl_Other_MonthEndSpiffTotal.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_DetailsMonthEndSpiffTotal);

        //        //        loReport.lbl_Balance_ChristmasClub.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_SalesPersonCommissionsChristmasClubBalance);
        //        //        loReport.lbl_Balance_PreviousDraw.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_SalesPersonPreviousDrawBalanceAdjustmentAmountSum);
        //        //        loReport.lbl_Balance_PayrollDrawAdjustment.Text = string.Format("{0:C2}", loBOCompensation.sc_PayrollDrawBalanceAdjustmentAmount);
        //        //        loReport.lbl_Balance_NewDraw.Text = string.Format("{0:C2}", loBOCompensation.sc_CustomField_SalesPersonDrawBalanceAdjustmentAmountSum);
        //        //    }

        //            // Set the report name
        //            loReport.Name = "Sales Compensation Report";

        //            // Set the report record source
        //            loReport.DataSource = loBO.CurrentDataTable;
        //        //}
        //    }

        //    return loReport;
        //}


        public static void EmailSalesCompensationDetailsReportByPrimaryKey_Old(int salesCompensationPK, bool includeLocationEmailRecipients)
        {
            try
            {
                // C:\\Program Files\\Jenkins Cars\\Attachments
                string loEmailAttachmentFolder = ConfigurationManager.AppSettings["AttachmentsLocation"].ToString(); //String.Format("{0}\\Attachments", Environment.CurrentDirectory);
                ArrayList loCCEmailAddressList = new ArrayList();
                SalesCompensationDetailsReport loReport = new SalesCompensationDetailsReport();
 
                using (SalesCompensationDetailsReportViewBO loBO = new SalesCompensationDetailsReportViewBO())
                {
                    loBO.FillBySalesCompensationPrimaryKeyValue(salesCompensationPK);
                    if (loBO.IsEmpty)
                    {
                        MessageBox.Show(string.Format("No record found for Sale Compensation PK {0}  Method: SalesCompensationReportMethods.EmailSalesCompensationDetailsReport()", salesCompensationPK));
                        return;
                    }

                    DateTime loNullDate = new DateTime(1800, 1, 1);

                    if (loBO.sc_sp_InactiveDate != loNullDate)
                    {
                        if (loBO.sc_sp_InactiveDate > DateTime.Now.AddDays(-1))
                        //if (loBO.sc_sp_IsInactive)
                        {
                            //MessageBox.Show(string.Format("{0} is inactive.", loBO.sc_sp_DisplayName));
                            return;
                        }
                    }

                    // Set the report name
                    loReport.Name = "Sales Compensation Report";

                    // Fill the Unbound data table with the records from the BO
                    loBO.FillUnboundDataTable();

                    // Set the report record source
                    loReport.DataSource = loBO.UnboundDataTable; // loBO.CurrentDataTable;

                    //// Assign the report to the report viewer
                    //DevExpress.XtraReports.UI.ReportPrintTool rptPrintTool = new DevExpress.XtraReports.UI.ReportPrintTool(loReport);

                    //// Display or view the report
                    //rptPrintTool.ShowPreviewDialog();


                    //return;


                    // Set the report file name
                    string loPayrollDateString = string.Format("{0}-{1}-{2}", loBO.sc_PayrollDate.Month, loBO.sc_PayrollDate.Day, loBO.sc_PayrollDate.Year);
                    var loFileName = String.Format("SalesCompensation_{0}_{1}_{2}.PDF", loBO.sc_sp_DisplayName, loBO.sc_sp_EmployeeNumber, loPayrollDateString);

                    // Combine the report file name with the folder location
                    // private string  _EmailAttachmentFolder = String.Format("{0}\\Attachments",Environment.CurrentDirectory);
                    var loFullReportFileName = System.IO.Path.Combine(loEmailAttachmentFolder, loFileName);

                    string loRecipientEmailAddress;
                    string loRecipientDisplayName;
                    string loCCEmailAddress = string.Empty;
                    string loSubject = String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1}", loBO.sc_sp_DisplayName, loPayrollDateString);
                    //string loSubject = GetEmailSubject(loBO.sc_sp_DisplayName, loBO.sc_PayrollDate);
                    string loBody = String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1} is attached.", loBO.sc_sp_DisplayName, loPayrollDateString);
                    loBody = GetEmailBodyText(loBody); //loBO.sc_sp_EmployeeNumber, loBO.sc_sp_loc_Description, loBO.sc_PayrollDate);

                    // Export the report as a PDF file
                    loReport.ExportToPdf(loFullReportFileName);


                    loRecipientEmailAddress = loBO.sc_sp_EmailAddress;// VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserEmailAddressByUserPK(Convert.ToInt32(loRecipient));
                    loRecipientDisplayName = loBO.sc_sp_DisplayName; // VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserDisplayNameByUserPK(Convert.ToInt32(loRecipient));

                    loCCEmailAddressList.Clear();

                    if (includeLocationEmailRecipients)
                    {
                        using (LocationsSalesCompensationEmailRecipientsBO loEmailBO = new LocationsSalesCompensationEmailRecipientsBO())
                        {
                            loEmailBO.FillByParentPrimaryKey(loBO.sc_sp_loc_PK);
                            if (loEmailBO.Count > 0)
                            {
                                foreach (LocationsSalesCompensationEmailRecipientsBO loEmailItemBO in loEmailBO.GetEnumerable())
                                {
                                    loCCEmailAddressList.Add(loEmailItemBO.lscer_EmailAddress);
                                }
                            }
                        }
                    }
                    //Console.WriteLine(String.Format("sc_PK {0} Email {1} for {2}", salesCompensationPK, loBO.sc_sp_DisplayName, loBO.sc_sp_EmailAddress));
     
                    ExecuteEmailWithAttachmentThread(loRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);
                 }

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

               // MessageBox.Show("Email(s) sent.");

            }
        }

        public static void EmailSalesCompensationDetailsReportForSingleSCPKChilkatDLL(Chilkat.MailMan mailMan, int salesCompensationPK, bool includeLocationEmailRecipients)
        {
            try
            {
                // C:\\Program Files\\Jenkins Cars\\Attachments
                string loEmailAttachmentFolder = ConfigurationManager.AppSettings["AttachmentsLocation"].ToString(); //String.Format("{0}\\Attachments", Environment.CurrentDirectory);
                ArrayList loCCEmailAddressList = new ArrayList();
                SalesCompensationDetailsReport loReport = new SalesCompensationDetailsReport();

                using (SalesCompensationDetailsReportViewBO loBO = new SalesCompensationDetailsReportViewBO())
                {
                    loBO.FillBySalesCompensationPrimaryKeyValue(salesCompensationPK);
                    if (loBO.IsEmpty)
                    {
                        MessageBox.Show(string.Format("No record found for Sale Compensation PK {0}  Method: SalesCompensationReportMethods.EmailSalesCompensationDetailsReport()", salesCompensationPK));
                        return;
                    }

                    DateTime loNullDate = new DateTime(1800, 1, 1);

                    if (loBO.sc_sp_InactiveDate != loNullDate)
                    {
                        if (loBO.sc_sp_InactiveDate > DateTime.Now.AddDays(-1))
                        //if (loBO.sc_sp_IsInactive)
                        {
                            //MessageBox.Show(string.Format("{0} is inactive.", loBO.sc_sp_DisplayName));
                            return;
                        }
                    }

                    // Set the report name
                    loReport.Name = "Sales Compensation Report";

                    // Fill the Unbound data table with the records from the BO
                    loBO.FillUnboundDataTable();

                    // Set the report record source
                    loReport.DataSource = loBO.UnboundDataTable; // loBO.CurrentDataTable;

                    //// Assign the report to the report viewer
                    //DevExpress.XtraReports.UI.ReportPrintTool rptPrintTool = new DevExpress.XtraReports.UI.ReportPrintTool(loReport);

                    //// Display or view the report
                    //rptPrintTool.ShowPreviewDialog();


                    //return;


                    // Set the report file name
                    string loPayrollDateString = string.Format("{0}-{1}-{2}", loBO.sc_PayrollDate.Month, loBO.sc_PayrollDate.Day, loBO.sc_PayrollDate.Year);
                    var loFileName = String.Format("SalesCompensation_{0}_{1}_{2}.PDF", loBO.sc_sp_DisplayName, loBO.sc_sp_EmployeeNumber, loPayrollDateString);

                    // Combine the report file name with the folder location
                    // private string  _EmailAttachmentFolder = String.Format("{0}\\Attachments",Environment.CurrentDirectory);
                    var loFullReportFileName = System.IO.Path.Combine(loEmailAttachmentFolder, loFileName);

                    string loRecipientEmailAddress;
                    string loRecipientDisplayName;
                    string loCCEmailAddress = string.Empty;
                    string loSubject = String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1}", loBO.sc_sp_DisplayName, loPayrollDateString);
                    //string loSubject = GetEmailSubject(loBO.sc_sp_DisplayName, loBO.sc_PayrollDate);
                    string loBody = String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1} is attached.", loBO.sc_sp_DisplayName, loPayrollDateString);
                    loBody = GetEmailBodyText(loBody); //loBO.sc_sp_EmployeeNumber, loBO.sc_sp_loc_Description, loBO.sc_PayrollDate);

                    // Export the report as a PDF file
                    loReport.ExportToPdf(loFullReportFileName);


                    loRecipientEmailAddress = loBO.sc_sp_EmailAddress;// VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserEmailAddressByUserPK(Convert.ToInt32(loRecipient));
                    loRecipientDisplayName = loBO.sc_sp_DisplayName; // VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserDisplayNameByUserPK(Convert.ToInt32(loRecipient));

                    loCCEmailAddressList.Clear();

                    //if (includeLocationEmailRecipients)
                    //{
                    //    using (LocationsSalesCompensationEmailRecipientsBO loEmailBO = new LocationsSalesCompensationEmailRecipientsBO())
                    //    {
                    //        loEmailBO.FillByParentPrimaryKey(loBO.sc_sp_loc_PK);
                    //        if (loEmailBO.Count > 0)
                    //        {
                    //            foreach (LocationsSalesCompensationEmailRecipientsBO loEmailItemBO in loEmailBO.GetEnumerable())
                    //            {
                    //                loCCEmailAddressList.Add(loEmailItemBO.lscer_EmailAddress);
                    //            }
                    //        }
                    //    }
                    //}
                    //Console.WriteLine(String.Format("sc_PK {0} Email {1} for {2}", salesCompensationPK, loBO.sc_sp_DisplayName, loBO.sc_sp_EmailAddress));

                    //ExecuteEmailWithAttachmentThread(loRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);
                    SendEmailWithAttachmentChilkatDLL(mailMan, loRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);
                }

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

                // MessageBox.Show("Email(s) sent.");

            }
        }


        public static void EmailDrawBalanceReportByPayrollDateAndLocation_Old( DateTime payrollDate, int locationPK, string location)
        {
            try
            {
                int loWaitTimeInSeconds = 0;


                // C:\\Program Files\\Jenkins Cars\\Attachments
                string loEmailAttachmentFolder = ConfigurationManager.AppSettings["AttachmentsLocation"].ToString(); //String.Format("{0}\\Attachments", Environment.CurrentDirectory);
                ArrayList loCCEmailAddressList = new ArrayList();

                DrawBalanceReport loReport = new DrawBalanceReport();

                // Set the report name
                loReport.Name = "Draw Balance Report";

                using (DrawBalanceReportViewBO loBO = new DrawBalanceReportViewBO())
                {

                    // Fill the Unbound data table with the records from the BO
                    loBO.FillByPayrollDateAndLocationPK(payrollDate, locationPK);

                    // Set the report record source
                    loReport.DataSource = loBO.CurrentDataTable;

                    //Classes.Queries.DisplayGridView(loBO.UnboundDataTable, "UnboundDataTable");

                    // Assign the report to the report viewer
                    //DevExpress.XtraReports.UI.ReportPrintTool rptPrintTool = new DevExpress.XtraReports.UI.ReportPrintTool(loReport);

                    // Display or view the report
                    //rptPrintTool.ShowPreviewDialog();
 

                    // Set the report file name
                    string loPayrollDateString = string.Format("{0}-{1}-{2}", payrollDate.Month, payrollDate.Day, payrollDate.Year);
                    var loFileName = String.Format("DrawBalance_{0}_PayrollDate_{1}.PDF", location, loPayrollDateString);

                    // Combine the report file name with the folder location
                    // private string  _EmailAttachmentFolder = String.Format("{0}\\Attachments",Environment.CurrentDirectory);
                    var loFullReportFileName = System.IO.Path.Combine(loEmailAttachmentFolder, loFileName);

                    string loPrimaryRecipientEmailAddress = string.Empty;
                    string loPrimaryRecipientDisplayName = string.Empty;
                    string loCCEmailAddress = string.Empty;
                    string loBody = String.Format("Draw Balance Report for '{0}' for Payroll Week Ending {1} is attached.", location, loPayrollDateString);
                    string loSubject = String.Format("Draw Balance Report for '{0}' for Payroll Week Ending {1}", location, loPayrollDateString);

                    // Export the report as a PDF file
                    loReport.ExportToPdf(loFullReportFileName);

                    //DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("Saved {0}", fullFileName));


                    loCCEmailAddressList.Clear();

                    using (LocationsSalesCompensationEmailRecipientsBO loEmailBO = new LocationsSalesCompensationEmailRecipientsBO())
                    {
                        loEmailBO.FillByParentPrimaryKey(locationPK);
                        if (loEmailBO.Count > 0)
                        {
                            loWaitTimeInSeconds += 3;

                            foreach (LocationsSalesCompensationEmailRecipientsBO loEmailItemBO in loEmailBO.GetEnumerable())
                            {
                                //Console.WriteLine(String.Format("Email Record {0} for {1}", loEmailItemBO.lscer_EmailAddress, loBO.sc_sp_loc_Description));
                                if (String.IsNullOrEmpty(loPrimaryRecipientEmailAddress))
                                {
                                    loPrimaryRecipientEmailAddress = loEmailBO.lscer_EmailAddress;
                                    loPrimaryRecipientDisplayName = loEmailBO.lscer_EmailAddress; 
                                    loBody = GetEmailBodyText(loBody);
                                }
                                else
                                //if (loPrimaryRecipientEmailAddress != loEmailItemBO.lscer_EmailAddress)
                                {
                                    //Console.WriteLine(String.Format("          CC {0} for {1}", loEmailItemBO.lscer_EmailAddress ,loBO.sc_sp_loc_Description ));
                                    if (!string.IsNullOrEmpty(loEmailItemBO.lscer_EmailAddress))
                                        loCCEmailAddressList.Add(loEmailItemBO.lscer_EmailAddress);
                                }
                            }

                            // Send email 
                            if (!String.IsNullOrEmpty(loPrimaryRecipientEmailAddress))
                            {
                                //Console.WriteLine(String.Format("     Email Primary {0} for {1}",  loPrimaryRecipientEmailAddress, loBO.sc_sp_loc_Description ));
                                ExecuteEmailWithAttachmentThread(loPrimaryRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);
                            }

                        }
                    }
                }


                // Wait for emails to finishing sending before allowing user to close form or app.
                System.Threading.Thread.Sleep(loWaitTimeInSeconds * 1000);

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

                // MessageBox.Show("Email(s) sent.");

            }
        }

        public static void EmailDrawBalanceReportByPayrollDateAndLocationChilkatDLL(Chilkat.MailMan mailMan, DateTime payrollDate, int locationPK, string location)
        {
            try
            {
                int loWaitTimeInSeconds = 0;


                // C:\\Program Files\\Jenkins Cars\\Attachments
                string loEmailAttachmentFolder = ConfigurationManager.AppSettings["AttachmentsLocation"].ToString(); //String.Format("{0}\\Attachments", Environment.CurrentDirectory);
                ArrayList loCCEmailAddressList = new ArrayList();

                DrawBalanceReport loReport = new DrawBalanceReport();

                // Set the report name
                loReport.Name = "Draw Balance Report";

                using (DrawBalanceReportViewBO loBO = new DrawBalanceReportViewBO())
                {

                    // Fill the Unbound data table with the records from the BO
                    loBO.FillByPayrollDateAndLocationPK(payrollDate, locationPK);

                    // Set the report record source
                    loReport.DataSource = loBO.CurrentDataTable;

                    //Classes.Queries.DisplayGridView(loBO.UnboundDataTable, "UnboundDataTable");

                    // Assign the report to the report viewer
                    //DevExpress.XtraReports.UI.ReportPrintTool rptPrintTool = new DevExpress.XtraReports.UI.ReportPrintTool(loReport);

                    // Display or view the report
                    //rptPrintTool.ShowPreviewDialog();


                    // Set the report file name
                    string loPayrollDateString = string.Format("{0}-{1}-{2}", payrollDate.Month, payrollDate.Day, payrollDate.Year);
                    var loFileName = String.Format("DrawBalance_{0}_PayrollDate_{1}.PDF", location, loPayrollDateString);

                    // Combine the report file name with the folder location
                    // private string  _EmailAttachmentFolder = String.Format("{0}\\Attachments",Environment.CurrentDirectory);
                    var loFullReportFileName = System.IO.Path.Combine(loEmailAttachmentFolder, loFileName);

                    string loPrimaryRecipientEmailAddress = string.Empty;
                    string loPrimaryRecipientDisplayName = string.Empty;
                    string loCCEmailAddress = string.Empty;
                    string loBody = String.Format("Draw Balance Report for '{0}' for Payroll Week Ending {1} is attached.", location, loPayrollDateString);
                    string loSubject = String.Format("Draw Balance Report for '{0}' for Payroll Week Ending {1}", location, loPayrollDateString);

                    // Export the report as a PDF file
                    loReport.ExportToPdf(loFullReportFileName);

                    //DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("Saved {0}", fullFileName));


                    loCCEmailAddressList.Clear();

                    using (LocationsSalesCompensationEmailRecipientsBO loEmailBO = new LocationsSalesCompensationEmailRecipientsBO())
                    {
                        loEmailBO.FillByParentPrimaryKey(locationPK);
                        if (loEmailBO.Count > 0)
                        {
                            loWaitTimeInSeconds += 3;

                            foreach (LocationsSalesCompensationEmailRecipientsBO loEmailItemBO in loEmailBO.GetEnumerable())
                            {
                                //Console.WriteLine(String.Format("Email Record {0} for {1}", loEmailItemBO.lscer_EmailAddress, loBO.sc_sp_loc_Description));
                                if (String.IsNullOrEmpty(loPrimaryRecipientEmailAddress))
                                {
                                    loPrimaryRecipientEmailAddress = loEmailBO.lscer_EmailAddress;
                                    loPrimaryRecipientDisplayName = loEmailBO.lscer_EmailAddress;
                                    loBody = GetEmailBodyText(loBody);
                                }
                                else
                                //if (loPrimaryRecipientEmailAddress != loEmailItemBO.lscer_EmailAddress)
                                {
                                    //Console.WriteLine(String.Format("          CC {0} for {1}", loEmailItemBO.lscer_EmailAddress ,loBO.sc_sp_loc_Description ));
                                    if (!string.IsNullOrEmpty(loEmailItemBO.lscer_EmailAddress))
                                        loCCEmailAddressList.Add(loEmailItemBO.lscer_EmailAddress);
                                }
                            }

                            // Send email 
                            if (!String.IsNullOrEmpty(loPrimaryRecipientEmailAddress))
                            {
                                //Console.WriteLine(String.Format("     Email Primary {0} for {1}",  loPrimaryRecipientEmailAddress, loBO.sc_sp_loc_Description ));
                                //ExecuteEmailWithAttachment(loPrimaryRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);
                                SendEmailWithAttachmentChilkatDLL(mailMan, loPrimaryRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);
                            }

                        }
                    }
                }


                // Wait for emails to finishing sending before allowing user to close form or app.
                System.Threading.Thread.Sleep(loWaitTimeInSeconds * 1000);

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

                // MessageBox.Show("Email(s) sent.");

            }
        }


        public static void EmailSalesCompensationDetailsReportByPrimaryKeyList(ArrayList salesCompensationPKs, int scLocationPK, bool isSendEmailsToSalesPeople, bool isIncludeLocationEmailRecipients)
        {
            try
            {
                int loWaitTimeInSeconds = 0;

                if (isSendEmailsToSalesPeople)
                {
                    // Send an email to the each Sales Compensation Record's sales person
                    foreach (int loSalesCompensationPK in salesCompensationPKs)
                    {
                        EmailSalesCompensationDetailsReportByPrimaryKey_Old(loSalesCompensationPK, false);
                        loWaitTimeInSeconds += 3;
                    }
                }


                if (!isIncludeLocationEmailRecipients) return;

                // C:\\Program Files\\Jenkins Cars\\Attachments
                string loEmailAttachmentFolder = ConfigurationManager.AppSettings["AttachmentsLocation"].ToString(); //String.Format("{0}\\Attachments", Environment.CurrentDirectory);
                ArrayList loCCEmailAddressList = new ArrayList();

                using (SalesCompensationDetailsReportViewBO loBO = new SalesCompensationDetailsReportViewBO())
                {
                    loBO.FillByPrimaryKeyValuesListAndOrderByLastName(salesCompensationPKs);
                    if (loBO.IsEmpty)
                    {
                        MessageBox.Show("Unexpected Error: No records found.  Method: SalesCompensationReportMethods.EmailSalesCompensationDetailsReportByPrimaryKeyList()");
                        return;
                    }


                    SalesCompensationDetailsReport loReport = new SalesCompensationDetailsReport();

                    // Set the report name
                    loReport.Name = "Sales Compensation Report";

                    // Fill the Unbound data table with the records from the BO
                    loBO.FillUnboundDataTable();

                    // Set the report record source
                    loReport.DataSource = loBO.UnboundDataTable; // loBO.CurrentDataTable;

                    // Set the report file name
                    string loPayrollDateString = string.Format("{0}-{1}-{2}", loBO.sc_PayrollDate.Month, loBO.sc_PayrollDate.Day, loBO.sc_PayrollDate.Year);
                    var loFileName = String.Format("SalesCompensation_{0}_PayrollDate_{1}.PDF", loBO.sc_sp_loc_Description, loPayrollDateString);

                    // Combine the report file name with the folder location
                    // private string  _EmailAttachmentFolder = String.Format("{0}\\Attachments",Environment.CurrentDirectory);
                    var loFullReportFileName = System.IO.Path.Combine(loEmailAttachmentFolder, loFileName);

                    string loPrimaryRecipientEmailAddress = string.Empty;
                    string loPrimaryRecipientDisplayName = string.Empty;
                    string loCCEmailAddress = string.Empty;
                    string loBody = String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1} is attached.", loBO.sc_sp_loc_Description, loPayrollDateString); 
                    string loSubject = String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1}", loBO.sc_sp_loc_Description, loPayrollDateString); 

                    // Export the report as a PDF file
                    loReport.ExportToPdf(loFullReportFileName);

                    //DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("Saved {0}", fullFileName));

 
                    loCCEmailAddressList.Clear();

                    using (LocationsSalesCompensationEmailRecipientsBO loEmailBO = new LocationsSalesCompensationEmailRecipientsBO())
                    {
                        loEmailBO.FillByParentPrimaryKey(scLocationPK);
                        if (loEmailBO.Count > 0)
                        {
                            loWaitTimeInSeconds += 3;

                            foreach (LocationsSalesCompensationEmailRecipientsBO loEmailItemBO in loEmailBO.GetEnumerable())
                            {
                                //Console.WriteLine(String.Format("Email Record {0} for {1}", loEmailItemBO.lscer_EmailAddress, loBO.sc_sp_loc_Description));
                                if (String.IsNullOrEmpty(loPrimaryRecipientEmailAddress))
                                {
                                    loPrimaryRecipientEmailAddress = loEmailBO.lscer_EmailAddress;// VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserEmailAddressByUserPK(Convert.ToInt32(loRecipient));
                                    loPrimaryRecipientDisplayName = loEmailBO.lscer_EmailAddress; // VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserDisplayNameByUserPK(Convert.ToInt32(loRecipient));
                                    loBody = GetEmailBodyText(loBody); // loBO.sc_sp_EmployeeNumber, loBO.sc_sp_loc_Description, loBO.sc_PayrollDate);
                                }
                                else
                                //if (loPrimaryRecipientEmailAddress != loEmailItemBO.lscer_EmailAddress)
                                {
                                    //Console.WriteLine(String.Format("          CC {0} for {1}", loEmailItemBO.lscer_EmailAddress ,loBO.sc_sp_loc_Description ));
                                    if (!string.IsNullOrEmpty(loEmailItemBO.lscer_EmailAddress))
                                        loCCEmailAddressList.Add(loEmailItemBO.lscer_EmailAddress);
                                }
                            }

                            // Send email 
                            if (!String.IsNullOrEmpty(loPrimaryRecipientEmailAddress))
                            {
                                //Console.WriteLine(String.Format("     Email Primary {0} for {1}",  loPrimaryRecipientEmailAddress, loBO.sc_sp_loc_Description ));
                                ExecuteEmailWithAttachmentThread(loPrimaryRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);
                            }

                        }
                    }
                }

                // Wait for emails to finishing sending before allowing user to close form or app.
                System.Threading.Thread.Sleep(loWaitTimeInSeconds * 1000);

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

                // MessageBox.Show("Email(s) sent.");

            }
        }

        public static void EmailSalesCompensationDetailsReportBySingleLocationForSCPksListChilkatDLL(Chilkat.MailMan mailMan, ArrayList salesCompensationPKs, int scLocationPK, bool isSendEmailsToSalesPeople, bool isIncludeLocationEmailRecipients)
        {
            try
            {
                int loWaitTimeInSeconds = 0;


                    if (isSendEmailsToSalesPeople)
                    {
                        // Send an email to the each Sales Compensation Record's sales person
                        foreach (int loSalesCompensationPK in salesCompensationPKs)
                        {
                            //EmailSalesCompensationDetailsReportByPrimaryKey(loSalesCompensationPK, false);
                            EmailSalesCompensationDetailsReportForSingleSCPKChilkatDLL(mailMan, loSalesCompensationPK, false);
                            loWaitTimeInSeconds += 3;
                        }
                    }


                    if (!isIncludeLocationEmailRecipients) return;

                    // C:\\Program Files\\Jenkins Cars\\Attachments
                    string loEmailAttachmentFolder = ConfigurationManager.AppSettings["AttachmentsLocation"].ToString(); //String.Format("{0}\\Attachments", Environment.CurrentDirectory);
                    ArrayList loCCEmailAddressList = new ArrayList();

                    using (SalesCompensationDetailsReportViewBO loBO = new SalesCompensationDetailsReportViewBO())
                    {
                        loBO.FillByPrimaryKeyValuesListAndOrderByLastName(salesCompensationPKs);
                        if (loBO.IsEmpty)
                        {
                            MessageBox.Show("Unexpected Error: No records found.  Method: SalesCompensationReportMethods.EmailSalesCompensationDetailsReportByPrimaryKeyList()");
                            return;
                        }


                        SalesCompensationDetailsReport loReport = new SalesCompensationDetailsReport();

                        // Set the report name
                        loReport.Name = "Sales Compensation Report";

                        // Fill the Unbound data table with the records from the BO
                        loBO.FillUnboundDataTable();

                        // Set the report record source
                        loReport.DataSource = loBO.UnboundDataTable; // loBO.CurrentDataTable;

                        // Set the report file name
                        string loPayrollDateString = string.Format("{0}-{1}-{2}", loBO.sc_PayrollDate.Month, loBO.sc_PayrollDate.Day, loBO.sc_PayrollDate.Year);
                        var loFileName = String.Format("SalesCompensation_{0}_PayrollDate_{1}.PDF", loBO.sc_sp_loc_Description, loPayrollDateString);

                        // Combine the report file name with the folder location
                        // private string  _EmailAttachmentFolder = String.Format("{0}\\Attachments",Environment.CurrentDirectory);
                        var loFullReportFileName = System.IO.Path.Combine(loEmailAttachmentFolder, loFileName);

                        string loPrimaryRecipientEmailAddress = string.Empty;
                        string loPrimaryRecipientDisplayName = string.Empty;
                        string loCCEmailAddress = string.Empty;
                        string loBody = String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1} is attached.", loBO.sc_sp_loc_Description, loPayrollDateString);
                        string loSubject = String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1}", loBO.sc_sp_loc_Description, loPayrollDateString);

                        // Export the report as a PDF file
                        loReport.ExportToPdf(loFullReportFileName);

                        //DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("Saved {0}", fullFileName));


                        loCCEmailAddressList.Clear();

                        using (LocationsSalesCompensationEmailRecipientsBO loEmailBO = new LocationsSalesCompensationEmailRecipientsBO())
                        {
                            loEmailBO.FillByParentPrimaryKey(scLocationPK);
                            if (loEmailBO.Count > 0)
                            {
                                loWaitTimeInSeconds += 3;

                                foreach (LocationsSalesCompensationEmailRecipientsBO loEmailItemBO in loEmailBO.GetEnumerable())
                                {
                                    //Console.WriteLine(String.Format("Email Record {0} for {1}", loEmailItemBO.lscer_EmailAddress, loBO.sc_sp_loc_Description));
                                    if (String.IsNullOrEmpty(loPrimaryRecipientEmailAddress))
                                    {
                                        loPrimaryRecipientEmailAddress = loEmailBO.lscer_EmailAddress;// VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserEmailAddressByUserPK(Convert.ToInt32(loRecipient));
                                        loPrimaryRecipientDisplayName = loEmailBO.lscer_EmailAddress; // VariablesConstants.UsersDetailsViewBO_FilledByActiveOrderedByUserName.GetUserDisplayNameByUserPK(Convert.ToInt32(loRecipient));
                                        loBody = GetEmailBodyText(loBody); // loBO.sc_sp_EmployeeNumber, loBO.sc_sp_loc_Description, loBO.sc_PayrollDate);
                                    }
                                    else
                                    //if (loPrimaryRecipientEmailAddress != loEmailItemBO.lscer_EmailAddress)
                                    {
                                        //Console.WriteLine(String.Format("          CC {0} for {1}", loEmailItemBO.lscer_EmailAddress ,loBO.sc_sp_loc_Description ));
                                        if (!string.IsNullOrEmpty(loEmailItemBO.lscer_EmailAddress))
                                            loCCEmailAddressList.Add(loEmailItemBO.lscer_EmailAddress);
                                    }
                                }

                                // Send email 
                                if (!String.IsNullOrEmpty(loPrimaryRecipientEmailAddress))
                                {
                                    //Console.WriteLine(String.Format("     Email Primary {0} for {1}",  loPrimaryRecipientEmailAddress, loBO.sc_sp_loc_Description ));
                                    //ExecuteEmailWithAttachmentThread(loPrimaryRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);
                                    SendEmailWithAttachmentChilkatDLL(mailMan, loPrimaryRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);
                                }

                            }
                        }
                    }

                    // Wait for emails to finishing sending before allowing user to close form or app.
                    //System.Threading.Thread.Sleep(loWaitTimeInSeconds * 1000);
         
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

                // MessageBox.Show("Email(s) sent.");

            }
        }

 
        private static void ExecuteEmailWithAttachmentThread(string emailAddress, ArrayList ccEmailAddress, string subject, string body, string attachmentFileName)
        {
            // Send the email on a separate thread so the program does not have to wait for the email to be sent.
            System.Threading.Thread loThread = new System.Threading.Thread(() => SendEmailWithAttachment_Old(emailAddress, ccEmailAddress, subject, body, attachmentFileName));
            loThread.Start();
        }

        private static string GetEmailBodyText(string bodyDetailDescription) //string employeeNumber, string location, DateTime payrollDate)
        {
            // Establish local variables
            StringBuilder loBody = new StringBuilder();
            loBody.AppendLine(bodyDetailDescription);
            loBody.AppendLine(String.Empty);
            loBody.AppendLine(String.Empty);
            loBody.AppendLine(String.Format("***** Please DO NOT reply to this email.  If you have any questions, please contact the payroll department. ******"));
            //loBody.AppendLine(String.Format("Employee Number:  {0}", employeeNumber));
            //loBody.AppendLine(String.Format("Employee Location: {0}", location));
            //loBody.AppendLine(String.Format("Payroll Week Ending:  {0}", payrollDate));
            //loBody.AppendLine(String.Empty);
            //loBody.AppendLine("-----------------------------------------------------------");
            //loBody.AppendLine(String.Empty);


            // Append user and workflow department info to the body string
            //loBody.AppendLine(String.Format("This message is intended for user '{0}'", userName));
 

            return loBody.ToString();
        }

        //private static string GetEmailSubject(string username, DateTime payrollDate)
        //{
        //    // Determine if the record is new
        //    //if (this.salesCompensationBO1.sc_RowVersion == 0)
        //    return String.Format("Sales Compensation Report for '{0}' for Payroll Week Ending {1} is attached.", username, payrollDate.ToShortDateString());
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

        private static void SendEmailWithAttachment_Old(string emailAddress, ArrayList ccEmailAddressList, string subject, string body, string attachmentFileName)
        {
            try
            {
                // Instantiate the email class with the attachment information
                Classes.Email loEmail = new Email(attachmentFileName);

                // Assigned additional class properties
                loEmail.AccountSourceType = Email.AccountSource.SystemNotifications;
                loEmail.ToAddress = emailAddress;
                loEmail.CCAddressList = ccEmailAddressList;
                loEmail.Subject = subject;
                loEmail.Body = body;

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

        
        
        
        private static void SendEmailWithAttachmentChilkatDLL(Chilkat.MailMan mailMan, string emailAddress, ArrayList ccEmailAddressList, string subject, string body, string attachmentFileName)
        {
           bool successSend;

           if (!GlobalMethods.IsEmailValid(emailAddress))
           {
               //MessageBox.Show(string.Format("Bad Email address {0}", emailAddress));
               return;
           }

            Chilkat.Email loChilkatEmail = new Chilkat.Email();

            loChilkatEmail.Subject = subject;
            loChilkatEmail.Body = string.Format("{0}\n\n Sent to {1}", body, emailAddress);

            loChilkatEmail.From = GlobalVariablesConstants.SMTPAccountName_SystemNotifications; //textEditSMTPAccountNameDLL.Text;
            successSend = loChilkatEmail.AddTo(emailAddress, emailAddress);

            if (ccEmailAddressList.Count > 0)
            {
                StringBuilder loCC = new StringBuilder();
                foreach (string ccEmail in ccEmailAddressList)
                {
                    if (GlobalMethods.IsEmailValid(ccEmail))
                    {
                        loCC.Append(ccEmail);
                        loCC.Append(",");
                    }
                    else
                    {
                        //MessageBox.Show(string.Format("Bad Email address {0}", ccEmail));
                    }
                }
                //Console.WriteLine(loCC.ToString());
                loChilkatEmail.AddMultipleCC(loCC.ToString());
            }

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


        public static void EmailSalesCompensationDetailsReportToEmailAddressByPrimaryKeyList(string emailAddress, ArrayList salesCompensationPKs) // int scLocationPK, bool isSendEmailsToSalesPeople, bool isIncludeLocationEmailRecipients)
        {
            try
            {
                int loWaitTimeInSeconds = 3;


                // C:\\Program Files\\Jenkins Cars\\Attachments
                string loEmailAttachmentFolder = ConfigurationManager.AppSettings["AttachmentsLocation"].ToString(); //String.Format("{0}\\Attachments", Environment.CurrentDirectory);
                ArrayList loCCEmailAddressList = new ArrayList();

                using (SalesCompensationDetailsReportViewBO loBO = new SalesCompensationDetailsReportViewBO())
                {
                    loBO.FillByPrimaryKeyValuesListAndOrderByLastName(salesCompensationPKs);
                    if (loBO.IsEmpty)
                    {
                        MessageBox.Show("Unexpected Error: No records found.  Method: SalesCompensationReportMethods.EmailSalesCompensationDetailsReportByPrimaryKeyList()");
                        return;
                    }

                    SalesCompensationDetailsReport loReport = new SalesCompensationDetailsReport();

                    // Set the report name
                    loReport.Name = "Sales Compensation Report";

                    // Fill the Unbound data table with the records from the BO
                    loBO.FillUnboundDataTable();

                    // Set the report record source
                    loReport.DataSource = loBO.UnboundDataTable; // loBO.CurrentDataTable;

                    // Set the report file name
                    string loCurrentDateString = string.Format("{0}-{1}-{2}", DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Year);
                    var loFileName = String.Format("SalesCompensationReport_{0}.PDF", loCurrentDateString);

                    // Combine the report file name with the folder location
                    // private string  _EmailAttachmentFolder = String.Format("{0}\\Attachments",Environment.CurrentDirectory);
                    var loFullReportFileName = System.IO.Path.Combine(loEmailAttachmentFolder, loFileName);

                    string loPrimaryRecipientEmailAddress = emailAddress;
                    string loPrimaryRecipientDisplayName = emailAddress;
                    string loCCEmailAddress = string.Empty;
                    string loBody = String.Format("Sales Compensation Report is attached.");
                    string loSubject = String.Format("Sales Compensation Report");

                    // Export the report as a PDF file
                    loReport.ExportToPdf(loFullReportFileName);

                    ExecuteEmailWithAttachmentThread(loPrimaryRecipientEmailAddress, loCCEmailAddressList, loSubject, loBody, loFullReportFileName);

                }

                // Wait for emails to finishing sending before allowing user to close form or app.
                System.Threading.Thread.Sleep(loWaitTimeInSeconds * 1000);

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

                // MessageBox.Show("Email(s) sent.");

            }
        }

    }
}
