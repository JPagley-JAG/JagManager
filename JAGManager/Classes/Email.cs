using System;
using System.Net.Mail;
using System.Configuration;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;
using DevExpress.XtraRichEdit;
using DevExpress.Utils;
using DevExpress.Office.Services;
using System.Net.Mime;
using DevExpress.XtraRichEdit.Export;
using DevExpress.XtraRichEdit.Export.Html;
using System.Net;
using DevExpress.Office.Utils;
using DevExpress.XtraRichEdit.Services;
using System.Text;
using System.Collections.Generic;
using JAGManager.BusinessObjects;
using System.Collections;

namespace JAGManager.Classes
{
    public class Email
    {

        private MailMessage m;

        public Email()
        {
            m = new MailMessage();
         

            // This is done in the Send() Method now to fix a bug.
            //m.Sender = m.From = new MailAddress(_FromAddress, _FromAddress);                
        }

        public Email(StringBuilder sb)
        {
            MailMessage msg = new MailMessage();
            msg.To.Add(new MailAddress("jeff@JAGManager.com", "jeff@JAGManager.com"));
            msg.From = new MailAddress("drobo@JAGManager.com", "drobo@JAGManager.com");
            msg.Subject = "This is a Test Mail";
            msg.Body = sb.ToString();// htmlBody; // "This is a test message using Exchange OnLine";
            msg.IsBodyHtml = true;
 
            SmtpClient client = new SmtpClient();
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential("drobo@JAGManager.com", "Jenkins1");
            client.Port = 587; // You can use Port 25 if 587 is blocked (mine is!)
            client.Host = "smtp.office365.com";
            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            client.EnableSsl = true;
            try
            {
                client.Send(msg);
                //lblText.Text = "Message Sent Succesfully";
            } 
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
       }

        public Email(RichEditControl control)
        {
            m = new MailMessage();

            // This is done in the Send() Method now to fix a bug.
            //m.Sender = m.From = new MailAddress(_FromAddress, _FromAddress);

            RichEditMailMessageExporter exporter = new RichEditMailMessageExporter(control, m);
            exporter.Export();

            //m.IsBodyHtml = true;
        }

        public Email(System.IO.MemoryStream memStream, bool isHTMLFormat)
        {
            m = new MailMessage();

            // This is done in the Send() Method now to fix a bug.
            //m.Sender = m.From = new MailAddress(_FromAddress, _FromAddress);

            RichEditControl loControl = new RichEditControl();
            memStream.Seek(0, System.IO.SeekOrigin.Begin);
            if (isHTMLFormat)
            {
                loControl.LoadDocument(memStream, DevExpress.XtraRichEdit.DocumentFormat.Html);
            }
            else
            {
                loControl.LoadDocument(memStream, DevExpress.XtraRichEdit.DocumentFormat.Rtf);
            }
            RichEditMailMessageExporter exporter = new RichEditMailMessageExporter(loControl, m);
            exporter.Export();

            m.IsBodyHtml = isHTMLFormat;
        }

        public Email(AccountSource accountSourceEnum)
        {
            m = new MailMessage();

            AccountSourceType = accountSourceEnum;

            // This is done in the Send() Method now to fix a bug.
            //m.Sender = m.From = new MailAddress(FromAddress, FromAddress); // (_FromAddress);

            //m.IsBodyHtml = true;
        }

        private string _AttachmentFileName;
        public Email(string attachmentFileName)
        {

            this._AttachmentFileName = attachmentFileName;

            m = new MailMessage();

            // This is done in the Send() Method now to fix a bug.
            //m.Sender = m.From = new MailAddress(_FromAddress, _FromAddress);

            System.Net.Mail.Attachment loAttachment = new System.Net.Mail.Attachment(this._AttachmentFileName);
            m.Attachments.Add(loAttachment);


            //Create a MemoryStream from a file for this test
            //using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(attachmentFileName))
            //{

            //    System.Net.Mime.ContentType ct = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
            //    System.Net.Mail.Attachment attachment = new System.Net.Mail.Attachment(ms, ct);
            //    attachment.ContentDisposition.FileName = attachmentFileName;

            //
            //    m.Attachments.Add(attachment);

            //}

            //m.IsBodyHtml = true;
        }

