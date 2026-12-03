using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using MicroFour.StrataFrame.Data;

namespace JAGManager.Forms
{
    partial class AboutBox : Form
    {
        public AboutBox()
        {
            InitializeComponent();
            this.Text = String.Format("About {0}", AssemblyTitle);
            this.lblProductName.Text = Application.ProductName; // AssemblyProduct;
            this.lblVersion.Text = String.Format("Version {0}", Application.ProductVersion); //AssemblyVersion);
            this.lblCopyright.Text = AssemblyCopyright;
            this.lblCompanyName.Text = AssemblyCompany;
            this.lblDescription.Text = AssemblyDescription;
            this.lblDBDataSource.Text = String.Format("Server:  {0}", GetSFDatabaseDataSource());
            this.lblDatabase.Text = String.Format("Database:  {0}", GetSFDatabaseName());
        }

        #region Assembly Attribute Accessors

        public string AssemblyTitle
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length > 0)
                {
                    AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                    if (titleAttribute.Title != "")
                    {
                        return titleAttribute.Title;
                    }
                }
                return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
            }
        }

        public string AssemblyVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public string AssemblyDescription
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public string AssemblyProduct
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyProductAttribute)attributes[0]).Product;
            }
        }

        public string AssemblyCopyright
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public string AssemblyCompany
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }
        #endregion

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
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

        private static string GetSFDatabaseDataSource()
        {

            System.Data.SqlClient.SqlConnectionStringBuilder connInfo = new System.Data.SqlClient.SqlConnectionStringBuilder(DataBasics.DataSources[0].ConnectionString);
            //string msg = "";
            return connInfo.DataSource;
            //msg += connInfo.InitialCatalog + ControlChars.CrLf;
            //msg += connInfo.UserID + ControlChars.CrLf;
            //msg += connInfo.Password + ControlChars.CrLf;
            //msg += connInfo.IntegratedSecurity.ToString();
            //return connInfo.InitialCatalog;
        }

    }
}
