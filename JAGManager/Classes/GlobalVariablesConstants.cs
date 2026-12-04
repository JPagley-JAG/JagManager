using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using JAGManager.BusinessObjects;
using MicroFour.StrataFrame.Security;
using System.Configuration;

namespace JAGManager.Classes
{
    class GlobalVariablesConstants
    {

        // These descriptions matches in the records in UsersGridLayouts table
        //public const string GRID_LAYOUT_DEFAULT_DESCRIPTION = "Default";
        //public const string GRID_LAYOUT_GOODYEAR_REPORT_DESCRIPTION = "Goodyear Report";
        //public const string GRID_LAYOUT_DOORPRIZE_REPORT_DESCRIPTION = "Door Prize Report";
        public const string MSG_MESSAGE_BOX_TITLE = "JAG Manager";
        public const string RBS_MSG_ACCESS_DENIED_TEMPLATE = "Access denied. You do not have '{0}' security permissions.";

        public static bool RunStandAloneSpiffsEntryForm;

        public const string GRID_LAYOUT_DEFAULT_DESCRIPTION = "Default";

        public static readonly string AzureClientId = System.Configuration.ConfigurationManager.AppSettings["AzureClientID"].ToString();
        public static readonly string AzureClientSecret = System.Configuration.ConfigurationManager.AppSettings["AzureClientSecret"].ToString();
        public static readonly string AzureScope = System.Configuration.ConfigurationManager.AppSettings["AzureScope"].ToString();
        public static readonly string AzureTokenEndpoint = System.Configuration.ConfigurationManager.AppSettings["AzureTokenEndPoint"].ToString();


        public static string SMTP_OAuth2AccessToken = "{" +
            "\"client_id\":\"" + AzureClientId + "\"," +
            "\"client_secret\":\"" + AzureClientSecret + "\"," +
            "\"token_endpoint\":\"" + AzureTokenEndpoint + "\"," +
            "\"scope\":\"" + AzureScope + "\"" +
            "}";
       
         //public static string SMTP_OAuth2AccessToken = "{" +
         //           "\"client_id\":\"xxxxx\"," +
         //           "\"client_secret\":\"[SECRET REMOVED]\"," +
         //           "\"token_endpoint\":\"https://login.microsoftonline.com/0d798595-39f3-4bce-805b-24444834b1df/oauth2/v2.0/token\"," +
         //           "\"scope\":\"https://outlook.office365.com/.default\"" +
         //           "}";

        public static string SMTPHostAddress_SystemNotifications = System.Configuration.ConfigurationManager.AppSettings["SMTPHostAddress_SystemNotifications"].ToString();
        public static int SMTPHostPortNumber_SystemNotifications = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPHostPortNumber_SystemNotifications"].ToString());
        public static bool SMTPEnableSSL_SystemNotifications = (ConfigurationManager.AppSettings["SMTPEnableSSL_SystemNotifications"].ToString() == "true" ? true : false);
        public static string SMTPAccountName_SystemNotifications = ConfigurationManager.AppSettings["SMTPAccountName_SystemNotifications"].ToString();
        public static string SMTPAccountPassword_SystemNotifications = ConfigurationManager.AppSettings["SMTPAccountPassword_SystemNotifications"].ToString();

        public static string SMTPHostAddress_BonusCheck = System.Configuration.ConfigurationManager.AppSettings["SMTPHostAddress_BonusCheck"].ToString();
        public static int SMTPHostPortNumber_BonusCheck = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPHostPortNumber_BonusCheck"].ToString());
        public static bool SMTPEnableSSL_BonusCheck = (ConfigurationManager.AppSettings["SMTPEnableSSL_BonusCheck"].ToString() == "true" ? true : false);
        public static string SMTPAccountName_BonusCheck = ConfigurationManager.AppSettings["SMTPAccountName_BonusCheck"].ToString();
        public static string SMTPAccountPassword_BonusCheck = ConfigurationManager.AppSettings["SMTPAccountPassword_BonusCheck"].ToString();

        public static string ApplicationTitleWithUserName
        {
            get
            {
                string userName = "Unknown";
                string currentVersion = System.Windows.Forms.Application.ProductVersion;  //System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
                string title = System.Windows.Forms.Application.ProductName;	//.Assembly.GetExecutingAssembly.GetName.Name.tostring
                using (SFSUsersViewBO loUserBO = new SFSUsersViewBO())
                {
                    loUserBO.FillByUserPK(SecurityBasics.CurrentUser.UserPK);
                    if (loUserBO.Count > 0)
                        userName = loUserBO.us_DisplayName;
                }
                //string userName = MicroFour.StrataFrame.Security.BusinessObjects.SFSUsersBO.RetrieveDisplayName(MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);
                //_ApplicationTitle = String.Format("{0} - Version {1}", title, currentVersion);
                if (userName.Equals("Unknown"))
                {
                    return String.Format("{0} - Version {1}", title, currentVersion);

                }
                else
                {
                    return String.Format("{0} ( User - {1} )", title, userName);
                    //return String.Format("{0} - Version {1} (User - {2})", title, currentVersion, userName);

                }
            }

        }


        public static string ApplicationTitleLoginForm
        {
            get
            {
                string currentVersion = System.Windows.Forms.Application.ProductVersion;  //System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
                string title = System.Windows.Forms.Application.ProductName;	//.Assembly.GetExecutingAssembly.GetName.Name.tostring
                string userName = MicroFour.StrataFrame.Security.BusinessObjects.SFSUsersBO.RetrieveDisplayName(MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK);
                //_ApplicationTitle = String.Format("{0} - Version {1}", title, currentVersion);
                //if (userName.Equals("Unknown"))
                //{
                    return String.Format("{0} - Version {1}", title, currentVersion);

                //}
                //else
                //{
                //    return String.Format("{0}", title);
                //    //return String.Format("{0} - Version {1} (User - {2})", title, currentVersion, userName);

                //}
            }

        }

        public static string ApplicationVersion
        {
            get
            {
                string currentVersion = System.Windows.Forms.Application.ProductVersion;  //System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
                return String.Format("Version {0}", currentVersion);
            }
        }
    }
}
