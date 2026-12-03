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
    public partial class SpiffsBO : BaseBO //MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public SpiffsBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public SpiffsBO(IContainer container)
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
        protected SpiffsBO(SerializationInfo info, StreamingContext context)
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

        public void FillByPrimaryKeyValuesList(System.Collections.ArrayList primaryKeyValuesList)
        {
            StringBuilder loSQL = new StringBuilder();
            foreach (int loPK in primaryKeyValuesList)
            {
                if (loSQL.Length == 0)
                {
                    loSQL.Append(String.Format("SELECT * FROM {0} WHERE ", TableName));
                    loSQL.Append(String.Format("{0} = {1}", SpiffsBO.SpiffsBOFieldNames.spif_PK.ToString(), loPK));
                }
                else
                {
                    loSQL.Append(String.Format(" OR {0} = {1}", SpiffsBO.SpiffsBOFieldNames.spif_PK.ToString(), loPK));
                }
            }

            using (SqlCommand cmd = new SqlCommand(loSQL.ToString()))
            {
                this.FillDataTable(cmd);
            }
        }

        public void FillByIsApprovedAndSalesPersonPKAndPayrollDate(int salesPersonPK, DateTime payrollDate)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} = @payrollDate AND {3} = 1 ", TableName, 
                                                                                SpiffsBOFieldNames.spif_sp_PK.ToString(), 
                                                                                SpiffsBOFieldNames.spif_PayrollDate.ToString(), 
                                                                                SpiffsBOFieldNames.spif_IsApproved.ToString());
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@payrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
                this.FillDataTable(cmd);
            }
        }

        public void FillByIsApprovedAndSalesPersonPKAndPayrollDateAndIsNotEndOfMonth(int salesPersonPK, DateTime payrollDate)
        {
            string loSQL = String.Format("SELECT * FROM {0} WHERE {1} = @salesPersonPK AND {2} = @payrollDate AND {3} = 1 AND {4} = 0 AND {5} = 0 ", TableName,
                                                                                SpiffsBOFieldNames.spif_sp_PK.ToString(),
                                                                                SpiffsBOFieldNames.spif_PayrollDate.ToString(),
                                                                                SpiffsBOFieldNames.spif_IsApproved.ToString(),
                                                                                SpiffsBOFieldNames.spif_IsEndOfMonth.ToString(),
                                                                                SpiffsBOFieldNames.spif_IsEndOfMonthRegularPay.ToString());
            using (SqlCommand cmd = new SqlCommand(loSQL))
            {
                cmd.Parameters.AddWithValue("@salesPersonPK", salesPersonPK).SqlDbType = SqlDbType.Int;
                cmd.Parameters.AddWithValue("@payrollDate", payrollDate).SqlDbType = SqlDbType.DateTime;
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
            loSB.Append("SELECT Spiffs.* ");
            loSB.Append("FROM  SalesPeople INNER JOIN Spiffs ON SalesPeople.sp_PK = Spiffs.spif_sp_PK ");
            loSB.Append(string.Format("WHERE ({0} = 0)", SpiffsBOFieldNames.spif_IsApproved.ToString()));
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
                        loSpif_sp_PK_Obj = loRow[SpiffsBOFieldNames.spif_sp_PK.ToString()];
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

        //public void FillByUserLocationsPermissionsIsApproved()
        //{
        //    //            SELECT     Spiffs.*
        //    //FROM         SalesPeople INNER JOIN
        //    //                      Spiffs ON SalesPeople.sp_PK = Spiffs.spif_sp_PK
        //    //WHERE     (SalesPeople.sp_loc_PK = 1) OR
        //    //                      (SalesPeople.sp_loc_PK = 3)
        //    StringBuilder loSB = new StringBuilder();
        //    loSB.Append("SELECT Spiffs.* ");
        //    loSB.Append("FROM  SalesPeople INNER JOIN Spiffs ON SalesPeople.sp_PK = Spiffs.spif_sp_PK ");
        //    loSB.Append(string.Format("WHERE ({0} = 1)", SpiffsBOFieldNames.spif_IsApproved.ToString()));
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

        //    using (SqlCommand cmd = new SqlCommand(loSB.ToString()))
        //    {
        //        this.FillDataTable(cmd);
        //    }
        //}

        
        #endregion

        #region Event Handlers

        private void SpiffsBO_BeforeSave(MicroFour.StrataFrame.Data.BeforeSaveUndoEventArgs e)
        {
            // Updated at the form grid view level
            //if (this.Count > 0)
            //{
            //    this.spif_ModifiedAt = DateTime.Now;
            //    this.spif_ModifiedByName = "Modified By Name";
            //}
        }

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void SpiffsBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void SpiffsBO_SetDefaultValues()
        {
            this.spif_Amount = 0;
            this.spif_ApprovedBy_us_PK = 0;
            this.spif_ApprovedAt = new DateTime(1800, 1, 1);
            this.spif_CashAmount = 0;
            this.spif_CreatedAt = DateTime.Now;
            this.spif_CreatedByName = string.Empty;
            this.spif_CustomerName = string.Empty;
            this.spif_IsEndOfMonth = false;
            this.spif_ModifiedByName = string.Empty;
            this.spif_Note = string.Empty;
            this.spif_PayrollDate = new DateTime(1800, 1, 1);
            this.spif_SaleDate = new DateTime(1800, 1, 1);
            this.spif_StockNumber = string.Empty;
            this.spif_IsApproved = false;
            this.spif_IsVerified = false;
            this.spif_VerifiedAt = new DateTime(1800, 1, 1);
            this.spif_VerifiedBy_us_PK = 0;
            this.spif_IsApplyToPayrollDraw = false;
            this.spif_IsEndOfMonthRegularPay = false;
            this.spif_ExpenseMonthDate = new DateTime(1800, 1, 1);
            this.spif_EndOfMonthAmount = 0;
            this.spif_EndOfMonthRegularPayAmount = 0;
        }

        #endregion

        #region Custom Field Properties

        /// <summary>        
        /// Provider property descriptors for the custom bindable fields        
        /// </summary>        
        protected override FieldPropertyDescriptor[] GetCustomBindablePropertyDescriptors()
        {
            //-- Return the array of property descriptors            
            return new MicroFour.StrataFrame.Business.FieldPropertyDescriptor[] { 
                new ReflectionPropertyDescriptor("spif_AuditCount_CustomField", typeof(SpiffsBO)),
           		new MicroFour.StrataFrame.Business.ReflectionPropertyDescriptor("spif_SalesPerson_Location_CustomField", typeof(SpiffsBO))};
         }


        [Browsable(false), BusinessFieldDisplayInEditor(), Description("spif_AuditCount_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string spif_AuditCount_CustomField
        {
            get
            {
                string _auditCount = "0 Changes";
                using (DataAuditsBO loBO = new DataAuditsBO())
                {
                    loBO.FillByRecordPKAndTableName((int)this.CurrentRow[SpiffsBOFieldNames.spif_PK.ToString()], this.TableName);
                    if (loBO.Count > 0)
                        _auditCount = string.Format("View {0} Changes", loBO.Count);
                }
                return _auditCount;
            }
        }

        /// <summary>
        /// spif_SalesPerson_Location_CustomField
        /// </summary>
        /// <remarks></remarks>
        [Browsable(false), BusinessFieldDisplayInEditor(), Description("spif_SalesPerson_Location_CustomField"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public System.String spif_SalesPerson_Location_CustomField
        {
            get
            {
                using (SalesPeopleViewBO loBO = new SalesPeopleViewBO())
                {
                    loBO.FillByPrimaryKeyValue(this.spif_sp_PK);
                    if (loBO.Count == 1)
                        return loBO.sp_loc_Description;
                }
                return "Unknown";
            }
        }
        #endregion
 

    }
}