        private System.Net.Mail.Attachment attachmentFile;
        //public Email(System.IO.MemoryStream memStream, string attachmentName, string contentTypeString)
        //{

        //    DevExpress.XtraEditors.XtraForm form = new DevExpress.XtraEditors.XtraForm();
        //    //DevExpress.XtraPdfViewer.PdfViewer viewer = new DevExpress.XtraPdfViewer.PdfViewer();

        //    form.Controls.Add(viewer);

        //    viewer.Dock = DockStyle.Fill;
        //    viewer.CreateRibbon();
        //    viewer.LoadDocument(memStream);

        //    form.ShowDialog();

        //    m = new MailMessage();

        //    System.Net.Mime.ContentType ct;
        //    if (contentTypeString == "PDF")
        //        ct = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
        //    else
        //        ct = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Text.Plain);

        //    attachmentFile = new System.Net.Mail.Attachment(memStream, ct);
        //    attachmentFile.ContentDisposition.FileName = attachmentName; //"myFile.txt";

        //    m.Attachments.Add(attachmentFile);

        //}

        public Email(Dictionary<string,string> attachmentList, string attachmentTypeString)
        {

            m = new MailMessage();
            byte[] loByteArray;

            //char[] c = string.Join(string.Empty, contents).ToCharArray(); // contents(x => x.ToCharArray());


            foreach (KeyValuePair<string, string> loPair in attachmentList)
            {
 
                loByteArray = Encoding.UTF8.GetBytes(loPair.Value);
                //byte[] bytes = Array.ConvertAll(contents, Byte.Parse);
                //byte[] bytes = new byte[contents.Length];
                //for (int i = 0; i < contents.Length; i++)
                //{
                //    bytes[i] = Byte.Parse(contents[i]);
                //}

                System.IO.MemoryStream ms = new System.IO.MemoryStream(loByteArray);

                //System.IO.MemoryStream ms = new System.IO.MemoryStream();
                //System.IO.StreamWriter writer = new System.IO.StreamWriter(ms);

                ////writer.Write(content); // ("Hello its my sample file");
                //writer.Flush();
                //ms.Position = 0;
                //writer.Dispose();

                System.Net.Mime.ContentType ct;
                if (attachmentTypeString == "PDF")
                    ct = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Application.Pdf);
                else
                    ct = new System.Net.Mime.ContentType(System.Net.Mime.MediaTypeNames.Text.Plain);

                //System.Net.Mail.Attachment attachmentFileName = 
                attachmentFile = new System.Net.Mail.Attachment(ms, ct);
                attachmentFile.ContentDisposition.FileName = loPair.Key; //"myFile.txt";

                //this._AttachmentFileName = attachmentFileName;
                m.Attachments.Add(attachmentFile);
            }

            //ms.Close();
        }

        public bool isHTML
        {
            set
            {
                m.IsBodyHtml = value;
            }
        }

        public string _ToAddress;
        public string ToAddress
        {
            get
            {
               return _ToAddress;
            }
                        
            set
            {
                _ToAddress = value;
            }

        }

        public ArrayList _CCAddressList;
        public ArrayList CCAddressList
        {
            get
            {
                return _CCAddressList;
            }

            set
            {
                _CCAddressList = value;
            }

        }

        //public string _CCAddress;
        //public string CCAddress
        //{
        //    get
        //    {
        //        return _CCAddress;
        //    }

        //    set
        //    {
        //        _CCAddress = value;
        //    }

        //}
 
