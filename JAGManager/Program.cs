using MicroFour.StrataFrame.Application;
using MicroFour.StrataFrame.Data;
using MicroFour.StrataFrame.Security;
using MicroFour.StrataFrame.Security.BusinessObjects;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using JAGManager.Forms;
using JAGManager.BusinessObjects;

namespace JAGManager
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            string[] args = null;
            args = Environment.GetCommandLineArgs();
            if (args != null)
            { HandleArgs(args); }

            DevExpress.UserSkins.BonusSkins.Register();

            //-- Enable visual styles on the application
            Application.EnableVisualStyles();

            //-- Add event handlers for the application events
            StrataFrameApplication.ShowGateway +=
                new StrataFrameApplication.ShowGatewayEventHandler(
                ShowGateway);
            StrataFrameApplication.InitializingApplication +=
                new StrataFrameApplication.InitializingApplicationEventHandler(
                InitApplication);
            StrataFrameApplication.SetDataSources +=
                new StrataFrameApplication.SetDataSourcesEventHandler(
                SetDataSources);
            StrataFrameApplication.UnhandledExceptionFound +=
                new StrataFrameApplication.UnhandledExceptionFoundEventHandler(
                UnhandledExceptionFound);
            StrataFrameApplication.ShowLoginAndInitializeForm +=
                new StrataFrameApplication.ShowLoginAndInitializeFormEventHandler(
                ShowLoginAndInitMainForm);

            //-- Run the application
            StrataFrameApplication.RunApplication();

            //-- Stop the session monitoring before the application exits to remove the low-level event handlers
            SessionLock.StopSessionMonitoring();
        }

        /// <summary>
        /// Assign variables based line command arguments
        /// </summary>
        /// <param name="args"></param>
        private static void HandleArgs(string[] args)
        {
            string argument = null;
            //bool allowMultipleInstances = false;
            foreach (string argument_loopVariable in args)
            {
                argument = argument_loopVariable;
                if (argument.Equals("/s") | argument.Equals("/S") | argument.Equals("\\s") | argument.Equals("\\S"))
                {
                    Classes.GlobalVariablesConstants.RunStandAloneSpiffsEntryForm = true;
                    //Console.WriteLine(argument)
                }


            }

            //if (!allowMultipleInstances) 
            //{
            //    CheckForMultipleInstances();
            //}
        }


        /// <summary>
        /// Gets the connection string if the application will use a custom method to aquire the connection
        /// string rather than the StrataFrame Connection String Manager (optional)
        /// </summary>
        /// <remarks></remarks>
        private static void SetDataSources()
        {
            //   1) Set the connection information below including the connection application settings and the
            //           required settings information and then call the ConnectionManager's SetConnections() method.
            //
            //          OR
            //
            //        2) Manually set the DataSourceItems on the DataSources collection below.

            //  -- You can set as many data sources as necessary.  The business objects use the data source specified
            //     by their DataSourceKey property (defaults to "").


            //------------------------------------
            //  Using the Connection Manager
            //------------------------------------

            //-- Set the information specific to this application and the data sources
            //       The application key:
            ConnectionManager.ApplicationKey = "JAGManager";// "JenkinsCars";
            ConnectionManager.ApplicationDefaultTitle = "JAGManager Connection"; // "JenkinsCars Connection";
            ConnectionManager.ApplicationDefaultDescription = "This application connection is used by JAGManager";

            //-- Set the required data source information so that the ConnectionManager can gather it
            //      SQL Connection
            ConnectionManager.AddRequiredDataSourceItem("", "SQL Connection",
                DataSourceTypeOptions.SqlServer, "MyDatabase", "This connection is used by JAGManager.");
            //      Oracle Connection
            //ConnectionManager.AddRequiredDataSourceItem("", "Oracle Connection", 
            //    DataSourceTypeOptions.Oracle, "", "This connection is used by JAGManager.");
            //      Access Connection
            //ConnectionManager.AddRequiredDataSourceItem("", "Access Connection", 
            //    DataSourceTypeOptions.MicrosoftAccess, "", "This connection is used by JAGManager.");
            //      FoxPro Connection
            //ConnectionManager.AddRequiredDataSourceItem("", "Visual Fox Pro Connection", 
            //    DataSourceTypeOptions.VisualFoxPro, "", "This connection is used by JAGManager.");

            //-- Make the call to SetConnections which will gather the connection information, show the connection wizard
            //   if needed and set the DataSources collection on the DataLayer class.
            //ConnectionManager.SetConnections();


            //------------------------------------
            //  Setting the data sources manually
            //------------------------------------
            //-- SQL Server
            //DataLayer.DataSources.Add(new SqlDataSourceItem("", "myconnectionstring"));

            //-- Oracle
            //DataLayer.DataSources.Add(new OracleDataSourceItem("", "myconnectionstring"));

            //-- Microsoft Access
            //DataLayer.DataSources.Add(new AccessDataSourceItem("", "myconnectionstring"));

            //-- Visual Fox Pro
            //DataLayer.DataSources.Add(new VfpDataSourceItem("", "myconnectionstring"));

            string loConn = System.Configuration.ConfigurationManager.ConnectionStrings["DBConnectionString"].ToString();

            DataLayer.DataSources.Add(new SqlDataSourceItem("", loConn));

            //-- ToDo:  Set the data source key for the security tables
            SecurityBasics.SecurityDataSourceKey = "";
        }

        /// <summary>
        /// Shows the "Gateway" form (a custom form that gives the user a choice to launch different components
        /// within the application) (optional)
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private static void ShowGateway(ShowGatewayEventArgs e)
        {
            //-- Inform the application to not show the "Gateway" form again after the main form has closed
            e.ShowGatewayAfterMainFormClose = false;
        }

        /// <summary>
        /// Shows a login form before a main form is shown and allows security to be checked before the application
        /// launches the main form (optional)
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private static void ShowLoginAndInitMainForm(ShowLoginAndInitFormEventArgs e)
        {
            if (Classes.GlobalVariablesConstants.RunStandAloneSpiffsEntryForm)
            {
                return;
            }

            if (AuthenticateRememberMeUser())
            {
                return;
            }
            
            //-- Set the login form to your custom login form (optional)
            Login.LoginFormType = typeof(LoginCustom);

            //-- Show the login form and authenticate the user
            e.ShowMainForm = Login.ShowLoginAndAuthUser(true);
        }

        /// <summary>
        /// Provides a centralized location to add any initialization parameters that need to be set before
        /// the application is loaded and defines the form types used as main forms by the application
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private static void InitApplication(InitializingApplicationEventArgs e)
        {

            DisplayDemoMessage();

            //-- Add the main form type
            //-- If more than one form is added to the collection, they can be chosen by showing a "Gateway" form
            //   and supplying the index of the form to show (At least 1 form type must be added to the collection
            if (Classes.GlobalVariablesConstants.RunStandAloneSpiffsEntryForm)
            {
                e.Forms.Add(typeof(JAGManager.Forms.SpiffsEntryForm));
            }

            else
            {
                //-- Add the main form type
                //-- If more than one form is added to the collection, they can be chosen by showing a "Gateway" form
                //   and supplying the index of the form to show (At least 1 form type must be added to the collection
                e.Forms.Add(typeof(JAGManager.Forms.MainMDIForm));
            }

            //-- ToDo:  Add any extra application initialization
            MicroFour.StrataFrame.UI.Localization.MessageKeyType = MicroFour.StrataFrame.Messaging.MessageKeyDataType.XML;
            MicroFour.StrataFrame.UI.Localization.MessageLocaleID = MicroFour.StrataFrame.UI.Localization.GetActiveLanguage("JAGManager", "", false); ;

            //-- ToDo:  Configure the security settings
            //--------------------------------------------
            //-- Retrieve the global preferences
            SFSPreferencesBO.RetrieveSecurityPreferences();

            //-- Set the encryption key and vector for the user data
            SecurityBasics.SetSecurityKeyAndVectorForUserAuthentication("MySecurityKey");

            //-- Start the session locking monitor & set the quick key to lock the application
            //SessionLock.StartSessionMonitoring();
            //SessionLock.SessionLockKey = Keys.F11;

            //-- Set the administrative and security maintenance usernames and passwords
            SecurityBasics.AdministratorUserName = "Administrator";
            SecurityBasics.AdministratorPassword = "admin" + DateTime.Now.Day.ToString(); //-- set the admin password so that it changes from day to day
            SecurityBasics.AdministratorUserPk = -1;

            SecurityBasics.SecurityMaintenanceUserName = "SecurityUser";
            SecurityBasics.SecurityMaintenancePassword = "mySecurityUserPass1";
            SecurityBasics.SecurityMaintenanceUserPk = -2;

            //-- Set the default actions for security enabled objects within the application
            SecurityBasics.DefaultPermissionInfo = new PermissionInfo(PermissionAction.Deny,
                "Access Denied.", DeniedActions.Message);
            SecurityBasics.DefaultPermissionAction = PermissionAction.Deny;
            SecurityBasics.DefaultBlockedMsg = "Access Denied.";
            //SecurityBasics.DefaultBlockedMsgKey = "AccessDeniedKey";
            SecurityBasics.BlockedReplacementCharacter = '*';
            SecurityBasics.BlockedReplacementRegex = @"[A-Za-z0-9@]";

            //-- Determine whether to allow Windows authentication
            SecurityBasics.AllowWindowsAuth = false;
        }

        /// <summary>
        /// Catches any unhandled exception within the application and provides a place to log the information
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private static void UnhandledExceptionFound(UnhandledExceptionFoundEventArgs e)
        {
            //-- ToDo: add any error logging required.  To prevent the StrataFrame ApplicationErrorForm from showing,
            //   set:
            //   e.Handled = true
            //-- ToDo: add any error logging required.  To prevent the StrataFrame ApplicationErrorForm from showing,
            //   set:

            System.Text.StringBuilder loLogEntry = new System.Text.StringBuilder();


            // Create the exception log
            loLogEntry.AppendLine(String.Empty); //lcLogEntry &= ControlChars.CrLf
            loLogEntry.AppendLine("===== Unhandled Exception Found  =============================================");
            //lcLogEntry &= ControlChars.CrLf
            loLogEntry.AppendLine(DateTime.Now.ToString());//lcLogEntry &= DateTime.Now.ToString()
            //lcLogEntry &= ControlChars.CrLf
            loLogEntry.AppendLine(String.Format("User: {0}", System.Environment.UserName));
            loLogEntry.AppendLine(e.UnhandledException.Message);
            loLogEntry.AppendLine("----- Stack Trace ------------------------------------------------------------");//&= ControlChars.CrLf
            loLogEntry.AppendLine(e.UnhandledException.StackTrace);

            //-- Write the log file
            System.IO.File.AppendAllText(MicroFour.StrataFrame.Tools.Common.AppPath() + "Errors.log", loLogEntry.ToString());

            //-- Show a message to the end user
            MicroFour.StrataFrame.Application.StrataFrameApplication.ShowRedExceptionDialog(e.UnhandledException);

            //MsgBox(e.UnhandledException.Message)

            //-- Set the flag that this error was handle
            e.Handled = true;
        }

        private static bool AuthenticateRememberMeUser()
        {
            Login.LoginResult loResult;
            string loUsername;
            string loPassword;

            using (LoginCacheBO loBO = new LoginCacheBO())
            {
                loBO.FillByUsername(System.Environment.UserName);
                if (loBO.Count != 1)
                {
                    return false;
                }
                else
                {
                    if (loBO.lc_Username.Equals("jpagley"))
                    {
                        loPassword = "local";
                    }
                    {
                        loUsername = loBO.lc_Username;
                        loPassword = loBO.lc_Password;
                    }
                }
            }

            //-- Attempt to authenticate the user
            loResult = Login.SetLoggedInUser(loUsername, loPassword, "");

            //-- If the result if Success, AdminLoggedOn, or SecMaintUserLoggedOn, the
            //   SecurityBasics.CurrentUser object will be changed to the correct user

            //-- Do something based upon the result
            switch (loResult)
            {
                case Login.LoginResult.Success:
                    //sb.AppendLine("Login successful.");
                    //userName = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserName;
                    //sb.AppendLine(userName);
                    //this.lblMessage.Text = sb.ToString();
                    //return MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
                    return true;

                case Login.LoginResult.Failure:
                    //MessageBox.Show("Login failed.");
                    return false;

                case Login.LoginResult.UserDeactivated:
                    MessageBox.Show("User Deactivated.", "Security Notification", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;

                default:
                    MessageBox.Show("Unexpected Error: No login result returned.", "Security Notification", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
            }

        }

        private static void DisplayDemoMessage()
        {
            if (GetSFDatabaseName() != "JenkinsCars")
            {
                System.Windows.Forms.MessageBox.Show("You are running in DEMO mode connected to database " + GetSFDatabaseName(), "System Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static string GetSFDatabaseName()
        {

            System.Data.SqlClient.SqlConnectionStringBuilder connInfo = new System.Data.SqlClient.SqlConnectionStringBuilder(DataBasics.DataSources[0].ConnectionString);
            //string msg = "";
            //msg += connInfo.DataSource + ControlChars.CrLf;
            //msg += connInfo.InitialCatalog + ControlChars.CrLf;
            //msg += connInfo.UserID + ControlChars.CrLf;
            //msg += connInfo.Password + ControlChars.CrLf;
            //msg += connInfo.IntegratedSecurity.ToString();
            return connInfo.InitialCatalog;
        }
    }
}