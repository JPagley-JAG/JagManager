using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using MicroFour.StrataFrame.Security;
using JAGManager.BusinessObjects;
//using System.Net.Mail;
using DevExpress.XtraRichEdit;
using DevExpress.Utils;
using DevExpress.Office.Services;
//using System.Net.Mime;
using System.IO;
using DevExpress.XtraRichEdit.Export;
using DevExpress.XtraRichEdit.Export.Html;
using System.Net;
using DevExpress.Office.Utils;
using DevExpress.XtraRichEdit.Services;
using JAGManager.Classes;
using System.Threading.Tasks;



namespace JAGManager.Forms
{
    public partial class EmailSettingsDialog : MicroFour.StrataFrame.UI.Windows.Forms.StandardForm
    {
        public EmailSettingsDialog()
        {
            InitializeComponent();
        }
  

#region Module Variables

 //   string _smtpServer = "pod51010.outlook.com"; //"smtp.gmail.com";    
	//int  _smptServerPortNumber = 587;
	//string _smtpAccountName = "jeff@JAGManager.com"; //"businesshelpware@gmail.com"; //pagleyj@gmail.com
	//string _smtpAccountPassword = "Jenkins1800$"; //"bhadmin8151"; //"concetta8151";
 //   string _smtpEmailAddress = "jeff@JAGManager.com"; //"businesshelpware@gmail.com";
	string _emailAttachment = string.Empty;
	string _emailToAddress = string.Empty;
    string _emailSubject = string.Empty;
    string _emailBody = string.Empty;

    JAGManager.Classes.Email _Email = new Email();

	System.Collections.ArrayList _emailToList = new System.Collections.ArrayList();
    System.Collections.ArrayList _emailCCList = new System.Collections.ArrayList();

	#endregion


    private void EmailDialog_Load(object sender, EventArgs e)
    {

        if (SecurityBasics.CurrentUser.UserName == "jpagley")
        {

            this.textEditSMTPServerExternal.EditValue = _Email.SMTPHostAddress_External; // ConfigurationManager.AppSettings["SendMailSMTPHostAddress"].ToString(); //"pod51010.outlook.com"; //"smtp.gmail.com";    
            this.textEditSMTPServerPortNumberExternal.EditValue = Convert.ToInt32(_Email.SMTPHostPortNumber_External); //Convert.ToInt32(ConfigurationManager.AppSettings["SendMailSMTPHostPortNumber"].ToString()); // 587;
            this.checkEditEnableSSLExternal.Checked = _Email.SMTPEnableSSL_External; // true;
            this.textEditSMTPAccountNameExternal.EditValue = _Email.SMTPAccountName_External; // ConfigurationManager.AppSettings["SendMailSMTPAccountName"].ToString(); //"jeff@JAGManager.com"; //"businesshelpware@gmail.com"; //pagleyj@gmail.com
            this.textEditSMTPAccountPasswordExternal.EditValue = _Email.SMTPAccountPassword_External; // ConfigurationManager.AppSettings["SendMailSMTPAccountPassword"].ToString(); //"Jenkins1800$"; //"bhadmin8151"; //"concetta8151";
            //this.textEditSMTPEmailAddressExternal.EditValue = _Email.FromAddress; // ConfigurationManager.AppSettings["SendMailMessagesFromAddress"].ToString(); //"jeff@JAGManager.com"; //"businesshelpware@gmail.com";

            this.groupControlExternal.Visible = true;


        }


        this.textEditSMTPServerBonusCheck.EditValue = _Email.SMTPHostAddress_BonusCheck; // ConfigurationManager.AppSettings["SendMailSMTPHostAddress"].ToString(); //"pod51010.outlook.com"; //"smtp.gmail.com";    
        this.textEditSMTPServerPortNumberBonusCheck.EditValue = Convert.ToInt32(_Email.SMTPHostPortNumber_BonusCheck); //Convert.ToInt32(ConfigurationManager.AppSettings["SendMailSMTPHostPortNumber"].ToString()); // 587;
        this.checkEditEnableSSLBonusCheck.Checked = _Email.SMTPEnableSSL_BonusCheck; // true;
        this.textEditSMTPAccountNameBonusCheck.EditValue = _Email.SMTPAccountName_BonusCheck; // ConfigurationManager.AppSettings["SendMailSMTPAccountName"].ToString(); //"jeff@JAGManager.com"; //"businesshelpware@gmail.com"; //pagleyj@gmail.com
        this.textEditSMTPAccountPasswordBonusCheck.EditValue = _Email.SMTPAccountPassword_BonusCheck; // ConfigurationManager.AppSettings["SendMailSMTPAccountPassword"].ToString(); //"Jenkins1800$"; //"bhadmin8151"; //"concetta8151";


        this.textEditSMTPServerSN.EditValue = _Email.SMTPHostAddress_SystemNotifications; // ConfigurationManager.AppSettings["SendMailSMTPHostAddress"].ToString(); //"pod51010.outlook.com"; //"smtp.gmail.com";    
        this.textEditSMTPServerPortNumberSN.EditValue = Convert.ToInt32(_Email.SMTPHostPortNumber_SystemNotifications); //Convert.ToInt32(ConfigurationManager.AppSettings["SendMailSMTPHostPortNumber"].ToString()); // 587;
        this.checkEditEnableSSLSN.Checked = _Email.SMTPEnableSSL_SystemNotifications; // true;
        this.textEditSMTPAccountNameSN.EditValue = _Email.SMTPAccountName_SystemNotifications; // ConfigurationManager.AppSettings["SendMailSMTPAccountName"].ToString(); //"jeff@JAGManager.com"; //"businesshelpware@gmail.com"; //pagleyj@gmail.com
        this.textEditSMTPAccountPasswordSN.EditValue = _Email.SMTPAccountPassword_SystemNotifications; // ConfigurationManager.AppSettings["SendMailSMTPAccountPassword"].ToString(); //"Jenkins1800$"; //"bhadmin8151"; //"concetta8151";
 

    }


 

 //   ''' <summary>
	//''' IsEmailValid move to Base Project
	//''' </summary>
	//''' <param name="strIn"></param>
	//''' <returns></returns>
	//''' <remarks></remarks>
	private bool IsEmailValid(string strIn)
    {
	    // Return true if strIn is in valid e-mail format.
        return System.Text.RegularExpressions.Regex.IsMatch(strIn, "^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$");
	}