      //  private string _FromAddress = "cei_project@ceilink.com"; //ConfigurationManager.AppSettings["FromAddress"].ToString();
      //  public string FromAddress
      //  {
      //      get
      //      {
      //          switch (_AccountSourceType)
      //          {
      //              case AccountSource.External:
      //                  return "external@external.com";
      //                

      //              case AccountSource.SystemNotifications:
      //                  return "cei_project@ceilink.com";
      //                    

      //              case AccountSource.HelpDesk:
      //                  return "helpdesk@ceilink.com";
      //
      //              default:
      //                   return "unknown@unknown.com";

      //          }
      //      }
      //      //set
      //      //{
      //      //    m.Sender = m.From = new MailAddress(value);
      //      //}
      //  }

        public string Subject
        {
            get
            {
                return m.Subject;
            }
            set
            {
                m.Subject = value;
            }
        }

        public string Body
        {
            get
            {
                return m.Body;
            }
            set
            {
                m.Body = value;

            }
        }

        // External
        private string _SMTPHostAddress_External = ConfigurationManager.AppSettings["SMTPHostAddress_External"].ToString();
        public string SMTPHostAddress_External
        {
            get { return _SMTPHostAddress_External; }
            set { _SMTPHostAddress_External = value; }
        }

        private int _SMTPHostPortNumber_External = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPHostPortNumber_External"].ToString());
        public int SMTPHostPortNumber_External
        {
            get { return _SMTPHostPortNumber_External; }
            set { _SMTPHostPortNumber_External = value; }
        }

        private bool _SMTPEnableSSL_External = (ConfigurationManager.AppSettings["SMTPEnableSSL_External"].ToString() == "true" ? true : false);
        public bool SMTPEnableSSL_External
        {
            get { return _SMTPEnableSSL_External; }
            set { _SMTPEnableSSL_External = value; }
        }

        private string _SMTPAccountName_External = ConfigurationManager.AppSettings["SMTPAccountName_External"].ToString();
        public string SMTPAccountName_External
        {
            get { return _SMTPAccountName_External; }
            set { _SMTPAccountName_External = value; }
        }

        private string _SMTPAccountPassword_External = ConfigurationManager.AppSettings["SMTPAccountPassword_External"].ToString();
        public string SMTPAccountPassword_External
        {
            get { return _SMTPAccountPassword_External; }
            set { _SMTPAccountPassword_External = value; }
        }

        // System Notifications
        private string _SMTPHostAddress_SystemNotifications = ConfigurationManager.AppSettings["SMTPHostAddress_SystemNotifications"].ToString();
        public string SMTPHostAddress_SystemNotifications
        {
            get { return _SMTPHostAddress_SystemNotifications; }
            set { _SMTPHostAddress_SystemNotifications = value; }
        }

        private int _SMTPHostPortNumber_SystemNotifications = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPHostPortNumber_SystemNotifications"].ToString());
        public int SMTPHostPortNumber_SystemNotifications
        {
            get { return _SMTPHostPortNumber_SystemNotifications; }
            set { _SMTPHostPortNumber_SystemNotifications = value; }
        }

        private bool _SMTPEnableSSL_SystemNotifications = (ConfigurationManager.AppSettings["SMTPEnableSSL_SystemNotifications"].ToString() == "true" ? true : false);
        public bool SMTPEnableSSL_SystemNotifications
        {
            get { return _SMTPEnableSSL_SystemNotifications; }
            set { _SMTPEnableSSL_SystemNotifications = value; }
        }

        private string _SMTPAccountName_SystemNotifications = ConfigurationManager.AppSettings["SMTPAccountName_SystemNotifications"].ToString();
        public string SMTPAccountName_SystemNotifications
        {
            get { return _SMTPAccountName_SystemNotifications; }
            set { _SMTPAccountName_SystemNotifications = value; }
        }

        private string _SMTPAccountPassword_SystemNotifications = ConfigurationManager.AppSettings["SMTPAccountPassword_SystemNotifications"].ToString();
        public string SMTPAccountPassword_SystemNotifications
        {
            get { return _SMTPAccountPassword_SystemNotifications; }
            set { _SMTPAccountPassword_SystemNotifications = value; }
        }

