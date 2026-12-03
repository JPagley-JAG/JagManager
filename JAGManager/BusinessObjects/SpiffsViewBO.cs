using JAGManager.Classes;
using MicroFour.StrataFrame.Business;
using MicroFour.StrataFrame.UI.Windows.Forms;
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
    public partial class SpiffsViewBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public SpiffsViewBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public SpiffsViewBO(IContainer container)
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
        protected SpiffsViewBO(SerializationInfo info, StreamingContext context)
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

        public void FillByPrimaryKeyValue(int primaryKeyValue)
        {
            string loSQL = string.Format("SELECT * FROM {0} WHERE {1} = @recordPK", TableName, SpiffsViewBOFieldNames.spif_PK.ToString());
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@recordPK", primaryKeyValue).SqlDbType = SqlDbType.Int;
                this.FillDataTable(cmd);
            }
        }

        public void FillByUserLocationsPermissionsIsNotApproved()
        {
            //            SELECT     Spiffs.*
            //FROM         SalesPeople INNER JOIN
            //                      Spiffs ON SalesPeople.sp_PK = Spiffs.spif_sp_PK
            //WHERE     (SalesPeople.sp_loc_PK = 1) OR
            //                      (SalesPeople.sp_loc_PK = 3)
            StringBuilder loSB = new StringBuilder();
            loSB.Append("SELECT SpiffsView.* ");
            loSB.Append("FROM  SalesPeople INNER JOIN SpiffsView ON SalesPeople.sp_PK = SpiffsView.spif_sp_PK ");
            loSB.Append(string.Format("WHERE ({0} = 0)", SpiffsViewBOFieldNames.spif_IsApproved.ToString()));
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleBO.SalesPeopleBOFieldNames.sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append(" AND (");
                    loSB.Append(loWhere);
                    loSB.Append(")");
                }
            }

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);

                // Determine if user has RBS permissions to edit all records
                if (GlobalMethods.ValidatePermission("Bonus Check View All", false))
                {
                    return;
                }

                object loSpif_sp_PK_Obj;
                int loSpif_sp_PK;

                using (SalesPeopleBO loSalesMgrBO = new SalesPeopleBO())
                {
                    loSalesMgrBO.FillByIsSalesManager();

                    // Loop through current data table rows
                    foreach (DataRow loRow in this.CurrentDataTable.Rows)
                    {
                        loSpif_sp_PK_Obj = loRow[SpiffsViewBOFieldNames.spif_sp_PK.ToString()];
                        if (loSpif_sp_PK_Obj != null)
                        {
                            loSpif_sp_PK = (int)loSpif_sp_PK_Obj;

                            // Loop through sales managers
                            foreach (SalesPeopleBO loSalesMgrBOItem in loSalesMgrBO.GetEnumerable())
                            {
                                // Determine if the record does NOT belong to the login user
                                if (loSalesMgrBOItem.sp_us_PK != MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK)
                                {
                                    // Determine if this row belongs to another sales manager's record
                                    if (loSalesMgrBOItem.sp_PK == loSpif_sp_PK)
                                    {
                                        loRow.Delete();
                                    }

                                }
                            }
                        }
                    }

                    this.CurrentDataTable.AcceptChanges();
                }
            }
        }

        //public void FillByUserLocationsPermissionsIsNotApproved()
        //{
        //    StringBuilder loSB = new StringBuilder();
        //    loSB.Append("SELECT SpiffsView.* ");
        //    loSB.Append("FROM  SalesPeople INNER JOIN SpiffsView ON SalesPeople.sp_PK = SpiffsView.spif_sp_PK ");
        //    loSB.Append(string.Format("WHERE ({0} = 0)", SpiffsViewBOFieldNames.spif_IsApproved.ToString()));
        //    using (LocationsBO loLocBO = new LocationsBO())
        //    {
        //        loLocBO.FillByUserPermissions();
        //        //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
        //        string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleBO.SalesPeopleBOFieldNames.sp_loc_PK.ToString());
        //        if (!String.IsNullOrEmpty(loWhere))
        //        {
        //            loSB.Append(" AND (");
        //            loSB.Append(loWhere);
        //            loSB.Append(")");
        //        }
        //    }

        //    //Console.WriteLine(loSB.ToString());

        //    using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
        //    {
        //        this.FillDataTable(cmd);
        //    }
        //}

        public void FillByUserLocationsPermissionsIsApproved()
        {
            StringBuilder loSB = new StringBuilder();
            loSB.Append("SELECT SpiffsView.* ");
            loSB.Append("FROM  SalesPeople INNER JOIN SpiffsView ON SalesPeople.sp_PK = SpiffsView.spif_sp_PK ");
            loSB.Append(string.Format("WHERE ({0} = 1)", SpiffsViewBOFieldNames.spif_IsApproved.ToString()));
            
            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SalesPeopleBO.SalesPeopleBOFieldNames.sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append(" AND (");
                    loSB.Append(loWhere);
                    loSB.Append(")");
                }
            }

            //Console.WriteLine(loSB.ToString());

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);

                // Determine if user has RBS permissions to edit all records
                if (GlobalMethods.ValidatePermission("Bonus Check View All", false))
                {
                    return;
                }

                object loSpif_sp_PK_Obj;
                int loSpif_sp_PK;

                using (SalesPeopleBO loSalesMgrBO = new SalesPeopleBO())
                {
                    loSalesMgrBO.FillByIsSalesManager();

                    // Loop through current data table rows
                    foreach (DataRow loRow in this.CurrentDataTable.Rows)
                    {
                        loSpif_sp_PK_Obj = loRow[SpiffsViewBOFieldNames.spif_sp_PK.ToString()];
                        if (loSpif_sp_PK_Obj != null)
                        {
                            loSpif_sp_PK = (int)loSpif_sp_PK_Obj;

                            // Loop through sales managers
                            foreach (SalesPeopleBO loSalesMgrBOItem in loSalesMgrBO.GetEnumerable())
                            {
                                // Determine if the record does NOT belong to the login user
                                if (loSalesMgrBOItem.sp_us_PK != MicroFour.StrataFrame.Security.SecurityBasics.CurrentUser.UserPK)
                                {
                                    // Determine if this row belongs to another sales manager's record
                                    if (loSalesMgrBOItem.sp_PK == loSpif_sp_PK)
                                    {
                                        loRow.Delete();
                                    }

                                }
                            }
                        }
                    }

                    this.CurrentDataTable.AcceptChanges();
                }
            }
        }

        public void FillByPrimaryKeyValuesList(System.Collections.ArrayList primaryKeyValuesList)
        {
            StringBuilder loSQL = new StringBuilder();
            foreach (int loPK in primaryKeyValuesList)
            {
                if (loSQL.Length == 0)
                {
                    loSQL.Append(String.Format("SELECT * FROM {0} WHERE ", TableName));
                    loSQL.Append(String.Format("{0} = {1}", SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString(), loPK));
                }
                else
                {
                    loSQL.Append(String.Format(" OR {0} = {1}", SpiffsViewBO.SpiffsViewBOFieldNames.spif_PK.ToString(), loPK));
                }
            }

            using (SqlCommand cmd = new SqlCommand(loSQL.ToString()))
            {
                this.FillDataTable(cmd);
           
            }
        }

        public void FillByUserLocationsPermissionsApprovedSpiffsNotImported()
        {
            StringBuilder loSB = new StringBuilder();
            loSB.Append("SELECT dbo.SpiffsView.* ");
            loSB.Append("FROM  dbo.SalesCompensationDetails RIGHT OUTER JOIN ");
            loSB.Append("dbo.SpiffsView ON dbo.SalesCompensationDetails.scd_spif_PK = dbo.SpiffsView.spif_PK ");
            loSB.Append("WHERE (dbo.SalesCompensationDetails.scd_PK IS NULL) AND (dbo.SpiffsView.spif_IsApproved = 1) ");

            using (LocationsBO loLocBO = new LocationsBO())
            {
                loLocBO.FillByUserPermissions();
                //loSB.Append("WHERE (sp_loc_PK = 1) OR (sp_loc_PK = 3)");
                string loWhere = loLocBO.GetUserLocationsPermissionsWhereStatement(SpiffsViewBO.SpiffsViewBOFieldNames.spif_sp_loc_PK.ToString());
                if (!String.IsNullOrEmpty(loWhere))
                {
                    loSB.Append(" AND (");
                    loSB.Append(loWhere);
                    loSB.Append(")");
                }
            }

            using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
            {
                this.FillDataTable(cmd);           
            }
        }

        #endregion

        #region Event Handlers

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void SpiffsViewBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void SpiffsViewBO_SetDefaultValues()
        {

        }

        #endregion


        #region Custom Field Properties

        ///// <summary>        
        ///// Provider property descriptors for the custom bindable fields        
        ///// </summary>        
        //protected override FieldPropertyDescriptor[] GetCustomBindablePropertyDescriptors()
        //{
        //    //-- Return the array of property descriptors            
        //    return new MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] { 
        //        new ReflectionPropertyDescriptor("spif_AuditCount_CustomField", typeof(SpiffsViewBO))};
        //}


        //[Browsable(false), BusinessFieldDisplayInEditor(), Description("spif_AuditCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        //public string spif_AuditCount_CustomField
        //{
        //    get
        //    {
        //        string _auditCount = "0 Changes";
        //        using (DataAuditsBO loBO = new DataAuditsBO())
        //        {
        //            loBO.FillByRecordPKAndTableName((int)this.CurrentRow[SpiffsViewBOFieldNames.spif_PK.ToString()], "Spiffs");
        //            if (loBO.Count > 0)
        //                _auditCount = string.Format("View {0} Changes", loBO.Count);
        //        }
        //        return _auditCount;
        //    }
        //}

        #endregion

    }
}