    private void btnSendSNEmail_Click(object sender, EventArgs e)
    {

        if (!IsEmailValid(this.textEditToAddress.Text))
        {
            MessageBox.Show("To Email address is not valid.");
            return;
        }

        Email loEmail = new Email(Email.AccountSource.SystemNotifications);

        //this._Email.AccountSourceType = Email.AccountSource.SystemNotifications;

        //loEmail.SMTPHostAddress_SystemNotifications = this.textEditSMTPServerSN.Text;
        //loEmail.SMTPHostPortNumber_SystemNotifications = Convert.ToInt32(this.textEditSMTPServerPortNumberSN.Text);
        //loEmail.SMTPAccountName_SystemNotifications = this.textEditSMTPAccountNameSN.Text;
        //loEmail.SMTPAccountPassword_SystemNotifications = this.textEditSMTPAccountPasswordSN.Text;
        //loEmail.SMTPEnableSSL_SystemNotifications = this.checkEditEnableSSLSN.Checked;

        StringBuilder loSB = new StringBuilder();


        loEmail.SMTPHostAddress_SystemNotifications = textEditSMTPServerSN.Text;
        loEmail.SMTPHostPortNumber_SystemNotifications = Convert.ToInt32(this.textEditSMTPServerPortNumberSN.Text); 
        loEmail.SMTPAccountName_SystemNotifications = this.textEditSMTPAccountNameSN.Text;
        loEmail.SMTPAccountPassword_SystemNotifications = this.textEditSMTPAccountPasswordSN.Text;


        loSB.AppendLine("Are the settings correct?");
        loSB.AppendLine(string.Empty);
        loSB.AppendLine(String.Format("Server: {0}", loEmail.SMTPHostAddress_SystemNotifications));
        loSB.AppendLine(String.Format("Port Number: {0}", loEmail.SMTPHostPortNumber_SystemNotifications.ToString()));
        loSB.AppendLine(String.Format("Account Name: {0}", loEmail.SMTPAccountName_SystemNotifications));
        loSB.AppendLine(String.Format("Account Password: {0}", loEmail.SMTPAccountPassword_SystemNotifications));
        loSB.AppendLine(string.Format("Enable SSL: {0}", loEmail.SMTPEnableSSL_SystemNotifications.ToString()));

        // Prompt user to send notification
        if (DevExpress.XtraEditors.XtraMessageBox.Show(loSB.ToString(), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
        {
            return;
        }

        loEmail.ToAddress = this.textEditToAddress.Text;
        loEmail.Subject = this.textEditSubject.Text;
        loEmail.Body = this.memoEditMessage.Text;
        loEmail.isHTML = false;

        loSB.Length = 0;
        loSB.AppendLine("Are the settings correct?");
        loSB.AppendLine(string.Empty);
        loSB.AppendLine(String.Format("To Address: {0}", loEmail.ToAddress));
        loSB.AppendLine(String.Format("Subject: {0}", loEmail.Subject));
        loSB.AppendLine(String.Format("Body: {0}", loEmail.Body));

        // Prompt user to send notification
        if (DevExpress.XtraEditors.XtraMessageBox.Show(loSB.ToString(), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
        {
            return;
        }

        loEmail.Send();

        DevExpress.XtraEditors.XtraMessageBox.Show("Sent email.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Information);



        //this._Email.AccountSourceType = Email.AccountSource.SystemNotifications;

        //this._Email.SMTPHostAddress_SystemNotifications = this.textEditSMTPServerSN.Text;
        //this._Email.SMTPHostPortNumber_SystemNotifications = Convert.ToInt32(this.textEditSMTPServerPortNumberSN.Text);
        //this._Email.SMTPAccountName_SystemNotifications = this.textEditSMTPAccountNameSN.Text;
        //this._Email.SMTPAccountPassword_SystemNotifications = this.textEditSMTPAccountPasswordSN.Text;
        //this._Email.SMTPEnableSSL_SystemNotifications = this.checkEditEnableSSLSN.Checked;

        //this._Email.ToAddress = this.textEditToAddress.Text;
        //this._Email.Subject = this.textEditSubject.Text;
        //this._Email.Body = this.memoEditMessage.Text;

        //this._Email.Send();

    
    }

    private void btnSendExternalEmail_Click(object sender, EventArgs e)
    {

        System.Threading.Thread loThread = new System.Threading.Thread(() => SendExternalEmail("Thread Subject Test", "Thread Body Test"));
        loThread.Start();
        
        lblMessageExternal.Text = "Email sent by thread...";
    }


    private void SendExternalEmail(string subject, string body)
    {
 
        try
        {

            string loUserEmailAddress = textEditToAddress.Text;

            //using (SalesPeopleBO loItem = new SalesPeopleBO())
            //{
            //    loItem.FillByUserPK(MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);
            //    if (loItem.IsEmpty)
            //    {
            //        MessageBox.Show("User has not been assigned an email address.");
            //        return;
            //    }

            //    loUserEmailAddress = loItem.usd_EmailAddress;

                if (!IsEmailValid(loUserEmailAddress))
                {
                    //MessageBox.Show("To Email address is not valid.");
                    MessageBox.Show("User email address format is invalid.");
                    return;
                }
            //}


            Email loEmail = new Email();
            loEmail.AccountSourceType = Email.AccountSource.External;
            StringBuilder loSB = new StringBuilder();

            loSB.AppendLine("Are the settings correct ?");
            loSB.AppendLine(string.Empty);
            loSB.AppendLine("External EXE.Config Settings:");
            loSB.AppendLine(string.Empty);
            loSB.AppendLine(String.Format("Server: {0}", loEmail.SMTPHostAddress_External));
            loSB.AppendLine(String.Format("Port Number: {0}", loEmail.SMTPHostPortNumber_External.ToString()));
            loSB.AppendLine(String.Format("Account Name: {0}", loEmail.SMTPAccountName_External));
            loSB.AppendLine(String.Format("Account Password: {0}", loEmail.SMTPAccountPassword_External));
            loSB.AppendLine(string.Format("Enable SSL: {0}", loEmail.SMTPEnableSSL_External.ToString()));
            loSB.AppendLine(string.Empty);
            loSB.AppendLine(string.Format("To Address: {0}:", loUserEmailAddress));

            // Prompt user to send notification
            if (DevExpress.XtraEditors.XtraMessageBox.Show(loSB.ToString(), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            loEmail.ToAddress = loUserEmailAddress;
            loEmail.Subject = subject;
            loEmail.Body = body;

            loEmail.Send();
        }
        catch (Exception ex)
        {

            ////errException = ex; 
            //throw new Exception(String.Format("Error inside thread: {0}{1}", System.Environment.NewLine, ex.Message ));
            //Log error somehow

            MessageBox.Show(String.Format("Failed to send notification email!{0}{0}Error:{0}{1}", System.Environment.NewLine, ex.Message));
        }
    
    }

    private void btnSendRichEdit_Click(object sender, EventArgs e)
    {
              
        //Email loEmail = new Email(this.richEditControl1);
        //loEmail.AccountSourceType = Email.AccountSource.External;
        //loEmail.ToAddress = textEditToAddress.Text;
        //loEmail.Subject = textEditSubject.Text;
        ////loEmail.Body = body;

        //loEmail.Send();
        //MessageBox.Show("Message sent", "Rich Edit Send Mail", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSendOffice365Mail_Click(object sender, EventArgs e)
    {
        Email loEmail = new Email();
        loEmail.ToAddress = "jeff@JAGManager.com";
        //loEmail.FromAddress = "drobo@JAGManager.com";
        loEmail.AccountSourceType = Email.AccountSource.SystemNotifications;
        loEmail.Send();

        //MailMessage msg = new MailMessage();
        //msg.To.Add(new MailAddress("jeff@JAGManager.com", "jeff@JAGManager.com"));
        //msg.From = new MailAddress("drobo@JAGManager.com", "drobo@JAGManager.com");
        //msg.Subject = "This is a Test Mail";
        //msg.Body = "This is a test message using Exchange OnLine";
        //msg.IsBodyHtml = false;

        //SmtpClient client = new SmtpClient();
        //client.UseDefaultCredentials = false;
        //client.Credentials = new System.Net.NetworkCredential("drobo@JAGManager.com", "Jenkins1");
        //client.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
        //client.Host = "smtp.office365.com";
        //client.DeliveryMethod = SmtpDeliveryMethod.Network;
        //client.EnableSsl = true;
        //try
        //{
        //    client.Send(msg);
        //    lblText.Text = "Message Sent Succesfully";
        //}
        //catch (Exception ex)
        //{
        //    lblText.Text = ex.ToString();
        //}
    }

    private void btnSendCalendarAppointment_Click(object sender, EventArgs e)
    {

        //using (CalendarBO loBO = new CalendarBO())
        //{
        //    loBO.FillByPrimaryKey(Convert.ToInt32(this.cal_PK_TextEdit.Text));

        //    if (loBO.IsEmpty)
        //    {
        //        MessageBox.Show(string.Format("{0} not found", this.cal_PK_TextEdit.Text));
        //        return;
        //    }

        //    string schLocation = loBO.cal_Location; // "Conference Room";
        //    string schSubject = loBO.cal_Subject; // "Business visit discussion";
        //    string schDescription = loBO.cal_Description; // "Schedule description";
        //    System.DateTime schBeginDate = loBO.cal_StartDateTime; // Convert.ToDateTime("8/15/2015 10:00:00 AM");
        //    System.DateTime schEndDate = loBO.cal_EndDateTime; // Convert.ToDateTime("8/15/2015 1:00:00 PM");

        //    //PUTTING THE MEETING DETAILS INTO AN ARRAY OF STRING

        //    String[] contents = { "BEGIN:VCALENDAR",
        //                          "PRODID:-//CEI//CEI PROJECT//EN",
        //                          "BEGIN:VEVENT",
        //                          "DTSTART:" + schBeginDate.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z"), 
        //                          "DTEND:" + schEndDate.ToUniversalTime().ToString("yyyyMMdd\\THHmmss\\Z"), 
        //                          "LOCATION:" + schLocation, 
        //                     "DESCRIPTION;ENCODING=QUOTED-PRINTABLE:" + schDescription,
        //                          "SUMMARY:" + schSubject, "PRIORITY:3", 
        //                     "END:VEVENT", "END:VCALENDAR" };

        //    /*THE METHOD 'WriteAllLines' CREATES A FILE IN THE SPECIFIED PATH WITH 
        //   THE SPECIFIED NAME,WRITES THE ARRAY OF CONTENTS INTO THE FILE AND CLOSES THE
        //    FILE.SUPPOSE THE FILE ALREADY EXISTS IN THE SPECIFIED LOCATION,THE CONTENTS 
        //   IN THE FILE ARE OVERWRITTEN*/

        //    // Combine the report file name with the folder location
        //    // C:\Users\jpagley\Desktop\Calendar

        //    StringBuilder sb = new StringBuilder();

        //    foreach (var loLine in contents)
        //    {
        //        sb.Append(loLine);
        //        sb.Append(Environment.NewLine);
        //    }

        //    Dictionary<string, string> loAttachmentList = new Dictionary<string, string>();
            
        //    //string  loEmailAttachmentFolder = "C:\\Users\\jpagley\\Desktop\\Calendar"; //String.Format("{0}\\Attachments",Environment.CurrentDirectory);
        //    string loFileName = String.Format("Job ID Appointment {0}.ics", loBO.cal_pidst_PK); // "Sample.ics";
        //    //var loFullReportFileName = System.IO.Path.Combine(loEmailAttachmentFolder, loFileName);

        //    loAttachmentList.Add(loFileName, sb.ToString());

        //    loFileName = String.Format("Job ID Appointment {0}-1.ics", loBO.cal_pidst_PK); // "Sample.ics";

        //    loAttachmentList.Add(loFileName, sb.ToString());

        //    //System.IO.File.WriteAllLines(loFullReportFileName, contents);

        //    //METHOD TO SEND EMAIL IS CALLED
        //    //SendMail();

        //    CEIProject.Business.Email loEmail = new Email(loAttachmentList, "PLAIN");
        //    loEmail.AccountSourceType = Email.AccountSource.External;
        //    loEmail.ToAddress = textEditToAddress.Text;
        //    loEmail.Subject = textEditSubject.Text;
        //    loEmail.Send();
        //}

    }

    private void btnSendBonusCheckEmail_Click(object sender, EventArgs e)
    {
    //    <add key="SMTPAccountPassword_SystemNotifications" value="Jenkins1" />
    //<add key="SMTPHostAddress_BonusCheck" value="smtp.office365.com" />
    //<add key="SMTPHostPortNumber_BonusCheck" value="587" />
    //<add key="SMTPEnableSSL_BonusCheck" value="true" />
    //<add key="SMTPAccountName_BonusCheck" value="bonus_check@jenkinscars.com" />
    //<add key="SMTPAccountPassword_BonusCheck" value="Jenkins1" />


        if (!IsEmailValid(this.textEditToAddress.Text))
        {
            MessageBox.Show("To Email address is not valid.");
            return;
        }

        Email loEmail = new Email(Email.AccountSource.BonusCheck);

        //this._Email.AccountSourceType = Email.AccountSource.SystemNotifications;

                     //case AccountSource.BonusCheck:
                     //   sc.Host = _SMTPHostAddress_BonusCheck;
                     //   sc.Port = _SMTPHostPortNumber_BonusCheck;
                     //   sc.EnableSsl = _SMTPEnableSSL_BonusCheck;
                     //   sc.Credentials = new System.Net.NetworkCredential(_SMTPAccountName_BonusCheck, _SMTPAccountPassword_BonusCheck);
                     //   m.From = new MailAddress(_SMTPAccountName_BonusCheck, _SMTPAccountName_BonusCheck); //"drobo@JAGManager.com");
                     //   break;

        StringBuilder loSB = new StringBuilder();

        loSB.AppendLine("Are the settings correct?");
        loSB.AppendLine(string.Empty);
        loSB.AppendLine(String.Format("Server: {0}", loEmail.SMTPHostAddress_BonusCheck));
        loSB.AppendLine(String.Format("Port Number: {0}", loEmail.SMTPHostPortNumber_BonusCheck.ToString()));
        loSB.AppendLine(String.Format("Account Name: {0}", loEmail.SMTPAccountName_BonusCheck));
        loSB.AppendLine(String.Format("Account Password: {0}", loEmail.SMTPAccountPassword_BonusCheck));
        loSB.AppendLine(string.Format("Enable SSL: {0}", loEmail.SMTPEnableSSL_BonusCheck.ToString()));

        // Prompt user to send notification
        if (DevExpress.XtraEditors.XtraMessageBox.Show(loSB.ToString(), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
        {
            return;
        }


        loEmail.ToAddress = this.textEditToAddress.Text;
        loEmail.Subject = this.textEditSubject.Text;
        loEmail.Body = this.memoEditMessage.Text;
        loEmail.isHTML = false;

        loSB.Length = 0;
        loSB.AppendLine("Are the settings correct?");
        loSB.AppendLine(string.Empty);
        loSB.AppendLine(String.Format("To Address: {0}", loEmail.ToAddress));
        loSB.AppendLine(String.Format("Subject: {0}", loEmail.Subject));
        loSB.AppendLine(String.Format("Body: {0}", loEmail.Body));

        // Prompt user to send notification
        if (DevExpress.XtraEditors.XtraMessageBox.Show(loSB.ToString(), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
        {
            return;
        }

        loEmail.Send();

        DevExpress.XtraEditors.XtraMessageBox.Show("Sent email.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Information);


    }

    private void btnSendGemBoxEmail_Click(object sender, EventArgs e)
    {

        this.ChilkatEmail();
        //this.GemBoxEmail();
    
     }

    //private void GemBoxEmail()
    //{
    //    ComponentInfo.SetLicense("FREE-LIMITED-KEY");
 
    //    // Create new email message.
    //    //MailMessage message = new MailMessage(new MailAddress("autoalert@jenkinscars.com", "Sender"));
               
    //    //message.To.Add( new MailAddress("jeff@jenkinscars.com", "First receiver"));
        
    //    // Add additional receivers.
    //    //message.Cc.Add(new MailAddress(jeff.pagley@starktruss.com, "Third receiver"));
 
    //    // Add subject and body.
 
    //    //message.Subject = "Send Email in C# / VB.NET / ASP.NET";
    //    //message.BodyText = "Hi 👋,\n" +
    //    //    "This message was created and sent with GemBox.Email.\n" +
    //    //    "Read more about it on https://www.gemboxsoftware.com/email";
 
    //    // Create new SMTP client and send an email message.
    //    using (SmtpClient smtp = new SmtpClient(textEditSMTPServerDLL.Text, 587, ConnectionSecurity.StartTls))
    //    {
    //        try
    //        {
    //            smtp.Connect();
    //            string loAccountName = textEditSMTPAccountNameDLL.Text;
    //            string loAccountPassword = textEditSMTPAccountPasswordDLL.Text;
    //            smtp.Authenticate(loAccountName, loAccountPassword);
    //        }
    //        catch (InvalidOperationException ex)
    //        {
    //            Console.WriteLine(string.Format("Smtp.Authenticate - InvalidationOperationException Error - {0}", ex.Message));

    //        }
    //        catch (ArgumentException ex)
    //        {
    //            Console.WriteLine(string.Format("Smtp.Authenticate - ArgumentException Error - {0}", ex.Message));

    //        }
    //        catch (TimeoutException ex)
    //        {
    //            Console.WriteLine(string.Format("Smtp.Authenticate - TimeoutException Error - {0}", ex.Message));
    //        }
    //        finally
    //        {
    //            try
    //            {                    // Create new email message.

    //                MailMessage message = new MailMessage(new MailAddress("autoalert@jenkinscars.com", "Sender"));

    //                message.To.Add(new MailAddress("jeff@jenkinscars.com", "First receiver"));

    //                message.Subject = "Send Email in C# / VB.NET / ASP.NET";
    //                message.BodyText = "Hi 👋,\n" +
    //                    "This message was created and sent with GemBox.Email.\n" +
    //                    "Read more about it on https://www.gemboxsoftware.com/email";
    //                smtp.SendMessage(message);
    //                MessageBox.Show(string.Format("Message sent to jeff@jenkinscars.com"));

    //            }
    //            catch (InvalidOperationException ex)
    //            {
    //                Console.WriteLine(string.Format("Smtp.SendMessage - InvalidationOperationException Error - {0}", ex.Message));
    //            }
    //            catch (FreeLimitReachedException ex)
    //            {
    //                Console.WriteLine(string.Format("Smtp.SendMessage - FreeLimitReachedException Error - {0}", ex.Message));

    //            }
    //            finally
    //            {
    //                smtp.Disconnect();
    //            }
           
    //        }
    //    }   

    //}


    private void ChilkatEmail()
    {
        bool successSend;

        var mailingList = new List<string>()
        {
            "jeff@jenkinscars.com"
        };
        
        // The mailman object is used for sending and receiving email.
        Chilkat.MailMan mailman = new Chilkat.MailMan();


        // Set the SMTP server.
        mailman.SmtpHost = textEditSMTPServerDLL.Text;
        mailman.SmtpPort = 587;

        mailman.SmtpUsername = textEditSMTPAccountNameDLL.Text;
        mailman.SmtpPassword = textEditSMTPAccountPasswordDLL.Text;

        mailman.StartTLS = true;

 
            // Create a new email object
        Chilkat.Email email = new Chilkat.Email();

        //email.Subject = "This is a test";
        //email.Body = "This is a test";
        email.Subject = string.Format( "{0}  (Chilkat Email DLL)", this.textEditSubject.Text);
        email.Body = string.Format("{0}\n\n Hi 👋,\n" +
            "This message was created and sent with Chilkat.\n" +
            "Read more about it on https://www.example-code.com/csharp/smtp.asp", this.memoEditMessage.Text);
        
        email.From = textEditSMTPAccountNameDLL.Text;
        
        successSend = email.AddTo(textEditToAddress.Text, textEditToAddress.Text);

        // -----------------
        // Add attachment
        // -----------------
        //string contentType = email.AddFileAttachment("C:\\000\\attachment.pdf");
        //if (email.LastMethodSuccess != true)
        //{
        //    Console.WriteLine(email.LastErrorText);
        //    return;
        //}

        this.Cursor = Cursors.WaitCursor;

        successSend = mailman.SendEmail(email);
        if (successSend != true)
        {
            Console.WriteLine(mailman.LastErrorText);
            DevExpress.XtraEditors.XtraMessageBox.Show(mailman.LastErrorText, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
                    
        bool successClose = mailman.CloseSmtpConnection();

        if (successClose != true)
        {
            Console.WriteLine("Connection to SMTP server not closed cleanly.");
            // Prompt user to send notification
            DevExpress.XtraEditors.XtraMessageBox.Show("Connection to SMTP server not closed cleanly.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Prompt user to send notification
        Console.WriteLine(string.Format("Message sent to {0}", textEditToAddress.Text));

        this.Cursor = Cursors.Default;

        DevExpress.XtraEditors.XtraMessageBox.Show(string.Format("Email sent to {0}", textEditToAddress.Text), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);

    }


    private void ChilkatBulkEmail()
    {
        bool successSend;

        var mailingList = new List<string>()
        {
            "autoalert@jenkinscars.com",
            "emailscan@jenkinscars.com",
            "jeff@jenkinscars.com",
            "jeff.pagley@starktruss.com",
            "autoalert@jenkinscars.com",
            "emailscan@jenkinscars.com",
            "jeff@jenkinscars.com",
            "jeff.pagley@starktruss.com",
            "autoalert@jenkinscars.com",
            "emailscan@jenkinscars.com",
            "jeff@jenkinscars.com",
            "jeff.pagley@starktruss.com"
        };

        // The mailman object is used for sending and receiving email.
        Chilkat.MailMan mailman = new Chilkat.MailMan();


        // Set the SMTP server.
        mailman.SmtpHost = textEditSMTPServerDLL.Text;
        mailman.SmtpPort = 587;

        mailman.SmtpUsername = textEditSMTPAccountNameDLL.Text;
        mailman.SmtpPassword = textEditSMTPAccountPasswordDLL.Text;

        mailman.StartTLS = true;

        foreach (var emailAddress in mailingList)
        {
            // Create a new email object
            Chilkat.Email email = new Chilkat.Email();

            //email.Subject = "This is a test";
            //email.Body = "This is a test";
            //email.Subject = "Send Email Chilkat DLL";
            //email.Body = "Hi 👋,\n" +
            //    "This message was created and sent with Chilkat.\n" +
            //    "Read more about it on https://www.example-code.com/csharp/smtp.asp";

            email.Subject = string.Format("{0}  (Chilkat Email DLL)", this.textEditSubject.Text);
            email.Body = string.Format("{0}\n\n Hi 👋,\n" +
                "This message was created and sent with Chilkat.\n" +
                "Read more about it on https://www.example-code.com/csharp/smtp.asp", this.memoEditMessage.Text);

            
            email.From = textEditSMTPAccountNameDLL.Text;
            
            successSend = email.AddTo(emailAddress, emailAddress);

            string contentType = email.AddFileAttachment("C:\\000\\attachment.pdf");
            if (email.LastMethodSuccess != true)
            {
                Console.WriteLine(email.LastErrorText);
                return;
            }

            successSend = mailman.SendEmail(email);
            if (successSend != true)
            {
                Console.WriteLine(mailman.LastErrorText);
                DevExpress.XtraEditors.XtraMessageBox.Show(mailman.LastErrorText, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Console.WriteLine(string.Format("Message sent to {0}", emailAddress));

        }


        bool successClose = mailman.CloseSmtpConnection();

        if (successClose != true)
        {
            Console.WriteLine("Connection to SMTP server not closed cleanly.");
            // Prompt user to send notification
            DevExpress.XtraEditors.XtraMessageBox.Show("Connection to SMTP server not closed cleanly.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Prompt user to send notification
        DevExpress.XtraEditors.XtraMessageBox.Show("All Emails sent.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);

    } 
        
        
        
    //private void GemBoxEmailBulk()
    //{

    //    ComponentInfo.SetLicense("FREE-LIMITED-KEY");

    //    var mailingList = new List<string>()
    //    {
    //        "autoalert@jenkinscars.com",
    //        "emailscan@jenkinscars.com",
    //        "jeff@jenkinscars.com",
    //        "jeff.pagley@starktruss.com",
    //        "autoalert@jenkinscars.com",
    //        "emailscan@jenkinscars.com",
    //        "jeff@jenkinscars.com",
    //        "jeff.pagley@starktruss.com",
    //        "autoalert@jenkinscars.com",
    //        "emailscan@jenkinscars.com",
    //        "jeff@jenkinscars.com",
    //        "jeff.pagley@starktruss.com"
    //    };


    //    // Create new SMTP client and send an email message.
    //    using (SmtpClient smtp = new SmtpClient(textEditSMTPServerDLL.Text, 587, ConnectionSecurity.StartTls))
    //    {
    //        try
    //        {
    //            smtp.Connect();
    //            string loAccountName = textEditSMTPAccountNameDLL.Text;
    //            string loAccountPassword = textEditSMTPAccountPasswordDLL.Text;
    //            smtp.Authenticate(loAccountName, loAccountPassword);
    //        }
    //        catch (InvalidOperationException ex)
    //        {
    //            Console.WriteLine(string.Format("Smtp.Authenticate - InvalidationOperationException Error - {0}", ex.Message));

    //        }
    //        catch (ArgumentException ex)
    //        {
    //            Console.WriteLine(string.Format("Smtp.Authenticate - ArgumentException Error - {0}", ex.Message));

    //        }
    //        catch (TimeoutException ex)
    //        {
    //            Console.WriteLine(string.Format("Smtp.Authenticate - TimeoutException Error - {0}", ex.Message));
    //        }
    //        finally
    //        {

    //            foreach (var emailAddress in mailingList)
    //            {

    //                try
    //                {                    
    //                    // Create new email message.

    //                    MailMessage message = new MailMessage(new MailAddress("autoalert@jenkinscars.com", "Sender"));

    //                    message.To.Add(new MailAddress(emailAddress, "First receiver"));

    //                    message.Subject = "Send Email in C# / VB.NET / ASP.NET";
    //                    message.BodyText = "Hi 👋,\n" +
    //                        "This message was created and sent with GemBox.Email.\n" +
    //                        "Read more about it on https://www.gemboxsoftware.com/email";

    //                    smtp.SendMessage(message);

    //                    //MessageBox.Show(string.Format("Message sent to {0}", emailAddress));
    //                    Console.WriteLine(string.Format("Message sent to {0}", emailAddress));

    //                }
    //                catch (InvalidOperationException ex)
    //                {
    //                    Console.WriteLine(string.Format("Smtp.SendMessage - InvalidationOperationException Error - {0}", ex.Message));
    //                }
    //                catch (FreeLimitReachedException ex)
    //                {
    //                    Console.WriteLine(string.Format("Smtp.SendMessage - FreeLimitReachedException Error - {0}", ex.Message));

    //                }
    //            }

    //          }

    //        }
    //    }


    private void btnMisc_Click(object sender, EventArgs e)
    {
        // The Chilkat API can be unlocked for a fully-functional 30-day trial by passing any
        // string to the UnlockBundle method.  A program can unlock once at the start. Once unlocked,
        // all subsequently instantiated objects are created in the unlocked state. 
        // 
        // After licensing Chilkat, replace the "Anything for 30-day trial" with the purchased unlock code.
        // To verify the purchased unlock code was recognized, examine the contents of the LastErrorText
        // property after unlocking.  For example:
        Chilkat.Global glob = new Chilkat.Global();
        bool success = glob.UnlockBundle("JENKNC.CB1102022_PYR9rGzh9Qnc");
        if (success != true)
        {
            Console.WriteLine(glob.LastErrorText);
            GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, glob.LastErrorText), "SystemSettingsDialog.ChilkatEmailBulk()");
            DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("Email Failure from SystemSettingsDialog.ChilkatEmailBulk(): {0}{0}Error:{0}{1}", System.Environment.NewLine, glob.LastErrorText), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);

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
            GlobalMethods.HandledException("Chilkat Email DLL Unlocked in trial mode.", "SystemSettingsDialog.ChilkatEmailBulk()");

        }

        // The LastErrorText can be examined in the success case to see if it was unlocked in
        // trial more, or with a purchased unlock code.
        Console.WriteLine(glob.LastErrorText);

    }

    private void btnSendGemBoxEmailBulk_Click(object sender, EventArgs e)
    {
        //this.GemBoxEmailBulk();
        this.ChilkatBulkEmail();
    }

    private void btnSendEmailDLL_Click(object sender, EventArgs e)
    {
        this.ChilkatEmailBulk();
    }

    private void ChilkatEmailBulk()
    {
        bool successSend;
        string loFromAddress;

        var mailingList = new List<string>();

        if (this.checkEditIsSendToEmailListDLL.Checked)
        {
            var loList = new List<string>(this.memoEditEmailList.Text.Split(','));
            foreach (var loListItem in loList)
            {
                mailingList.Add(loListItem);
            }
        }
        else
        {
            mailingList.Add(this.textEditToAddress.Text);
        }

 
        // The mailman object is used for sending and receiving email.
        using (Chilkat.MailMan mailman = new Chilkat.MailMan())
        {

            // Set the SMTP server using Local settings.
            //mailman.SmtpHost = textEditSMTPServerDLL.Text;
            //mailman.SmtpPort = Convert.ToInt32(textEditSMTPServerPortNumberDLL.EditValue);

            //mailman.SmtpUsername = textEditSMTPAccountNameDLL.Text;
            //mailman.SmtpPassword = textEditSMTPAccountPasswordDLL.Text;

            //loFromAddress = mailman.SmtpUsername; // textEditSMTPAccountNameDLL.Text;
 
            // Set the SMTP OAuth
            mailman.SmtpHost = GlobalVariablesConstants.SMTPHostAddress_SystemNotifications;    //textEditSMTPServerDLL.Text;
            Console.WriteLine(GlobalVariablesConstants.SMTPHostAddress_SystemNotifications);
            mailman.SmtpPort = GlobalVariablesConstants.SMTPHostPortNumber_SystemNotifications; // 587;
            mailman.SmtpUsername = textEditSMTPAccountNameDLL.Text; //GlobalVariablesConstants.SMTPAccountName_SystemNotifications; //textEditSMTPAccountNameDLL.Text;
            mailman.SmtpPassword = ""; //textEditSMTPAccountPasswordDLL.Text; //GlobalVariablesConstants.SMTPAccountPassword_SystemNotifications;

            mailman.OAuth2AccessToken = GlobalVariablesConstants.SMTP_OAuth2AccessToken;
            mailman.StartTLS = true;

            Console.WriteLine(string.Format("mailman.SmtpHost {0} mailman.SmtpUsername {1} mailman.OAuth2AccessToken {2}", mailman.SmtpHost, mailman.SmtpUsername, GlobalVariablesConstants.SMTP_OAuth2AccessToken));

            // Microsoft 365 SMTP relay
            //mailman.SmtpHost = "jenkinscars-com.mail.protection.outlook.com";
            //mailman.SmtpPort = 25;

            //// STARTTLS
            //mailman.StartTLS = true;

            //// No SMTP username/password for connector-based relay
            //mailman.SmtpUsername = "";
            //mailman.SmtpPassword = "";


            Console.WriteLine(string.Format("mailman AccountName {0}  Password {1}", textEditSMTPAccountNameDLL.Text, textEditSMTPAccountPasswordDLL.Text));

            foreach (var emailAddress in mailingList)
            {
                // Create a new email object
                Chilkat.Email loChilkatEmail = new Chilkat.Email();

                loChilkatEmail.Subject = this.textEditSubject.Text;
                loChilkatEmail.Body = string.Format("{0}\n\n Sent to {1}", this.memoEditMessage.Text, emailAddress);

                //string.Format("Hi 👋,\n" +
                //"This message was created and sent with Chilkat.\n" +
                //"Read more about it on https://www.example-code.com/csharp/smtp.asp \n" +
                //"Sent to {0}", emailAddress);

                // The From needs to the same as the sender
                loChilkatEmail.From = mailman.SmtpUsername;  
                
                successSend = loChilkatEmail.AddTo(emailAddress, emailAddress);

                if (!this.checkEditIsSendToEmailListDLL.Checked)
                {                    
                    //loChilkatEmail.AddCC(textEditCcAddress.Text, textEditCcAddress.Text);
                    loChilkatEmail.AddMultipleCC(textEditCcAddress.Text);
                }

                if (this.checkEditIsWithAttachmentDLL.Checked)
                {
                    if (!string.IsNullOrEmpty(this.textEditSMTPEmailAttachmentDLL.Text))  //textEditSMTPEmailAttachmentDLL
                    {
                        string contentType = loChilkatEmail.AddFileAttachment(this.textEditSMTPEmailAttachmentDLL.Text);
                        if (loChilkatEmail.LastMethodSuccess != true)
                        {

                            GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, loChilkatEmail.LastErrorText), "SystemSettingsDialog.ChilkatEmailBulk()");
                            DevExpress.XtraEditors.XtraMessageBox.Show(String.Format("System Notification Email Failure from SystemSettingsDialog.ChilkatEmailBulk(): {0}{0}Error:{0}{1}", System.Environment.NewLine, loChilkatEmail.LastErrorText), GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //Console.WriteLine(loChilkatEmail.LastErrorText);

                            // Close connnection
                            bool successCloseFromError = mailman.CloseSmtpConnection();

                            if (successCloseFromError != true)
                            {
                                Console.WriteLine("Connection to SMTP server not closed cleanly.");
                                // Prompt user to send notification
                                GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, mailman.LastErrorText), "SystemSettingsDialog.ChilkatEmailBulk()");
                                DevExpress.XtraEditors.XtraMessageBox.Show("Connection to SMTP server not closed cleanly.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            return;
                        }
                    }
                }

                successSend = mailman.SendEmail(loChilkatEmail);
                if (successSend != true)
                {
                    Console.WriteLine(mailman.LastErrorText);
                    GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, mailman.LastErrorText), "SystemSettingsDialog.ChilkatEmailBulk()");
                    DevExpress.XtraEditors.XtraMessageBox.Show(mailman.LastErrorText, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Console.WriteLine(string.Format("Message sent to {0}", emailAddress));
            }

            bool successClose = mailman.CloseSmtpConnection();

            if (successClose != true)
            {
                Console.WriteLine("Connection to SMTP server not closed cleanly.");
                // Prompt user to send notification
                GlobalMethods.HandledException(String.Format("FAILURE - Email Error:{0}{0}{1}", System.Environment.NewLine, mailman.LastErrorText), "SystemSettingsDialog.ChilkatEmailBulk()");
                DevExpress.XtraEditors.XtraMessageBox.Show("Connection to SMTP server not closed cleanly.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Success Notifications
        DevExpress.XtraEditors.XtraMessageBox.Show("All Email(s) sent.", GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
 

        //static void SendEmailsBulk()
        //{
        //           // If using Professional version, put your serial key below.
        //ComponentInfo.SetLicense("FREE-LIMITED-KEY");

        //var mailingList = new List<string>()
        //{
        //    "first.receiver@example.com",
        //    "second.receiver@example.com",
        //    "third.receiver@example.com",
        //    "..."
        //};

        //int chunkSize = 80;

        //// Split "mailingList" to multiple lists of "chunkSize" size.
        //List<List<string>> mailingChunks = SplitMany(mailingList, chunkSize);

        //// Process each "mailingChunks" chunk as a separate Task.
        //IEnumerable<Task> sendMailingChunks = mailingChunks.Select(
        //    mailingChunk => Task.Run(() => SendEmails(mailingChunk)));

        //// Create a Task that will complete when emails were sent to all the "mailingList".
        //Task sendBuilkEmails = Task.WhenAll(sendMailingChunks);

        //// Displaying the progress of bulk email sending.
        //while (!sendBuilkEmails.IsCompleted)
        //{
        //    Console.WriteLine($"{SentEmailCounter,5} emails have been sent!");
        //    Task.Delay(1000).Wait();
        //}
                
        //}


        //static void SendEmails(IEnumerable<string> recipients)
        //{
        //    using (var smtp = new SmtpClient(Host))
        //    {
        //        smtp.Connect();
        //        smtp.Authenticate(Username, Password);

        //        foreach (var recipient in recipients)
        //        {
        //            MailMessage message = new MailMessage(Sender, recipient)
        //            {
        //                Subject = "New Blog Post",
        //                BodyText = "Dear reader,\n" +
        //                    "We have released a new blog post.\n" +
        //                    "You can find it on: https://www.gemboxsoftware.com/company/blog"
        //            };

        //            smtp.SendMessage(message);
        //            System.Threading.Interlocked.Increment(ref SentEmailCounter);
        //        }
        //    }
        //}

        //static List<List<string>> SplitMany(List<string> source, int size)
        //{
        //    var sourceChunks = new List<List<string>>();

        //    for (int i = 0; i < source.Count; i += size)
        //        sourceChunks.Add(source.GetRange(i, Math.Min(size, source.Count - i)));

        //    return sourceChunks;
        //}
 

        
        //   private bool SendEmail(string smtpServer,  int smtpServerPortNumber, bool smtpRequiresSSL,
        //        string smtpAccountName, string smtpAccountPassword, string smtpEmailAddress,
        //        string toEmailAddress, string ccEmailAddress, string emailSubject,        
        //           string emailBody , string attachmentFilePath)
        //   {
        //	
        //       
        //       try
        //       {
        //		//If Not PingHost(smtpServer) Then
        //		//	MicroFour.StrataFrame.Messaging.MessageForm.ShowMessage("User Notification", "Unable to send email." & vbCrLf & vbCrLf & "The email server is not online.", 0, MicroFour.StrataFrame.Messaging.MessageFunction.OK, MicroFour.StrataFrame.Messaging.MessagingIcon.StopSign, MicroFour.StrataFrame.Messaging.MessagingSounds.ErrorSound)
        //		//	Exit Function
        //		//End If
        //		if (!this.IsEmailValid(toEmailAddress))
        //           {
        //			//MicroFour.StrataFrame.Messaging.MessageForm.ShowMessage("User Notification", "Invalid 'To' email address.", 0, MicroFour.StrataFrame.Messaging.MessageFunction.OK, MicroFour.StrataFrame.Messaging.MessagingIcon.StopSign, MicroFour.StrataFrame.Messaging.MessagingSounds.ErrorSound);
        //               DevExpress.XtraEditors.XtraMessageBox.Show("Invalid 'To' email address.", VariablesConstants.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        //			return false;
        //           }
        //		//If ccEmailAddress.Length > 0 AndAlso Not ProspectHelper.Base.Methods.IsEmailValid(ccEmailAddress) Then
        //		//	MicroFour.StrataFrame.Messaging.MessageForm.ShowMessage("User Notification", "Invalid 'CC' email address.", 0, MicroFour.StrataFrame.Messaging.MessageFunction.OK, MicroFour.StrataFrame.Messaging.MessagingIcon.StopSign, MicroFour.StrataFrame.Messaging.MessagingSounds.ErrorSound)
        //		//	Exit Function
        //		//End If

        //		//Dim rd As New ProspectHelper.Business.RegistryData
        //		//'smtpServer = "64.233.169.103"	'-- www.googl.com

        //		//Me.lblStatus.Caption = "Logging in..."
        //		//System.Windows.Forms.Application.DoEvents()

        //		System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient(smtpServer, smtpServerPortNumber);
        //           System.Net.Mail.MailMessage msg = new System.Net.Mail.MailMessage(smtpEmailAddress, toEmailAddress);


        //		//-- Set the subject line
        //		msg.Subject = emailSubject;

        //		//-- Set the body (Plain text in this sample)
        //		msg.Body = emailBody;
        //		//msg.Body = "Here is the body of the message.";

        //		//if (ccEmailAddress.Length > 0)
        //  //         {
        //		//	msg.CC.Add(new System.Net.Mail.MailAddress(ccEmailAddress));
        //		//}

        //		//-- Attach the file if necessary			
        //		//if (_emailAttachment.Length > 0)
        //  //         {
        //  //             msg.Attachments.Add(new System.Net.Mail.Attachment(_emailAttachment));
        //		//}

        //           smtp.EnableSsl = smtpRequiresSSL; // this.checkEditUseSSL.Checked; //true;
        //		smtp.DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.Network;
        //		smtp.UseDefaultCredentials = false;
        //		smtp.Credentials = new System.Net.NetworkCredential(smtpAccountName, smtpAccountPassword);	//"pagleyj@gmail.com", "concetta")

        //		//-- Send the message
        //		System.Windows.Forms.Application.DoEvents();
        //		smtp.Send(msg);

        //           DevExpress.XtraEditors.XtraMessageBox.Show("Email sent.", VariablesConstants.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);

        //		return true;
        //       }
        //	catch (Exception err)
        //       {
        //           DevExpress.XtraEditors.XtraMessageBox.Show(err.Message, VariablesConstants.ApplicationTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        //  //         MicroFour.StrataFrame.Messaging.MessageForm.ShowMessage("Email Warning Notification", err.Message, 0, MicroFour.StrataFrame.Messaging.MessageFunction.OK,
        //		//MicroFour.StrataFrame.Messaging.MessagingIcon.Warning,
        //		//MicroFour.StrataFrame.Messaging.MessagingSounds.Warning);
        //		return false;
        //	}

        //}


	//Private Function PingHost(ByVal hostName As String) As Boolean
	//	Try
	//		Dim ping As New System.Net.NetworkInformation.Ping
	//		Dim pingreply As System.Net.NetworkInformation.PingReply = ping.Send(hostName)
	//		'txtPing.Text &= "Address: " & pingreply.Address.ToString() & Microsoft.VisualBasic.Constants.vbTab
	//		'txtPing.Text &= "Round Trip Time: " & pingreply.RoundtripTime & Microsoft.VisualBasic.Constants.vbTab
	//		'txtPing.Text &= "TTL (Time To Live): " & pingreply.Options.Ttl & Microsoft.VisualBasic.Constants.vbTab
	//		'txtPing.Text &= "Buffer Size: " & pingreply.Buffer.Length.ToString() & Microsoft.VisualBasic.Constants.vbTab
	//		Return True

	//	Catch err As Exception
	//		MsgBox(String.Format("{0} not available. Error: {1}", hostName, err.Message))
	//		Return False
	//	End Try
	//End Function
    }
}