        // Bonus Check
        private string _SMTPHostAddress_BonusCheck = ConfigurationManager.AppSettings["SMTPHostAddress_BonusCheck"].ToString();
        public string SMTPHostAddress_BonusCheck
        {
            get { return _SMTPHostAddress_BonusCheck; }
            set { _SMTPHostAddress_BonusCheck = value; }
        }

        private int _SMTPHostPortNumber_BonusCheck = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPHostPortNumber_BonusCheck"].ToString());
        public int SMTPHostPortNumber_BonusCheck
        {
            get { return _SMTPHostPortNumber_BonusCheck; }
            set { _SMTPHostPortNumber_BonusCheck = value; }
        }

        private bool _SMTPEnableSSL_BonusCheck = (ConfigurationManager.AppSettings["SMTPEnableSSL_BonusCheck"].ToString() == "true" ? true : false);
        public bool SMTPEnableSSL_BonusCheck
        {
            get { return _SMTPEnableSSL_BonusCheck; }
            set { _SMTPEnableSSL_BonusCheck = value; }
        }

        private string _SMTPAccountName_BonusCheck = ConfigurationManager.AppSettings["SMTPAccountName_BonusCheck"].ToString();
        public string SMTPAccountName_BonusCheck
        {
            get { return _SMTPAccountName_BonusCheck; }
            set { _SMTPAccountName_BonusCheck = value; }
        }

        private string _SMTPAccountPassword_BonusCheck = ConfigurationManager.AppSettings["SMTPAccountPassword_BonusCheck"].ToString();
        public string SMTPAccountPassword_BonusCheck
        {
            get { return _SMTPAccountPassword_BonusCheck; }
            set { _SMTPAccountPassword_BonusCheck = value; }
        }




        public enum AccountSource
        {
            External,
            BonusCheck,
            SystemNotifications
        }

        private AccountSource _AccountSourceType;
        public AccountSource AccountSourceType
        {
            get { return _AccountSourceType; }
            set { _AccountSourceType = value; }
        }

