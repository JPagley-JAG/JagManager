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
    public partial class BaseBO : MicroFour.StrataFrame.Business.BusinessLayer
    {

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        public BaseBO()
            : base()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the BusinessObject1 class.
        /// </summary>
        /// <param name="container">The IContainer to which this business object will be added.</param>
        public BaseBO(IContainer container)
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
        protected BaseBO(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
            InitializeComponent();
        }

        #endregion

        #region Data Retrieval Methods



        #endregion

        #region Event Handlers

        /// <summary>
        /// Checks the business rules on the current row
        /// </summary>
        /// <param name="e"></param>
        /// <remarks></remarks>
        private void BaseBO_CheckRulesOnCurrentRow(CheckRulesEventArgs e)
        {

        }

        /// <summary>
        /// Sets the default values for a new row
        /// </summary>
        /// <remarks></remarks>
        private void BaseBO_SetDefaultValues()
        {

        }

        #endregion


        #region Properties

        List<string> _NonAuditFieldNames = new List<string>();
        public List<string> NonAuditFieldNames
        {
            get
            {
                this.FillNonAuditFieldNames();
                return _NonAuditFieldNames;
            }
        }

        //UserDetailItemCollection _UserDetailItemColl = new UserDetailItemCollection();
        //public UserDetailItemCollection SystemNotificationUserDetailItemCollection
        //{
        //    get { return _UserDetailItemColl; }
        //}

        private string _SystemNotificationEmailAddressesString;
        public string SystemNotificationEmailAddressesString
        {
            get
            {
                //this.SN_SetEmailRecipientsListAndString();
                return _SystemNotificationEmailAddressesString;
            }
            //set { _SystemNotificationEmailAddresses = value; }
        }

        //private string _SystemNotificationEmailAddressesList;
        //public string SystemNotificationEmailAddressesList
        //{
        //    get {
        //        //this.SN_SetEmailRecipientsListAndString();
        //        return _SystemNotificationEmailAddressesList; 
        //    }
        //    //set { _SystemNotificationEmailAddressesLiset = value; }
        //}

        #endregion

        #region Methods
        
        private void DeleteDataAudits(int recordPK)
        {
            using (DataAuditsBO loBO = new DataAuditsBO())
            {
                loBO.DeleteByRecordPK(recordPK, this.TableName);
            }
        }

        private void FillNonAuditFieldNames()
        {
            if (this._NonAuditFieldNames.Count > 0) return;

            this._NonAuditFieldNames.Clear();

            // SalesCompensation table
            this._NonAuditFieldNames.Add(SalesCompensationBO.SalesCompensationBOFieldNames.sc_PK.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationBO.SalesCompensationBOFieldNames.sc_CreatedAt.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationBO.SalesCompensationBOFieldNames.sc_CreatedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationBO.SalesCompensationBOFieldNames.sc_ModifiedAt.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationBO.SalesCompensationBOFieldNames.sc_ModifiedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationBO.SalesCompensationBOFieldNames.sc_RowVersion.ToString());

            // SalesCompensationDetails
            this._NonAuditFieldNames.Add(SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_PK.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_sc_PK.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_CreatedAt.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_CreatedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_ModifiedAt.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_ModifiedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(SalesCompensationDetailsBO.SalesCompensationDetailsBOFieldNames.scd_RowVersion.ToString());

            // Spiffs table
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_CreatedAt.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_CreatedByName.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_ModifiedAt.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_ModifiedByName.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_PK.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_RowVersion.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_ApprovedAt.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_ApprovedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_VerifiedAt.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_VerifiedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(SpiffsBO.SpiffsBOFieldNames.spif_PayrollDate.ToString());

            // Internet Sales
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_ClosingRatioGoal.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_AppointmentsSetRatioGoal.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_AppointmentsShowRatioGoal.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_AppointmentsSoldRatioGoal.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_CreatedAt.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_CreatedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_ModifiedAt.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_ModifiedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_MonthDate.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_PK.ToString());
            this._NonAuditFieldNames.Add(InternetSalesBO.InternetSalesBOFieldNames.is_RowVersion.ToString());

            // Internet Sales Details
            this._NonAuditFieldNames.Add(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_CreatedAt.ToString());
            this._NonAuditFieldNames.Add(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_CreatedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_is_PK.ToString());
            this._NonAuditFieldNames.Add(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ModifiedAt.ToString());
            this._NonAuditFieldNames.Add(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_ModifiedBy_us_PK.ToString());
            this._NonAuditFieldNames.Add(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_PK.ToString());
            this._NonAuditFieldNames.Add(InternetSalesDetailsBO.InternetSalesDetailsBOFieldNames.isd_RowVersion.ToString());

            this.NonAuditFieldNames.Add(SalesPeopleBO.SalesPeopleBOFieldNames.sp_CreatedAt.ToString());
            this.NonAuditFieldNames.Add(SalesPeopleBO.SalesPeopleBOFieldNames.sp_CreatedBy_us_PK.ToString());
            this.NonAuditFieldNames.Add(SalesPeopleBO.SalesPeopleBOFieldNames.sp_ModifiedAt.ToString());
            this.NonAuditFieldNames.Add(SalesPeopleBO.SalesPeopleBOFieldNames.sp_ModifiedBy_us_PK.ToString());
            this.NonAuditFieldNames.Add(SalesPeopleBO.SalesPeopleBOFieldNames.sp_PK.ToString());
            this.NonAuditFieldNames.Add(SalesPeopleBO.SalesPeopleBOFieldNames.sp_RowVersion.ToString());


        }

        private string GetRecordDescription()
        {
            // Establish locals
            StringBuilder loRecordDescription = new StringBuilder();
            string loFieldDescription;
            string loFieldValue;

            // Establish current data row
            DataRow loDataRow = this.CurrentRow;

            // Iterate through the current data row columns
            foreach (DataColumn item in this.CurrentDataTable.Columns)
            {

                // BO's GetFieldDescription method returns the value which is set in the Strataframe BO Mapper
                //loFieldDescription = this.GetFieldDescription(item.ColumnName);

                loFieldDescription = item.ColumnName;
                loRecordDescription.Append(loFieldDescription);

                // Use pipe character as separator
                loRecordDescription.Append("|");

                // Assign field value to variable
                if (loDataRow[item.ColumnName] != DBNull.Value)
                {
                    loFieldValue = loDataRow[item.ColumnName].ToString();
                }
                else
                {
                    loFieldValue = string.Empty;
                }

                // Replace pipe character with space
                loFieldValue = loFieldValue.Replace("|", " ");

                loRecordDescription.Append(loFieldValue);
                loRecordDescription.Append("|");
            }

            // Trim the trailing pipe ("|") character before returning the string
            return loRecordDescription.ToString().Substring(0, (loRecordDescription.Length - 1));
        }

        public bool HasRecordChanged()
        {
            this.FillNonAuditFieldNames();

            DataRow dataRow = this.CurrentRow;

            foreach (DataColumn item in this.CurrentDataTable.Columns)
            {

                // Determine if field is not a standard header field
                if (this.IsNonAuditFieldName(item.ColumnName))
                {
                    continue;
                }

                // Compare the original version with the current to determine if it changed
                if (!dataRow[item.ColumnName, DataRowVersion.Original].Equals(dataRow[item.ColumnName, DataRowVersion.Current]))
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsAuditRequired(int recordPK)
        {
            FillNonAuditFieldNames();

            // Determine if any changes were made to the current record requires auditing
            if (!HasRecordChanged()) { return false; }

            // Establish current data row
            DataRow loDataRow = this.CurrentRow;

            // Get Primary Key Field name of current data row
            //string loPrimaryKeyFieldName = GetPrimaryKeyFieldName();

            using (DataAuditsBO loDataAuditsBO = new DataAuditsBO())
            {
                // Iterate through the current record columns
                foreach (DataColumn item in this.CurrentDataTable.Columns)
                {
                    // Determine if field is required to audit
                    if (IsNonAuditFieldName(item.ColumnName)) { continue; }

                    // Compare the original version with the current to determine if it the column value changed
                    if (!loDataRow[item.ColumnName, DataRowVersion.Original].Equals(loDataRow[item.ColumnName, DataRowVersion.Current]))
                    {
                        // BO's GetFieldDescription method returns the value which is set in the Strataframe BO Mapper
                        return true;
                    }
                }
            }
            return false;
        }

        public bool IsDirtyByBOComparison(MicroFour.StrataFrame.Business.BusinessLayer originalBO, MicroFour.StrataFrame.Business.BusinessLayer currentBO)
        {
            // Establish locals
            string loPrimaryFieldName = this.PrimaryKeyField; // GetPrimaryKeyFieldNameByTableName(this.TableName);
            string loAuditFieldName;
            int loOriginalPrimaryKeyValue;
            int loCurrentPrimaryKeyValue;

            FillNonAuditFieldNames();

            // Iterate through the original records before they were changed
            foreach (MicroFour.StrataFrame.Business.BusinessLayer loOriginalBO in originalBO.GetEnumerable())
            {

                // Establish current data row variables
                DataRow loOriginalDataRow = loOriginalBO.CurrentRow;
                loOriginalPrimaryKeyValue = (int)loOriginalDataRow[loPrimaryFieldName];

                // Iterate through the current record columns
                foreach (DataColumn loOrigItem in loOriginalBO.CurrentDataTable.Columns)
                {
                    // Determine if field is required to audit 
                    if (!IsNonAuditFieldName(loOrigItem.ColumnName))
                    {
                        loAuditFieldName = loOrigItem.ColumnName;

                        // Iterate through the current records
                        foreach (MicroFour.StrataFrame.Business.BusinessLayer loCurrentBO in currentBO.GetEnumerable())
                        {

                            // Establish current data row
                            DataRow loCurrentDataRow = loCurrentBO.CurrentRow;
                            loCurrentPrimaryKeyValue = (int)loCurrentDataRow[loPrimaryFieldName];

                            // Determine if the key value for both BOs is equal to make sure you are comparing the same record.
                            if (loCurrentPrimaryKeyValue.Equals(loOriginalPrimaryKeyValue))
                            {
                                // Determine if Original Field Value is not equal to Current Field Value
                                if (!loOriginalDataRow[loAuditFieldName].Equals(loCurrentDataRow[loAuditFieldName]))
                                {
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            return false;
        }

        private bool IsNonAuditFieldName(string fieldName)
        {
            foreach (string loItem in _NonAuditFieldNames)
            {
                if (loItem.Equals(fieldName))
                    return true;
            }
            return false;
        }

        public void SaveAuditByBOComparison(MicroFour.StrataFrame.Business.BusinessLayer originalBO, MicroFour.StrataFrame.Business.BusinessLayer currentBO)
        {
            // Establish locals
            string loPrimaryFieldName = this.PrimaryKeyField; // GetPrimaryKeyFieldNameByTableName(this.TableName);
            string loAuditFieldName;
            int loOriginalPrimaryKeyValue;
            int loCurrentPrimaryKeyValue;
            string loFieldDescription;
            //bool loIsAdded = false;

            FillNonAuditFieldNames();

            foreach (MicroFour.StrataFrame.Business.BusinessLayer loOriginalBO in originalBO.GetEnumerable())
            {

                // Establish current data row variables
                DataRow loOriginalDataRow = loOriginalBO.CurrentRow;
                loOriginalPrimaryKeyValue = (int)loOriginalDataRow[loPrimaryFieldName];

                // Iterate through the current record columns
                foreach (DataColumn loOrigItem in loOriginalBO.CurrentDataTable.Columns)
                {
                    // Determine if field is required to audit 
                    if (!IsNonAuditFieldName(loOrigItem.ColumnName))
                    {
                        loAuditFieldName = loOrigItem.ColumnName;

                        foreach (MicroFour.StrataFrame.Business.BusinessLayer loCurrentBO in currentBO.GetEnumerable())
                        {
                            // Establish current data row
                            DataRow loCurrentDataRow = loCurrentBO.CurrentRow;
                            loCurrentPrimaryKeyValue = (int)loCurrentDataRow[loPrimaryFieldName];

                            if (loCurrentPrimaryKeyValue.Equals(loOriginalPrimaryKeyValue))
                            {
                                // Determine if Original Audit Field Value is not equal to Current Field Value
                                if (!loOriginalDataRow[loAuditFieldName].Equals(loCurrentDataRow[loAuditFieldName]))
                                {
                                    loFieldDescription = this.GetFieldDescription(loAuditFieldName);

                                    using (DataAuditsBO loDataAuditsBO = new DataAuditsBO())
                                    {
                                        // Add DataAudit record
                                        loDataAuditsBO.NewRow();
                                        loDataAuditsBO.da_Record_PK = loOriginalPrimaryKeyValue;
                                        loDataAuditsBO.da_us_pk_ModifiedBy = SecurityBasics.CurrentUser.UserPK;
                                        loDataAuditsBO.da_ModifiedAt = DateTime.Now;
                                        loDataAuditsBO.da_TableName = this.TableName;
                                        loDataAuditsBO.da_FieldDescription = loFieldDescription;
                                        loDataAuditsBO.da_FieldName = loAuditFieldName;
                                        loDataAuditsBO.da_OldValue = loOriginalDataRow[loAuditFieldName].ToString();
                                        loDataAuditsBO.da_NewValue = loCurrentDataRow[loAuditFieldName].ToString();
                                        //loIsAdded = true;

                                        // Determine if a record was added to the table.
                                        //if (loIsAdded)
                                        {
                                            loDataAuditsBO.Save();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return;

        }

        public void SaveAudit(int recordPK)
        {
            this.FillNonAuditFieldNames();

            // Determine if any changes were made to the current record requiring auditing
            if (!this.HasRecordChanged()) { return; }

            // Determine if any fields on BO record requires an audit
            if (!this.IsAuditRequired(recordPK)) { return; }

            // Establish a locals
            string loFieldDescription;
            bool loIsAdded = false;


            // Establish current data row
            DataRow loDataRow = this.CurrentRow;


            // Get Primary Key Field name of current data row
            //string loPrimaryKeyFieldName = GetPrimaryKeyFieldName();


            using (DataAuditsBO loDataAuditsBO = new DataAuditsBO())
            {
                // Iterate through the current record columns
                foreach (DataColumn item in this.CurrentDataTable.Columns)
                {
                    // Determine if field is required to audit
                    if (this.IsNonAuditFieldName(item.ColumnName)) { continue; }

                    // Compare the original version with the current to determine if it the column value changed
                    if (!loDataRow[item.ColumnName, DataRowVersion.Original].Equals(loDataRow[item.ColumnName, DataRowVersion.Current]))
                    {
                        // BO's GetFieldDescription method returns the value which is set in the Strataframe BO Mapper
                        loFieldDescription = this.GetFieldDescription(item.ColumnName);

                        // Add DataAudit record
                        loDataAuditsBO.NewRow();
                        loDataAuditsBO.da_Record_PK = recordPK;
                        loDataAuditsBO.da_us_pk_ModifiedBy = SecurityBasics.CurrentUser.UserPK;
                        loDataAuditsBO.da_ModifiedAt = DateTime.Now;
                        loDataAuditsBO.da_TableName = this.TableName;
                        loDataAuditsBO.da_FieldDescription = loFieldDescription;
                        loDataAuditsBO.da_FieldName = item.ColumnName;
                        loDataAuditsBO.da_OldValue = loDataRow[item.ColumnName, DataRowVersion.Original].ToString();
                        loDataAuditsBO.da_NewValue = loDataRow[item.ColumnName, DataRowVersion.Current].ToString();
                        loIsAdded = true;
                    }
                }

                // Determine if a record was added to the table.
                if (loIsAdded)
                {
                    loDataAuditsBO.Save();
                }
            }
        }

        public void SaveDataToDeletedTable(int recordToDeletePK, int userOwnerOfRecordPK, int parentPK)
        {
            // Get record description
            string loRecordDescription = GetRecordDescription();

            // Get the user field name
            //int loUserForeignKeyValue = GetUserForeignKeyValue();

            // Initialize the BO
            using (DataDeletedBO loDataDeleteBO = new DataDeletedBO())
            {
                // Add new record to BO
                loDataDeleteBO.NewRow();
                loDataDeleteBO.dd_us_PK_DeletedBy = SecurityBasics.CurrentUser.UserPK;
                loDataDeleteBO.dd_DeletedAt = DateTime.Now;
                loDataDeleteBO.dd_us_PK_Owner = userOwnerOfRecordPK;
                loDataDeleteBO.dd_Parent_PK = parentPK;
                loDataDeleteBO.dd_Description = loRecordDescription;
                loDataDeleteBO.dd_TableName = this.TableName;
                if (loDataDeleteBO.Save() == MicroFour.StrataFrame.Data.SaveUndoResult.Success)
                {
                    // Delete any associated data audit records
                    DeleteDataAudits(recordToDeletePK);
                }
            }
        }

        #endregion

    }
}
