using MicroFour.StrataFrame.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web;
using System.Net;

namespace JAGManager.Classes
{
    public sealed class GlobalMethods
    {
        public static string GetPublicIPAddress()
        {
            try
            {
                // Important for .NET Framework 4.5
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (WebClient client = new WebClient())
                {
                    return client.DownloadString("https://api.ipify.org").Trim();
                }
            }
            catch (Exception ex)
            {
                return "Unable to determine public IP: " + ex.Message;
            }
        }

        public static bool IsEmailValid(string strIn)
        {
            // Return true if strIn is in valid e-mail format.
            return System.Text.RegularExpressions.Regex.IsMatch(strIn, "^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$");
        }


        public static void HandledException(string exceptionMsg, string functionName)
        {
            //-- ToDo: add any error logging required.  To prevent the StrataFrame ApplicationErrorForm from showing,
            //   set:

            System.Text.StringBuilder loLogEntry = new System.Text.StringBuilder();

            // Create the exception log
            loLogEntry.AppendLine(String.Empty); //lcLogEntry &= ControlChars.CrLf
            loLogEntry.AppendLine("===== Handled Exception Found  =============================================");
            //lcLogEntry &= ControlChars.CrLf
            loLogEntry.AppendLine(DateTime.Now.ToString());//lcLogEntry &= DateTime.Now.ToString()
            //lcLogEntry &= ControlChars.CrLf
            loLogEntry.AppendLine(String.Format("User: {0}", System.Environment.UserName));
            loLogEntry.AppendLine(exceptionMsg);
            loLogEntry.AppendLine("----- Function Name ------------------------------------------------------------");//&= ControlChars.CrLf
            loLogEntry.AppendLine(functionName);

            //-- Write the log file
            System.IO.File.AppendAllText(MicroFour.StrataFrame.Tools.Common.AppPath() + "Errors.log", loLogEntry.ToString());

            //-- Show a message to the end user
            //MicroFour.StrataFrame.Application.StrataFrameApplication.ShowRedExceptionDialog(e.UnhandledException);

            //MsgBox(e.UnhandledException.Message)

            //-- Set the flag that this error was handle
            // e.Handled = true;
        }

        
        
        /// <summary>
        /// Parses money string to decimal and handles negative numbers
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static decimal ParseMoneyString(string input)
        {
            return decimal.Parse(Regex.Match(input, @"-?\d{1,3}(,\d{3})*(\.\d+)?").Value);
        }


        /// <summary>
        /// DisplayGridView
        /// </summary>
        /// <param name="dt"></param>
        public static void DisplayGridView(DataTable dataTable)
        {
            using (Form frm = new Form())
            {
                DataGridView grd = new DataGridView();
                grd.Dock = DockStyle.Fill;
                grd.DataSource = dataTable;
                frm.Controls.Add(grd);
                frm.ShowDialog();
            }
        }

        public static bool ValidatePermission(string permission, bool displayPermissionDeniedMessage)
        {
            string loMsg = string.Empty;

            if (SecurityBasics.CurrentUser.GetPermission(permission).Action != PermissionAction.Grant)
            {
                if (displayPermissionDeniedMessage)
                {
                    loMsg = String.Format(GlobalVariablesConstants.RBS_MSG_ACCESS_DENIED_TEMPLATE, permission);
                    DevExpress.XtraEditors.XtraMessageBox.Show(loMsg, GlobalVariablesConstants.MSG_MESSAGE_BOX_TITLE, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
                return false;
            }
            return true;
        }

        public static string TextToHtml(string text, string documentOrSpecialGridFieldName, string documentOrSpecialGridFieldNameHTML,
            string documentOrSpecialQuestionsGridFieldName, string documentOrSpecialQuestionsGridFieldNameHTML,
            string documentOrSpecialRequirementsGridFieldName, string documentOrSpecialRequirmentsGridFieldNameHTML)
        {
            StringBuilder loSB = new StringBuilder();

            text = HttpUtility.HtmlEncode(text);
            text = text.Replace("[NL]", "\r");
            text = text.Replace("[TAB]", "&nbsp;&nbsp;&nbsp");
            text = text.Replace("\r\n", "\r");
            text = text.Replace("\n", "\r");
            text = text.Replace("\r", "<br>\r\n");
            text = text.Replace("  ", " &nbsp;");

            if (!String.IsNullOrEmpty(documentOrSpecialGridFieldNameHTML))
                text = text.Replace(documentOrSpecialGridFieldName, documentOrSpecialGridFieldNameHTML);

            if (!String.IsNullOrEmpty(documentOrSpecialQuestionsGridFieldNameHTML))
                text = text.Replace(documentOrSpecialQuestionsGridFieldName, documentOrSpecialQuestionsGridFieldNameHTML);

            if (!String.IsNullOrEmpty(documentOrSpecialRequirmentsGridFieldNameHTML))
                text = text.Replace(documentOrSpecialRequirementsGridFieldName, documentOrSpecialRequirmentsGridFieldNameHTML);

            loSB.Append("<!DOCTYPE html>");
            loSB.Append("<html>");
            loSB.Append("<head>");
            loSB.Append("<style>");
            loSB.Append(" body {font-family: Tahoma; font-size: 11px; color: black }");
            //loSB.Append(" p.serif {font-family: \"Times New Roman\", Times, serif; font-size: 16px }");
            //loSB.Append(" p.tahoma16 {font-family: Tahoma; font-size: 16px; color: red }");
            //loSB.Append(" p.sansserif {font-family: Arial, Helvetica, sans-serif; font-size: 16px}");
            loSB.Append("</style>");
            loSB.Append("</head>");
            loSB.Append("<body>");
            //loSB.Append("<p class=\"tahoma16\">This is a paragraph Tahoma16.");
            //loSB.Append("</p>");
            loSB.Append("<p>");
            loSB.Append(text);
            loSB.Append("</p>");
            loSB.Append("</body>");
            loSB.Append("</html>");

            return loSB.ToString();
        }

    }
}