        public void Send()
        {
            try
            {
            
                m.To.Add(new MailAddress(this._ToAddress, this._ToAddress)); //"jeff@JAGManager.com", "jeff@JAGManager.com"));

                //if (!string.IsNullOrEmpty(this._CCAddressList))
                //{
                //    MailAddress loCopy = new MailAddress(this._CCAddressList);
                //    m.CC.Add(loCopy);
                //}

                if (this._CCAddressList != null)
                {
                    foreach (string loAddr in this._CCAddressList)
                    {
                        MailAddress loCopy = new MailAddress(loAddr);
                        m.CC.Add(loCopy); 
                    }
                }

                using (SmtpClient sc = new SmtpClient())
                {
                    sc.UseDefaultCredentials = false;
                    sc.DeliveryMethod = SmtpDeliveryMethod.Network;

                    //sc.Host = @"10.50.1.83";
                    //sc.Host = "smtp.gmail.com"

                    switch (_AccountSourceType)
                    {
                        case AccountSource.External:
                            sc.Host = _SMTPHostAddress_External;
                            sc.Port = _SMTPHostPortNumber_External;
                            sc.EnableSsl = _SMTPEnableSSL_External;
                            //_SMTPAccountName_External = "emailscan@jenkinscars.com";
                            sc.Credentials = new System.Net.NetworkCredential(_SMTPAccountName_External, _SMTPAccountPassword_External);
                            m.From = new MailAddress(_SMTPAccountName_External, _SMTPAccountName_External); //"drobo@JAGManager.com");
                            break;

                        case AccountSource.SystemNotifications:
                            sc.Host = _SMTPHostAddress_SystemNotifications;
                            sc.Port = _SMTPHostPortNumber_SystemNotifications;
                            sc.EnableSsl = _SMTPEnableSSL_SystemNotifications;
                            sc.Credentials = new System.Net.NetworkCredential(_SMTPAccountName_SystemNotifications, _SMTPAccountPassword_SystemNotifications);
                            m.From = new MailAddress(_SMTPAccountName_SystemNotifications, _SMTPAccountName_SystemNotifications); //"drobo@JAGManager.com");
                            break;

                        case AccountSource.BonusCheck:
                            sc.Host = _SMTPHostAddress_BonusCheck;
                            sc.Port = _SMTPHostPortNumber_BonusCheck;
                            sc.EnableSsl = _SMTPEnableSSL_BonusCheck;
                            sc.Credentials = new System.Net.NetworkCredential(_SMTPAccountName_BonusCheck, _SMTPAccountPassword_BonusCheck);
                            m.From = new MailAddress(_SMTPAccountName_BonusCheck, _SMTPAccountName_BonusCheck); //"drobo@JAGManager.com");
                            break;

                    }

                    //    //MessageBox.Show(String.Format("AccountName: {0}  AccountPW: {1}", _SMTPAccountName_HelpDesk, _SMTPAccountPassword_HelpDesk));


                    //using (var smtpClient = new SmtpClient())
                    //{
                    //    await smtpClient.SendMailAsync(m);
                    //}


                    //sc.Send(m);

                    sc.SendCompleted += (s, e) =>
                    {
                        sc.Dispose();
                        m.Dispose();
                    };

                    sc.SendAsync(m, null);
                }
              

                //m.Dispose();

            }
            catch (Exception ex)
            {
                throw new ApplicationException(String.Format("Unexpected Error.{0} Class: Email.cs{0} Error: {1}", System.Environment.NewLine, ex.Message));
                 //Log error somehow
            }

          //  	public static void CreateTestMessage4(string server)
		        //{
			       // MailAddress from = new MailAddress("ben@contoso.com");
			       // MailAddress to = new MailAddress("Jane@contoso.com");
			       // MailMessage message = new MailMessage(from, to);
			       // message.Subject = "Using the SmtpClient class.";
			       // message.Body = @"Using this feature, you can send an e-mail message from an application very easily.";
			       // SmtpClient client = new SmtpClient(server);
			       // Console.WriteLine("Sending an e-mail message to {0} by using SMTP host {1} port {2}.",
				      //   to.ToString(), client.Host, client.Port);

          //    try {
			       //   client.Send(message);
			       // }
			       // catch (Exception ex) {
			       //   Console.WriteLine("Exception caught in CreateTestMessage4(): {0}", 
          //                  ex.ToString() );			  
		        //  }
		        //}


        }


        // The code illustrates how the built-in document export functionality of the XtraRichEdit can be used to construct a simple application allowing you to send the document via email. A document, loaded into the RichEditControl, is sent in HTML email format.

        // To accomplish the task, we have to transform the document into the HTML formatted stream. Inline pictures will form a collection of linked resources (System.Net.Mail.LinkedResourceCollection ) for the email attachment. Common methods of the System.Net.Mail.MailMessage 
        // class are used to create a message. The message is sent with the help of the System.Net.Mail.SmtpClient class instance.

        // Let's elaborate a document export process further. To gain a control over RichEdit export, we construct a RichEditMailMessageExporter class, which implements the IUriProvider interface. This interface contains two methods - CreateCssUri and CreateImageUri. We use default 
        // CSS handling, so the CreateCssUri method always returns null. The CreateImageUri method is used to transform each document image into an object of the helper class - the AttachmentInfo class instance. An instance of this class contains an image's name, type and the data stream. 
        // An image is identified by its name, so this method returns a CID (Content-ID) URL containing the image name, to include a link to the image in the message body.
        // The CreateHtmlView method of the RichEditMailMessageExporter gets the content of the RichEdit document using the GetHtmlText method, handles the BeforeExport event to specify encoding and creates the System.Net.Mail.AlternateView object required for HTML email format. 
        // Note that the document's HTML code contains CID URIs constructed using the CreateImageUri method in place of images. Then a collection of AttachmentInfo objects, representing document images, is used to fill a collection of embedded resources for the message.
        // The Export method of the RichEditMailMessageExporter class calls the CreateHtmlView method to accomplish the major task, and adjusts the message parameters as required.
        // Now, when the main functionality is incorporated into the RichEditMailMessageExporter class, the code for creating and sending the message looks simple and straightforward. Create a message, fill in 'from' and 'to' fields, create an exporter and call its 'Export' method, 
        // create an smtp client instance, specify the E-mail account settings and call the 'Send' method to send a message.


