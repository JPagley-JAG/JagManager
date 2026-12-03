using MicroFour.StrataFrame.Business;
using MicroFour.StrataFrame.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Serialization;
using System.Text;

namespace JAGManager.BusinessObjects
{
    [Serializable()]
    public partial class LocationsBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public LocationsBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public LocationsBO(IContainer container)
            : base()
        {
            container.Add(this);

            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="info">The SerializationInfo for the object to create.</param>
        /// <param name="context">The StreamingContext for the source stream.</param>
        protected LocationsBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods

        public void FillAll()
        {
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM " + TableName))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByActive()
        {
            string loSQL = string.Format("SELECT * FROM {0} WHERE {1} = 0", TableName, LocationsBOFieldNames.loc_IsInactive.ToString()); //       WHERE     (sp_LastName LIKE N'%snowman%')
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByUserPermissions()
        {
            // Making a Location InActive will cause all transfers associated with the location not to show in query.
            object loPerm;
            string loSQL = string.Format("SELECT * FROM " + TableName + " Where loc_RBSPermissionKey IS NOT NULL AND loc_IsInActive = 0 ORDER BY loc_Description");
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                this.FillDataTable(cmd);
                foreach (DataRow loRow in this.CurrentDataTable.Rows)
	            {
                    loPerm = loRow[LocationsBOFieldNames.loc_RBSPermissionKey.ToString()];
		            if (SecurityBasics.CurrentUser.GetPermission(loPerm.ToString()).Action == MicroFour.StrataFrame.Security.PermissionAction.Deny)
                    {
                        loRow.Delete();
                    }
	            }
                this.CurrentDataTable.AcceptChanges();
            }

            //Classes.Queries.DisplayGridView(this.CurrentDataTable, "LocationsBO.FillByUserPermissions");
        }

        //Me.FillDataTable(sSQL)
        //For Each row As DataRow In Me.CurrentDataTable.Rows
        //    If SecurityBasics.CurrentUser.GetPermission(row("RBSPermissionKey").ToString).Action = MicroFour.StrataFrame.Security.PermissionAction.Deny Then
        //        row.Delete()
        //    End If
        //Next
        //Me.CurrentDataTable.AcceptChanges()


        //'Using frm As New Form
        //'	Dim grd As New DataGridView
        //'	grd.Dock = DockStyle.Fill
        //'	grd.DataSource = Me.CurrentDataTable
        //'	frm.Text = "LocationsViewBO.FillByUserPermissions"
        //'	frm.Controls.Add(grd)
        //'	frm.ShowDialog()
        //'End Using

        //End Sub

        #endregion

        #region Methods

        public string GetUserLocationsPermissionsWhereStatement(string tableLocationPKFieldName)
        {
            StringBuilder loSB = new StringBuilder();
            foreach (LocationsBO loItemBO in this.GetEnumerable())
            {
                if (loSB.Length == 0)
                    loSB.Append(string.Format("({0} = {1})", tableLocationPKFieldName, loItemBO.loc_PK));
                else
                    loSB.Append(string.Format(" OR ({0} = {1})", tableLocationPKFieldName, loItemBO.loc_PK));

            }
            return loSB.ToString();
        }

        #endregion

        #region Event Handlers

        private void LocationsBO_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            this.loc_ModifiedAt = DateTime.Now;
            this.loc_ModifiedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
        }

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void LocationsBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {
            // Set this variable to control how unbound controls clear if there is an error.
            string loErrorMessage = "This field requires a value.";

            if (String.IsNullOrEmpty(this.loc_Description))
            {
                AddBrokenRule(LocationsBOFieldNames.loc_Description, loErrorMessage);
            }

            loErrorMessage = "This field must be greater than $0.00.";

            if (this.loc_MinimumHourlyWage == 0)
            {
                AddBrokenRule(LocationsBOFieldNames.loc_MinimumHourlyWage, loErrorMessage);
            }
        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void LocationsBO_SetDefaultValues()
        {
            this.loc_CreatedAt = DateTime.Now;
            this.loc_CreatedBy_us_PK = MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK;
            this.loc_Description = string.Empty;
            this.loc_IsInactive = false;
            this.loc_MinimumHourlyWage = 0;
            this.loc_RBSPermissionKey = string.Empty;
        }

        #endregion

    }
}