        public class RichEditMailMessageExporter : DevExpress.Office.Services.IUriProvider
        {
            readonly RichEditControl control;
            readonly MailMessage message;
            List<AttachementInfo> attachments;
            int imageId;

            public RichEditMailMessageExporter(RichEditControl control, MailMessage message)
            {
                Guard.ArgumentNotNull(control, "control");
                Guard.ArgumentNotNull(message, "message");

                this.control = control;
                this.message = message;

            }

            public virtual void Export()
            {
                this.attachments = new List<AttachementInfo>();

                AlternateView htmlView = CreateHtmlView();
                message.AlternateViews.Add(htmlView);
                message.IsBodyHtml = true;
            }

            protected internal virtual AlternateView CreateHtmlView()
            {
                control.BeforeExport += OnBeforeExport;
                string htmlBody = control.Document.GetHtmlText(control.Document.Range, this);
                AlternateView view = AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, MediaTypeNames.Text.Html);
                control.BeforeExport -= OnBeforeExport;

                int count = attachments.Count;
                for (int i = 0; i < count; i++)
                {
                    AttachementInfo info = attachments[i];
                    LinkedResource resource = new LinkedResource(info.Stream, info.MimeType);
                    resource.ContentId = info.ContentId;
                    view.LinkedResources.Add(resource);
                }
                return view;
            }

            void OnBeforeExport(object sender, BeforeExportEventArgs e)
            {
                try
                {
                    HtmlDocumentExporterOptions options = e.Options as HtmlDocumentExporterOptions;
                    if (options != null)
                    {
                        options.Encoding = Encoding.UTF8;
                    }
                }
                catch (Exception ex)
                {
                    
                    throw;
                }
            }


            #region IUriProvider Members

            public string CreateCssUri(string rootUri, string styleText, string relativeUri)
            {
                return String.Empty;
            }
            public string CreateImageUri(string rootUri, OfficeImage image, string relativeUri)
            {
                string imageName = String.Format("image{0}", imageId);
                imageId++;

                OfficeImageFormat imageFormat = GetActualImageFormat(image.RawFormat);
                Stream stream = new MemoryStream(image.GetImageBytes(imageFormat));
                string mediaContentType = OfficeImage.GetContentType(imageFormat);
                AttachementInfo info = new AttachementInfo(stream, mediaContentType, imageName);
                attachments.Add(info);

                return "cid:" + imageName;
            }

            OfficeImageFormat GetActualImageFormat(OfficeImageFormat _officeImageFormat)
            {
                if (_officeImageFormat == OfficeImageFormat.Exif ||
                    _officeImageFormat == OfficeImageFormat.MemoryBmp)
                    return OfficeImageFormat.Png;
                else
                    return _officeImageFormat;
            }
            #endregion
        }

        public class AttachementInfo
        {
            Stream stream;
            string mimeType;
            string contentId;

            public AttachementInfo(Stream stream, string mimeType, string contentId)
            {
                this.stream = stream;
                this.mimeType = mimeType;
                this.contentId = contentId;
            }

            public Stream Stream { get { return stream; } }
            public string MimeType { get { return mimeType; } }
            public string ContentId { get { return contentId; } }
        }
    }
}
